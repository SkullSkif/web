import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import valeraApi from '../api/valeraApi';
import CreateValeraForm from './CreateValeraForm';
import './ValeraList.css';

const ValeraList = () => {
    const [valeras, setValeras] = useState([]);
    const [filteredValeras, setFilteredValeras] = useState([]);
    const [searchTerm, setSearchTerm] = useState('');
    const [showCreateForm, setShowCreateForm] = useState(false);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    const navigate = useNavigate();

    // Загрузка списка Валер
    const loadValeras = async () => {
        try {
            setLoading(true);
            const data = await valeraApi.getAll();
            // Добавляем имена для демонстрации (в реальности имена должны быть в БД)
            const valerasWithNames = data.map((v, index) => ({
                ...v,
                name: `Валера ${v.id}`
            }));
            setValeras(valerasWithNames);
            setFilteredValeras(valerasWithNames);
            setError(null);
        } catch (err) {
            setError('Ошибка при загрузке списка Валер');
            console.error(err);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        loadValeras();
    }, []);

    // Фильтрация при поиске
    useEffect(() => {
        const filtered = valeras.filter(valera =>
            valera.name?.toLowerCase().includes(searchTerm.toLowerCase())
        );
        setFilteredValeras(filtered);
    }, [searchTerm, valeras]);

    const handleValeraClick = (id) => {
        navigate(`/valera/${id}`);
    };

    const handleCreateSuccess = () => {
        setShowCreateForm(false);
        loadValeras(); // Перезагружаем список
    };

    if (loading) return <div className="loading">Загрузка...</div>;
    if (error) return <div className="error">{error}</div>;

    return (
        <div className="valera-list-container">
            <div className="header">
                <h1>Наши Валеры</h1>
                <button 
                    className="create-button"
                    onClick={() => setShowCreateForm(true)}
                >
                    + Создать Валеру
                </button>
            </div>

            <div className="search-bar">
                <input
                    type="text"
                    placeholder="Поиск по имени..."
                    value={searchTerm}
                    onChange={(e) => setSearchTerm(e.target.value)}
                />
            </div>

            {showCreateForm && (
                <CreateValeraForm
                    onSuccess={handleCreateSuccess}
                    onCancel={() => setShowCreateForm(false)}
                />
            )}

            <div className="valera-grid">
                {filteredValeras.map((valera) => (
                    <div
                        key={valera.id}
                        className="valera-card"
                        onClick={() => handleValeraClick(valera.id)}
                    >
                        <h3>{valera.name}</h3>
                        <div className="stats-preview">
                            <div className="stat">
                                <span>❤️ Здоровье:</span>
                                <div className="progress-bar">
                                    <div 
                                        className="progress health" 
                                        style={{width: `${valera.health}%`}}
                                    ></div>
                                </div>
                                <span>{valera.health}</span>
                            </div>
                            <div className="stat">
                                <span>🍺 Алкоголь:</span>
                                <div className="progress-bar">
                                    <div 
                                        className="progress mana" 
                                        style={{width: `${valera.mana}%`}}
                                    ></div>
                                </div>
                                <span>{valera.mana}</span>
                            </div>
                            <div className="stat">
                                <span>😊 Радость:</span>
                                <span>{valera.joy}/10</span>
                            </div>
                            <div className="stat">
                                <span>😴 Усталость:</span>
                                <span>{valera.fatigue}</span>
                            </div>
                            <div className="stat">
                                <span>💵 Деньги:</span>
                                <span>${valera.cash}</span>
                            </div>
                        </div>
                    </div>
                ))}
            </div>

            {filteredValeras.length === 0 && (
                <div className="no-results">
                    Валеры с таким именем не найдены
                </div>
            )}
        </div>
    );
};

export default ValeraList;