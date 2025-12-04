import React, { useState, useEffect } from 'react';
import axios from 'axios';
import './TransactionList.css';

function TransactionList({ userId, apiUrl }) {
    const [transactions, setTransactions] = useState([]);
    const [loading, setLoading] = useState(true);
    const [showAddForm, setShowAddForm] = useState(false);
    const [newTransaction, setNewTransaction] = useState({
        date: new Date().toISOString().split('T')[0],
        amount: '',
        description: '',
        type: 'Expense',
        merchant: ''
    });

    useEffect(() => {
        fetchTransactions();
    }, [userId]);

    const fetchTransactions = async () => {
        try {
            const response = await axios.get(`${apiUrl}/transactions/user/${userId}`);
            setTransactions(response.data);
        } catch (err) {
            console.error('Failed to fetch transactions', err);
        } finally {
            setLoading(false);
        }
    };

    const handleAddTransaction = async (e) => {
        e.preventDefault();
        try {
            await axios.post(`${apiUrl}/transactions/user/${userId}`, newTransaction);
            setShowAddForm(false);
            setNewTransaction({
                date: new Date().toISOString().split('T')[0],
                amount: '',
                description: '',
                type: 'Expense',
                merchant: ''
            });
            fetchTransactions();
        } catch (err) {
            console.error('Failed to add transaction', err);
        }
    };

    if (loading) return <div className="loading">Loading transactions...</div>;

    return (
        <div className="transactions">
            <div className="transactions-header">
                <h2>Transactions</h2>
                <button onClick={() => setShowAddForm(!showAddForm)} className="btn-primary">
                    {showAddForm ? 'Cancel' : '+ Add Transaction'}
                </button>
            </div>

            {showAddForm && (
                <form className="add-transaction-form" onSubmit={handleAddTransaction}>
                    <input
                        type="date"
                        value={newTransaction.date}
                        onChange={(e) => setNewTransaction({ ...newTransaction, date: e.target.value })}
                        required
                    />
                    <input
                        type="number"
                        step="0.01"
                        placeholder="Amount"
                        value={newTransaction.amount}
                        onChange={(e) => setNewTransaction({ ...newTransaction, amount: e.target.value })}
                        required
                    />
                    <input
                        type="text"
                        placeholder="Description"
                        value={newTransaction.description}
                        onChange={(e) => setNewTransaction({ ...newTransaction, description: e.target.value })}
                        required
                    />
                    <input
                        type="text"
                        placeholder="Merchant"
                        value={newTransaction.merchant}
                        onChange={(e) => setNewTransaction({ ...newTransaction, merchant: e.target.value })}
                    />
                    <select
                        value={newTransaction.type}
                        onChange={(e) => setNewTransaction({ ...newTransaction, type: e.target.value })}
                    >
                        <option value="Expense">Expense</option>
                        <option value="Income">Income</option>
                    </select>
                    <button type="submit" className="btn-primary">Add</button>
                </form>
            )}

            <div className="transaction-list">
                {transactions.map(transaction => (
                    <div key={transaction.id} className={`transaction-item ${transaction.type.toLowerCase()}`}>
                        <div className="transaction-info">
                            <p className="transaction-description">{transaction.description}</p>
                            <p className="transaction-category">{transaction.category}</p>
                            {transaction.merchant && <p className="transaction-merchant">{transaction.merchant}</p>}
                        </div>
                        <div className="transaction-details">
                            <p className="transaction-date">
                                {new Date(transaction.date).toLocaleDateString()}
                            </p>
                            <p className={`transaction-amount ${transaction.type.toLowerCase()}`}>
                                {transaction.type === 'Income' ? '+' : '-'}${transaction.amount.toFixed(2)}
                            </p>
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}

export default TransactionList;