import React, { createContext, useState, useContext, useEffect } from 'react';
import axios from 'axios';

const AuthContext = createContext(null);

export const useAuth = () => {
    const context = useContext(AuthContext);
    if (!context) {
        throw new Error('useAuth must be used within an AuthProvider');
    }
    return context;
};

export const AuthProvider = ({ children }) => {
    const [user, setUser] = useState(null);
    const [loading, setLoading] = useState(true);
    const [token, setToken] = useState(localStorage.getItem('token'));

    useEffect(() => {
        if (token) {
            // Декодируем токен (простой парсинг)
            try {
                const payload = JSON.parse(atob(token.split('.')[1]));
                setUser({
                    id: payload.nameid,
                    email: payload.email,
                    username: payload.name,
                    role: payload.role
                });
            } catch (e) {
                console.error('Ошибка при декодировании токена', e);
                logout();
            }
        }
        setLoading(false);
    }, [token]);

    const login = async (email, password) => {
        try {
            const response = await axios.post('http://localhost:5194/api/Auth/login', {
                email,
                password
            });
            
            const { token, email: userEmail, username, role, userId } = response.data;
            
            localStorage.setItem('token', token);
            setToken(token);
            setUser({
                id: userId,
                email: userEmail,
                username,
                role
            });
            
            return { success: true };
        } catch (error) {
            console.error('Ошибка входа:', error);
            return { 
                success: false, 
                message: error.response?.data?.message || 'Ошибка при входе' 
            };
        }
    };

    const register = async (email, password, username) => {
        try {
            const response = await axios.post('http://localhost:5194/api/Auth/register', {
                email,
                password,
                username
            });
            
            const { token, email: userEmail, username: userName, role, userId } = response.data;
            
            localStorage.setItem('token', token);
            setToken(token);
            setUser({
                id: userId,
                email: userEmail,
                username: userName,
                role
            });
            
            return { success: true };
        } catch (error) {
            console.error('Ошибка регистрации:', error);
            return { 
                success: false, 
                message: error.response?.data?.message || 'Ошибка при регистрации' 
            };
        }
    };

    const logout = () => {
        localStorage.removeItem('token');
        setToken(null);
        setUser(null);
    };

    const value = {
        user,
        login,
        register,
        logout,
        isAuthenticated: !!user,
        isAdmin: user?.role === 'Admin'
    };

    return (
        <AuthContext.Provider value={value}>
            {!loading && children}
        </AuthContext.Provider>
    );
};