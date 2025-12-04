import React, { useState, useEffect } from 'react';
import axios from 'axios';
import Dashboard from './components/Dashboard';
import TransactionList from './components/TransactionList';
import BudgetOverview from './components/BudgetOverview';
import RiskAnalysis from './components/RiskAnalysis';
import Recommendations from './components/Recommendations';
import './App.css';

const API_BASE_URL = 'http://localhost:5000/api';

function App() {
    const [userId] = useState('00000000-0000-0000-0000-000000000001'); // Demo user
    const [activeTab, setActiveTab] = useState('dashboard');
    const [loading, setLoading] = useState(false);

    return (
        <div className="app">
            <header className="app-header">
                <h1>💰 AI Finance Advisor</h1>
                <p>Smart financial insights powered by ML.NET</p>
            </header>

            <nav className="navigation">
                <button
                    className={activeTab === 'dashboard' ? 'active' : ''}
                    onClick={() => setActiveTab('dashboard')}
                >
                    Dashboard
                </button>
                <button
                    className={activeTab === 'transactions' ? 'active' : ''}
                    onClick={() => setActiveTab('transactions')}
                >
                    Transactions
                </button>
                <button
                    className={activeTab === 'budgets' ? 'active' : ''}
                    onClick={() => setActiveTab('budgets')}
                >
                    Budgets
                </button>
                <button
                    className={activeTab === 'risk' ? 'active' : ''}
                    onClick={() => setActiveTab('risk')}
                >
                    Risk Analysis
                </button>
                <button
                    className={activeTab === 'recommendations' ? 'active' : ''}
                    onClick={() => setActiveTab('recommendations')}
                >
                    Recommendations
                </button>
            </nav>

            <main className="main-content">
                {activeTab === 'dashboard' && <Dashboard userId={userId} apiUrl={API_BASE_URL} />}
                {activeTab === 'transactions' && <TransactionList userId={userId} apiUrl={API_BASE_URL} />}
                {activeTab === 'budgets' && <BudgetOverview userId={userId} apiUrl={API_BASE_URL} />}
                {activeTab === 'risk' && <RiskAnalysis userId={userId} apiUrl={API_BASE_URL} />}
                {activeTab === 'recommendations' && <Recommendations userId={userId} apiUrl={API_BASE_URL} />}
            </main>
        </div>
    );
}

export default App;