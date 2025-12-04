import React, { useState, useEffect } from 'react';
import axios from 'axios';
import './RiskAnalysis.css';

function RiskAnalysis({ userId, apiUrl }) {
    const [riskData, setRiskData] = useState(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        fetchRiskAnalysis();
    }, [userId]);

    const fetchRiskAnalysis = async () => {
        try {
            const response = await axios.get(`${apiUrl}/analysis/${userId}/risk`);
            setRiskData(response.data);
        } catch (err) {
            console.error('Failed to fetch risk analysis', err);
        } finally {
            setLoading(false);
        }
    };

    if (loading) return <div className="loading">Analyzing your financial risk...</div>;
    if (!riskData) return null;

    return (
        <div className="risk-analysis">
            <h2>Financial Risk Analysis</h2>

            <div className="risk-overview">
                <div className={`risk-level-display ${riskData.riskLevel.toLowerCase()}`}>
                    <h3>Risk Level</h3>
                    <div className="risk-level">{riskData.riskLevel}</div>
                    <div className="risk-score">Score: {riskData.riskScore.toFixed(0)}/100</div>
                </div>

                <div className="risk-metrics">
                    <div className="metric">
                        <h4>Savings Rate</h4>
                        <p className="metric-value">{riskData.savingsRate.toFixed(1)}%</p>
                    </div>
                    <div className="metric">
                        <h4>Volatility Score</h4>
                        <p className="metric-value">{riskData.volatilityScore.toFixed(1)}</p>
                    </div>
                </div>
            </div>

            <div className="risk-analysis-text">
                <h3>Analysis</h3>
                <p>{riskData.analysis}</p>
            </div>

            {riskData.riskFactors.length > 0 && (
                <div className="risk-factors">
                    <h3>Risk Factors</h3>
                    <ul>
                        {riskData.riskFactors.map((factor, index) => (
                            <li key={index}>{factor}</li>
                        ))}
                    </ul>
                </div>
            )}
        </div>
    );
}

export default RiskAnalysis;