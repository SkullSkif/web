import React from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import './Navbar.css';

const Navbar = () => {
    const { user, isAuthenticated, isAdmin, logout } = useAuth();
    const navigate = useNavigate();

    const handleLogout = () => {
        logout();
        navigate('/login');
    };

    if (!isAuthenticated) {
        return null;
    }

    return (
        <nav className="navbar">
            <div className="navbar-container">
                <Link to="/" className="navbar-brand">
                    🎮 Valera Manager
                </Link>
                
                <div className="navbar-menu">
                    <Link to="/" className="navbar-link">
                        Мои Валеры
                    </Link>
                    
                    {isAdmin && (
                        <Link to="/admin" className="navbar-link admin-link">
                            Все Валеры (Админ)
                        </Link>
                    )}
                </div>

                <div className="navbar-user">
                    <span className="user-info">
                        {user?.username} 
                        {isAdmin && <span className="admin-badge">Admin</span>}
                    </span>
                    <button onClick={handleLogout} className="logout-button">
                        Выйти
                    </button>
                </div>
            </div>
        </nav>
    );
};

export default Navbar;