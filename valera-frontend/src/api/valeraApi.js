import axios from 'axios';

const API_BASE_URL = 'http://localhost:5194/api';

// Создаем экземпляр axios с перехватчиками
const apiClient = axios.create({
    baseURL: API_BASE_URL
});

// Добавляем токен к каждому запросу
apiClient.interceptors.request.use(
    (config) => {
        const token = localStorage.getItem('token');
        if (token) {
            config.headers.Authorization = `Bearer ${token}`;
        }
        return config;
    },
    (error) => {
        return Promise.reject(error);
    }
);

// Обрабатываем ошибки ответов
apiClient.interceptors.response.use(
    (response) => response,
    (error) => {
        if (error.response?.status === 401) {
            // Неавторизован - очищаем токен и перенаправляем на логин
            localStorage.removeItem('token');
            window.location.href = '/login';
        }
        return Promise.reject(error);
    }
);

const valeraApi = {
    // Для администратора - все Валеры
    getAll: async () => {
        const response = await apiClient.get('/Valera');
        return response.data;
    },

    // Для обычного пользователя - только свои Валеры
    getMyValeras: async () => {
        const response = await apiClient.get('/Valera/my');
        return response.data;
    },

getById: async (id) => {
    try {
        console.log(`📥 Запрос Валеры с ID ${id}...`);
        const response = await apiClient.get(`/Valera/${id}`);
        console.log('📥 Ответ getById:', response.data);
        return response.data;
    } catch (error) {
        console.error(`Ошибка в getById для ${id}:`, error);
        throw error;
    }
},

    create: async (data) => {
        const response = await apiClient.post('/Valera', data);
        return response.data;
    },

    update: async (id, data) => {
        const response = await apiClient.put(`/Valera/${id}`, data);
        return response.data;
    },

    delete: async (id) => {
        await apiClient.delete(`/Valera/${id}`);
    },

    performAction: async (id, action) => {
        const response = await apiClient.post(`/Valera/${id}/action/${action}`);
        return response.data;
    },

    reset: async (id) => {
        const response = await apiClient.post(`/Valera/${id}/reset`);
        return response.data;
    }
};

export default valeraApi;