import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import valeraApi from '../api/valeraApi';
import ActionButton from './ActionButton';
import './ValeraStats.css';

const ValeraStats = () => {
    const { id } = useParams();
    const navigate = useNavigate();
    const [valera, setValera] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [actionMessage, setActionMessage] = useState(null);

    const loadValera = async () => {
        try {
            setLoading(true);
            const data = await valeraApi.getById(Number(id));
            setValera(data);
            setError(null);
        } catch (err) {
            setError('Ошибка при загрузке данных Валеры');
            console.error(err);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        loadValera();
    }, [id]);

    const handleAction = async (action) => {
        if (!valera) return;

        try {
            const result = await valeraApi.performAction(valera.id, action);
            setActionMessage(result.message);
            setValera(result.valera); // Обновляем данные Валеры
        } catch (err) {
            setActionMessage('Ошибка при выполнении действия');
            console.error(err);
        }
    };

    const handleReset = async () => {
        if (!valera) return;
        
        try {
            const updatedValera = await valeraApi.reset(valera.id);
            setValera(updatedValera);
            setActionMessage('Параметры сброшены');
        } catch (err) {
            setActionMessage('Ошибка при сбросе параметров');
            console.error(err);
        }
    };

    const handleDelete = async () => {
        if (!valera) return;
        
        if (window.confirm(`Вы уверены, что хотите удалить Валеру?`)) {
            try {
                await valeraApi.delete(valera.id);
                navigate('/');
            } catch (err) {
                setActionMessage('Ошибка при удалении Валеры');
                console.error(err);
            }
        }
    };

    if (loading) return <div className="loading">Загрузка...</div>;
    if (error) return <div className="error">{error}</div>;
    if (!valera) return <div className="error">Валера не найден</div>;

    // Проверка доступности действий
    const canWork = valera.mana < 50 && valera.fatigue < 10;

    // Преобразование жизнерадостности для прогресс-бара
    const joyPercentage = ((valera.joy + 10) / 20) * 100;

    return (
        <div className="valera-stats-container">
            <button className="back-button" onClick={() => navigate('/')}>
                ← Назад к списку
            </button>

            <div className="stats-header">
                <h1>Валера #{valera.id}</h1>
                <div className="header-actions">
                    <button className="reset-button" onClick={handleReset}>
                        Сбросить
                    </button>
                    <button className="delete-button" onClick={handleDelete}>
                        Удалить
                    </button>
                </div>
            </div>

            {actionMessage && (
                <div className="action-message">
                    {actionMessage}
                </div>
            )}

            <div className="stats-grid">
                <div className="stat-card">
                    <div className="stat-icon">❤️</div>
                    <div className="stat-content">
                        <div className="stat-label">Здоровье</div>
                        <div className="progress-bar">
                            <div 
                                className="progress health" 
                                style={{width: `${valera.health}%`}}
                            ></div>
                        </div>
                        <div className="stat-value">{valera.health}/100</div>
                    </div>
                </div>

                <div className="stat-card">
                    <div className="stat-icon">🍺</div>
                    <div className="stat-content">
                        <div className="stat-label">Алкоголь</div>
                        <div className="progress-bar">
                            <div 
                                className="progress mana" 
                                style={{width: `${valera.mana}%`}}
                            ></div>
                        </div>
                        <div className="stat-value">{valera.mana}/100</div>
                    </div>
                </div>

                <div className="stat-card">
                    <div className="stat-icon">😊</div>
                    <div className="stat-content">
                        <div className="stat-label">Жизнерадостность</div>
                        <div className="progress-bar">
                            <div 
                                className="progress joy" 
                                style={{
                                    width: `${joyPercentage}%`,
                                    backgroundColor: valera.joy >= 0 ? '#4CAF50' : '#f44336'
                                }}
                            ></div>
                        </div>
                        <div className="stat-value">{valera.joy}/10</div>
                    </div>
                </div>

                <div className="stat-card">
                    <div className="stat-icon">😴</div>
                    <div className="stat-content">
                        <div className="stat-label">Усталость</div>
                        <div className="progress-bar">
                            <div 
                                className="progress fatigue" 
                                style={{width: `${valera.fatigue}%`}}
                            ></div>
                        </div>
                        <div className="stat-value">{valera.fatigue}/100</div>
                    </div>
                </div>

                <div className="stat-card">
                    <div className="stat-icon">💵</div>
                    <div className="stat-content">
                        <div className="stat-label">Деньги</div>
                        <div className="cash-display">${valera.cash}</div>
                    </div>
                </div>
            </div>

            <h2>Действия</h2>
            <div className="actions-grid">
                <ActionButton
                    onClick={() => handleAction('work')}
                    disabled={!canWork}
                    icon="💼"
                    label="Пойти на работу"
                    description={!canWork ? "Нужно меньше алкоголя и усталости" : ""}
                />
                
                <ActionButton
                    onClick={() => handleAction('grass')}
                    icon="🌿"
                    label="Созерцать природу"
                />
                
                <ActionButton
                    onClick={() => handleAction('drinkandwatch')}
                    icon="🍷"
                    label="Пить вино и смотреть сериал"
                />
                
                <ActionButton
                    onClick={() => handleAction('bar')}
                    icon="🍻"
                    label="Сходить в бар"
                />
                
                <ActionButton
                    onClick={() => handleAction('marg')}
                    icon="👥"
                    label="Выпить с маргиналами"
                />
                
                <ActionButton
                    onClick={() => handleAction('sing')}
                    icon="🎤"
                    label="Петь в метро"
                />
                
                <ActionButton
                    onClick={() => handleAction('sleep')}
                    icon="😴"
                    label="Спать"
                />
            </div>
        </div>
    );
};

export default ValeraStats;