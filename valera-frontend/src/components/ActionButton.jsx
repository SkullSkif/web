import React from 'react';
import './ActionButton.css';

const ActionButton = ({ onClick, disabled, icon, label, description }) => {
    return (
        <button 
            className={`action-button ${disabled ? 'disabled' : ''}`}
            onClick={onClick}
            disabled={disabled}
            title={description}
        >
            <span className="action-icon">{icon}</span>
            <span className="action-label">{label}</span>
            {description && disabled && (
                <span className="action-description">{description}</span>
            )}
        </button>
    );
};

export default ActionButton;