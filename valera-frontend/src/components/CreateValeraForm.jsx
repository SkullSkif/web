import React, { useState } from 'react';
import valeraApi from '../api/valeraApi';
import './CreateValeraForm.css';

const CreateValeraForm = ({ onSuccess, onCancel }) => {
    const [formData, setFormData] = useState({
        name: '',
        health: 100,
        mana: 0,
        joy: 0,
        fatigue: 0,
        cash: 0
    });
    const [errors, setErrors] = useState({});
    const [submitting, setSubmitting] = useState(false);

    const validate = () => {
        const newErrors = {};
        
        if (!formData.name.trim()) {
            newErrors.name = 'Имя обязательно';
        }
        if (formData.health < 0 || formData.health > 100) {
            newErrors.health = 'Здоровье должно быть от 0 до 100';
        }
        if (formData.mana < 0 || formData.mana > 100) {
            newErrors.mana = 'Алкоголь должен быть от 0 до 100';
        }
        if (formData.joy < -10 || formData.joy > 10) {
            newErrors.joy = 'Жизнерадостность должна быть от -10 до 10';
        }
        if (formData.fatigue < 0 || formData.fatigue > 100) {
            newErrors.fatigue = 'Усталость должна быть от 0 до 100';
        }
        if (formData.cash < 0) {
            newErrors.cash = 'Деньги не могут быть отрицательными';
        }

        setErrors(newErrors);
        return Object.keys(newErrors).length === 0;
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        
        if (!validate()) return;

        setSubmitting(true);
        try {
            await valeraApi.create(formData);
            onSuccess();
        } catch (error) {
            console.error('Ошибка при создании Валеры:', error);
            alert('Не удалось создать Валеру');
        } finally {
            setSubmitting(false);
        }
    };

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData(prev => ({
            ...prev,
            [name]: name === 'name' ? value : Number(value)
        }));
    };

    return (
        <div className="modal-overlay">
            <div className="modal">
                <h2>Создание нового Валеры</h2>
                
                <form onSubmit={handleSubmit}>
                    <div className="form-group">
                        <label>Имя Валеры:</label>
                        <input
                            type="text"
                            name="name"
                            value={formData.name}
                            onChange={handleChange}
                            className={errors.name ? 'error' : ''}
                        />
                        {errors.name && <span className="error-text">{errors.name}</span>}
                    </div>

                    <div className="form-group">
                        <label>Здоровье (0-100):</label>
                        <input
                            type="number"
                            name="health"
                            min="0"
                            max="100"
                            value={formData.health}
                            onChange={handleChange}
                            className={errors.health ? 'error' : ''}
                        />
                        {errors.health && <span className="error-text">{errors.health}</span>}
                    </div>

                    <div className="form-group">
                        <label>Алкоголь (0-100):</label>
                        <input
                            type="number"
                            name="mana"
                            min="0"
                            max="100"
                            value={formData.mana}
                            onChange={handleChange}
                            className={errors.mana ? 'error' : ''}
                        />
                        {errors.mana && <span className="error-text">{errors.mana}</span>}
                    </div>

                    <div className="form-group">
                        <label>Жизнерадостность (-10 до 10):</label>
                        <input
                            type="number"
                            name="joy"
                            min="-10"
                            max="10"
                            value={formData.joy}
                            onChange={handleChange}
                            className={errors.joy ? 'error' : ''}
                        />
                        {errors.joy && <span className="error-text">{errors.joy}</span>}
                    </div>

                    <div className="form-group">
                        <label>Усталость (0-100):</label>
                        <input
                            type="number"
                            name="fatigue"
                            min="0"
                            max="100"
                            value={formData.fatigue}
                            onChange={handleChange}
                            className={errors.fatigue ? 'error' : ''}
                        />
                        {errors.fatigue && <span className="error-text">{errors.fatigue}</span>}
                    </div>

                    <div className="form-group">
                        <label>Деньги:</label>
                        <input
                            type="number"
                            name="cash"
                            min="0"
                            value={formData.cash}
                            onChange={handleChange}
                            className={errors.cash ? 'error' : ''}
                        />
                        {errors.cash && <span className="error-text">{errors.cash}</span>}
                    </div>

                    <div className="form-actions">
                        <button type="submit" disabled={submitting}>
                            {submitting ? 'Создание...' : 'Создать'}
                        </button>
                        <button type="button" onClick={onCancel} disabled={submitting}>
                            Отмена
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
};

export default CreateValeraForm;