import React, { useState, useEffect } from 'react';
import axios from 'axios';
import './Dashboard.css';

function Dashboard({ userId, apiUrl }) {
    const [analysis, setAnalysis] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        fetchAnalysis();
    }, [userId]);

    const fetchAnalysis = async () => {
        try {
            setLoading(true);
            const response = await axios.get(`${apiUrl}/analysis/${userId}`);
            setAnalysis(response.data);
            setError(null);
        } catch (err) {
            setError('Failed to load financial analysis');
            console.error(err);
        } finally {
            setLoading(false);
        }
    };

    if (loading) return <div className="loading">Loading your financial insights...</div>;
    if (error) return <div className="error">{error}</div>;
    if (!analysis) return null;

    return (
        <div className="dashboard">
            <div className="summary-cards">
                <div className="card income">
                    <h3>Total Income</h3>
                    <p className="amount">${analysis.totalIncome.toFixed(2)}</p>
                </div>
                <div className="card expenses">
                    <h3>Total Expenses</h3>
                    <p className="amount">${analysis.totalExpenses.toFixed(2)}</p>
                </div>
                <div className="card savings">
                    <h3>Net Savings</h3>
                    <p className="amount">${analysis.netSavings.toFixed(2)}</p>
                </div>
                <div className="card rate">
                    <h3>Savings Rate</h3>
                    <p className="amount">{analysis.savingsRate.toFixed(1)}%</p>
                </div>
            </div>

            <div className="dashboard-grid">
                <div className="section spending-breakdown">
                    <h3>Spending by Category</h3>
                    <div className="category-list">
                        {Object.entries(analysis.spendingByCategory).map(([category, amount]) => (
                            <div key={category} className="category-item">
                                <span className="category-name">{category}</span>
                                <span className="category-amount">${amount.toFixed(2)}</span>
                                <div className="category-bar">
                                    <div
                                        className="category-fill"
                                        style={{ width: `${(amount / analysis.totalExpenses) * 100}%` }}
                                    ></div>
                                </div>
                            </div>
                        ))}
                    </div>
                </div>

                <div className="section forecast">
                    <h3>📊 Spending Forecast</h3>
                    <div className="forecast-info">
                        <p className="forecast-amount">
                            ${analysis.spendingForecast.predictedMonthlySpending.toFixed(2)}
                        </p>
                        <p className="forecast-label">Predicted Next Month</p>
                        <p className="confidence">
                            Confidence: {analysis.spendingForecast.confidenceLevel.toFixed(0)}%
                        </p>
                    </div>
                </div>

                <div className="section risk-summary">
                    <h3>⚠️ Risk Level</h3>
                    <div className={`risk-badge ${analysis.riskAnalysis.riskLevel.toLowerCase()}`}>
                        {analysis.riskAnalysis.riskLevel}
                    </div>
                    <p className="risk-score">Risk Score: {analysis.riskAnalysis.riskScore.toFixed(0)}</p>
                    <p className="risk-analysis">{analysis.riskAnalysis.analysis}</p>
                </div>
            </div>
        </div>
    );
}

export default Dashboard;