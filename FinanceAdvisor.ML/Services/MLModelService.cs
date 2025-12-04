namespace FinanceAdvisor.ML.Services
{
    using Microsoft.ML;
    using Microsoft.ML.Data;
    using FinanceAdvisor.ML.Models;

    /// <summary>
    /// Service for training and using ML.NET models
    /// </summary>
    public class MLModelService : IMLModelService
    {
        private readonly MLContext _mlContext;
        private ITransformer? _spendingModel;
        private ITransformer? _categoryModel;
        private ITransformer? _riskModel;
        private readonly string _modelPath;

        public MLModelService(string modelPath = "Models")
        {
            _mlContext = new MLContext(seed: 42);
            _modelPath = modelPath;
            LoadModels();
        }

        /// <summary>
        /// Loads pre-trained models from disk
        /// </summary>
        private void LoadModels()
        {
            try
            {
                var spendingModelPath = Path.Combine(_modelPath, "spending_model.zip");
                if (File.Exists(spendingModelPath))
                {
                    _spendingModel = _mlContext.Model.Load(spendingModelPath, out _);
                }

                var categoryModelPath = Path.Combine(_modelPath, "category_model.zip");
                if (File.Exists(categoryModelPath))
                {
                    _categoryModel = _mlContext.Model.Load(categoryModelPath, out _);
                }

                var riskModelPath = Path.Combine(_modelPath, "risk_model.zip");
                if (File.Exists(riskModelPath))
                {
                    _riskModel = _mlContext.Model.Load(riskModelPath, out _);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading models: {ex.Message}");
            }
        }

        /// <summary>
        /// Predicts future spending using regression model
        /// </summary>
        public async Task<SpendingPredictionOutput> PredictSpendingAsync(SpendingPredictionInput input)
        {
            return await Task.Run(() =>
            {
                if (_spendingModel == null)
                    throw new InvalidOperationException("Spending model not trained or loaded");

                var predictionEngine = _mlContext.Model.CreatePredictionEngine<SpendingPredictionInput, SpendingPredictionOutput>(_spendingModel);
                return predictionEngine.Predict(input);
            });
        }

        /// <summary>
        /// Classifies transaction category using multi-class classification
        /// </summary>
        public async Task<CategoryClassificationOutput> ClassifyCategoryAsync(CategoryClassificationInput input)
        {
            return await Task.Run(() =>
            {
                if (_categoryModel == null)
                    throw new InvalidOperationException("Category model not trained or loaded");

                var predictionEngine = _mlContext.Model.CreatePredictionEngine<CategoryClassificationInput, CategoryClassificationOutput>(_categoryModel);
                return predictionEngine.Predict(input);
            });
        }

        /// <summary>
        /// Classifies financial risk level
        /// </summary>
        public async Task<RiskClassificationOutput> ClassifyRiskAsync(RiskClassificationInput input)
        {
            return await Task.Run(() =>
            {
                if (_riskModel == null)
                    throw new InvalidOperationException("Risk model not trained or loaded");

                var predictionEngine = _mlContext.Model.CreatePredictionEngine<RiskClassificationInput, RiskClassificationOutput>(_riskModel);
                return predictionEngine.Predict(input);
            });
        }

        /// <summary>
        /// Trains the spending prediction regression model
        /// </summary>
        public async Task TrainSpendingModelAsync(string trainingDataPath)
        {
            await Task.Run(() =>
            {
                var dataView = _mlContext.Data.LoadFromTextFile<SpendingPredictionInput>(
                    trainingDataPath,
                    hasHeader: true,
                    separatorChar: ','
                );

                var split = _mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2);

                var pipeline = _mlContext.Transforms.Concatenate("Features",
                        nameof(SpendingPredictionInput.MonthlyIncome),
                        nameof(SpendingPredictionInput.AverageMonthlySpending),
                        nameof(SpendingPredictionInput.DayOfMonth),
                        nameof(SpendingPredictionInput.TransactionCount),
                        nameof(SpendingPredictionInput.PreviousMonthSpending),
                        nameof(SpendingPredictionInput.SavingsRate))
                    .Append(_mlContext.Regression.Trainers.FastTree(
                        labelColumnName: "Label",
                        numberOfLeaves: 20,
                        numberOfTrees: 100,
                        minimumExampleCountPerLeaf: 10,
                        learningRate: 0.2
                    ));

                _spendingModel = pipeline.Fit(split.TrainSet);

                var predictions = _spendingModel.Transform(split.TestSet);
                var metrics = _mlContext.Regression.Evaluate(predictions, labelColumnName: "Label");

                Console.WriteLine($"Spending Model Metrics:");
                Console.WriteLine($"R²: {metrics.RSquared:0.##}");
                Console.WriteLine($"MAE: {metrics.MeanAbsoluteError:0.##}");
                Console.WriteLine($"RMSE: {metrics.RootMeanSquaredError:0.##}");

                var modelPath = Path.Combine(_modelPath, "spending_model.zip");
                Directory.CreateDirectory(_modelPath);
                _mlContext.Model.Save(_spendingModel, dataView.Schema, modelPath);
            });
        }

        /// <summary>
        /// Trains the category classification model
        /// </summary>
        public async Task TrainCategoryModelAsync(string trainingDataPath)
        {
            await Task.Run(() =>
            {
                var dataView = _mlContext.Data.LoadFromTextFile<CategoryClassificationInput>(
                    trainingDataPath,
                    hasHeader: true,
                    separatorChar: ','
                );

                var split = _mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2);

                var pipeline = _mlContext.Transforms.Conversion.MapValueToKey("Label")
                    .Append(_mlContext.Transforms.Text.FeaturizeText("DescriptionFeatures", nameof(CategoryClassificationInput.Description)))
                    .Append(_mlContext.Transforms.Text.FeaturizeText("MerchantFeatures", nameof(CategoryClassificationInput.Merchant)))
                    .Append(_mlContext.Transforms.Concatenate("Features",
                        "DescriptionFeatures",
                        "MerchantFeatures",
                        nameof(CategoryClassificationInput.Amount),
                        nameof(CategoryClassificationInput.DayOfWeek)))
                    .Append(_mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy())
                    .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

                _categoryModel = pipeline.Fit(split.TrainSet);

                var predictions = _categoryModel.Transform(split.TestSet);
                var metrics = _mlContext.MulticlassClassification.Evaluate(predictions);

                Console.WriteLine($"Category Model Metrics:");
                Console.WriteLine($"Macro Accuracy: {metrics.MacroAccuracy:0.##}");
                Console.WriteLine($"Micro Accuracy: {metrics.MicroAccuracy:0.##}");
                Console.WriteLine($"Log Loss: {metrics.LogLoss:0.##}");

                var modelPath = Path.Combine(_modelPath, "category_model.zip");
                Directory.CreateDirectory(_modelPath);
                _mlContext.Model.Save(_categoryModel, dataView.Schema, modelPath);
            });
        }

        /// <summary>
        /// Trains the risk classification model
        /// </summary>
        public async Task TrainRiskModelAsync(string trainingDataPath)
        {
            await Task.Run(() =>
            {
                var dataView = _mlContext.Data.LoadFromTextFile<RiskClassificationInput>(
                    trainingDataPath,
                    hasHeader: true,
                    separatorChar: ','
                );

                var split = _mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2);

                var pipeline = _mlContext.Transforms.Conversion.MapValueToKey("Label")
                    .Append(_mlContext.Transforms.Concatenate("Features",
                        nameof(RiskClassificationInput.IncomeToExpenseRatio),
                        nameof(RiskClassificationInput.SavingsRate),
                        nameof(RiskClassificationInput.SpendingVolatility),
                        nameof(RiskClassificationInput.BudgetAdherence),
                        nameof(RiskClassificationInput.EmergencyFundRatio)))
                    .Append(_mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy())
                    .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

                _riskModel = pipeline.Fit(split.TrainSet);

                var predictions = _riskModel.Transform(split.TestSet);
                var metrics = _mlContext.MulticlassClassification.Evaluate(predictions);

                Console.WriteLine($"Risk Model Metrics:");
                Console.WriteLine($"Macro Accuracy: {metrics.MacroAccuracy:0.##}");
                Console.WriteLine($"Micro Accuracy: {metrics.MicroAccuracy:0.##}");
                Console.WriteLine($"Log Loss: {metrics.LogLoss:0.##}");

                var modelPath = Path.Combine(_modelPath, "risk_model.zip");
                Directory.CreateDirectory(_modelPath);
                _mlContext.Model.Save(_riskModel, dataView.Schema, modelPath);
            });
        }
    }
}