import React, { useState, useEffect, useCallback } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import valeraApi from '../api/valeraApi';
import ActionButton from './ActionButton';
import './ValeraStats.css';

const ValeraStats = () => {
    const { id } = useParams();
    const navigate = useNavigate();
    
    const { user, isAdmin } = useAuth();
    
    const [valera, setValera] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [actionMessage, setActionMessage] = useState(null);

    const loadValera = useCallback(async () => {
        try {
            setLoading(true);
            const data = await valeraApi.getById(Number(id));
            console.log('📦 Загружен Валера:', data);
            console.log('👤 Владелец Валеры (UserId):', data.userId);
            console.log('👤 Текущий пользователь (id):', user?.id);
            console.log('🔑 Совпадают?', Number(data.userId) === Number(user?.id));
            
            setValera(data);
            setError(null);
        } catch (err) {
            console.error('Ошибка при загрузке:', err);
            if (err.response?.status === 403) {
                setError('У вас нет прав для просмотра этого Валеры');
            } else if (err.response?.status === 401) {
                setError('Необходимо авторизоваться');
            } else {
                setError('Ошибка при загрузке данных Валеры');
            }
        } finally {
            setLoading(false);
        }
    }, [id, user?.id]);

    useEffect(() => {
        loadValera();
    }, [loadValera]);


const handleAction = async (action) => {
    if (!valera) return;

    // Проверка прав перед действием - используем Number()
    if (!isAdmin && Number(valera.userId) !== Number(user?.id)) {
        setActionMessage('У вас нет прав для действий с этим Валерой');
        return;
    }

    try {
        console.log(`Выполняю действие: ${action} для Валеры ${valera.id}`);
        const result = await valeraApi.performAction(valera.id, action);
        console.log('Результат действия:', result);
        
        setActionMessage(result.message);
        if (result.valera) {
            setValera(result.valera);
        }
    } catch (err) {
        console.error('Детали ошибки:', err);
        let errorMessage = 'Ошибка при выполнении действия';
        if (err.response?.status === 403) {
            errorMessage = 'У вас нет прав для этого действия';
        } else if (err.response?.status === 401) {
            errorMessage = 'Необходимо авторизоваться';
        } else if (err.response?.data?.message) {
            errorMessage = err.response.data.message;
        }
        setActionMessage(errorMessage);
    }
};

const handleReset = async () => {
    if (!valera) return;
    
    // Проверка прав перед сбросом - используем Number()
    if (!isAdmin && Number(valera.userId) !== Number(user?.id)) {
        setActionMessage('У вас нет прав для сброса этого Валеры');
        return;
    }
    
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
    
    // Проверка прав перед удалением - используем Number()
    if (!isAdmin && Number(valera.userId) !== Number(user?.id)) {
        setActionMessage('У вас нет прав для удаления этого Валеры');
        return;
    }
    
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

    const canWork = valera.mana < 50 && valera.fatigue < 10;
    const joyPercentage = ((valera.joy + 10) / 20) * 100;
const canEdit = isAdmin || Number(valera.userId) === Number(user?.id);

console.log('📊 Проверка прав:', {
    isAdmin,
    valeraUserId: valera.userId,
    currentUserId: user?.id,
    canEdit
});

    return (
        <div className="valera-stats-container">
            <button className="back-button" onClick={() => navigate('/')}>
                ← Назад к списку
            </button>

            <div className="stats-header">
                <h1>
                    Валера #{valera.id}
                    {valera.userName && <span className="owner-label"> (владелец: {valera.userName})</span>}
                </h1>
                <div className="header-actions">
                    {canEdit && (
                        <>
                            <button className="reset-button" onClick={handleReset}>
                                Сбросить
                            </button>
                            <button className="delete-button" onClick={handleDelete}>
                                Удалить
                            </button>
                        </>
                    )}
                </div>
            </div>

            {!canEdit && (
                <div className="warning-message">
                    ⚠️ У вас только просмотр этого Валеры (владелец: {valera.userName})
                </div>
            )}

            {actionMessage && (
                <div className={`action-message ${actionMessage.includes('Ошибка') ? 'error' : ''}`}>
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
                    disabled={!canWork || !canEdit}
                    icon="💼"
                    label="Пойти на работу"
                    description={!canEdit ? "Нет прав" : (!canWork ? "Нужно меньше алкоголя и усталости" : "")}
                />
                
                <ActionButton
                    onClick={() => handleAction('grass')}
                    disabled={!canEdit}
                    icon="🌿"
                    label="Созерцать природу"
                    description={!canEdit ? "Нет прав" : ""}
                />
                
                <ActionButton
                    onClick={() => handleAction('drinkandwatch')}
                    disabled={!canEdit}
                    icon="🍷"
                    label="Пить вино и смотреть сериал"
                    description={!canEdit ? "Нет прав" : ""}
                />
                
                <ActionButton
                    onClick={() => handleAction('bar')}
                    disabled={!canEdit}
                    icon="🍻"
                    label="Сходить в бар"
                    description={!canEdit ? "Нет прав" : ""}
                />
                
                <ActionButton
                    onClick={() => handleAction('marg')}
                    disabled={!canEdit}
                    icon="👥"
                    label="Выпить с маргиналами"
                    description={!canEdit ? "Нет прав" : ""}
                />
                
                <ActionButton
                    onClick={() => handleAction('sing')}
                    disabled={!canEdit}
                    icon="🎤"
                    label="Петь в метро"
                    description={!canEdit ? "Нет прав" : ""}
                />
                
                <ActionButton
                    onClick={() => handleAction('sleep')}
                    disabled={!canEdit}
                    icon="😴"
                    label="Спать"
                    description={!canEdit ? "Нет прав" : ""}
                />
            </div>
        </div>
    );
};

export default ValeraStats;