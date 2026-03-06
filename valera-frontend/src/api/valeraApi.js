import axios from 'axios';

const API_BASE_URL = 'http://localhost:5194/api';

const valeraApi = {
    // Получить всех Валер
    getAll: async () => {
        try {
            const response = await axios.get(`${API_BASE_URL}/Valera`);
            return response.data;
        } catch (error) {
            console.error('Ошибка при получении списка:', error);
            throw error;
        }
    },

    // Получить Валеру по ID
    getById: async (id) => {
        try {
            const response = await axios.get(`${API_BASE_URL}/Valera/${id}`);
            return response.data;
        } catch (error) {
            console.error(`Ошибка при получении Валеры ${id}:`, error);
            throw error;
        }
    },

    // Создать нового Валеру
    create: async (data) => {
        try {
            const response = await axios.post(`${API_BASE_URL}/Valera`, data);
            return response.data;
        } catch (error) {
            console.error('Ошибка при создании:', error);
            throw error;
        }
    },

    // Обновить Валеру
    update: async (id, data) => {
        try {
            const response = await axios.put(`${API_BASE_URL}/Valera/${id}`, data);
            return response.data;
        } catch (error) {
            console.error(`Ошибка при обновлении Валеры ${id}:`, error);
            throw error;
        }
    },

    // Удалить Валеру
    delete: async (id) => {
        try {
            await axios.delete(`${API_BASE_URL}/Valera/${id}`);
        } catch (error) {
            console.error(`Ошибка при удалении Валеры ${id}:`, error);
            throw error;
        }
    },

    // Выполнить действие
performAction: async (id, action) => {
    try {
        // Уберите лишние слеши в URL
        const url = `${API_BASE_URL}/Valera/${id}/action/${action}`;
        console.log('URL:', url);
        
        const response = await axios.post(url);
        console.log('Ответ:', response.data);
        return response.data;
    } catch (error) {
        console.error('Ошибка:', error);
        throw error;
    }
},

    // Сбросить параметры
    reset: async (id) => {
        try {
            const response = await axios.post(`${API_BASE_URL}/Valera/${id}/reset`);
            return response.data;
        } catch (error) {
            console.error(`Ошибка при сбросе Валеры ${id}:`, error);
            throw error;
        }
    }
};

export default valeraApi;