import api from './api'; // Import de l'instance Axios

const authService = {
    // Inscription
    register: async (userData) => {
        try {
            const response = await api.post('/auth/register', userData);
            return response.data;
        } catch (error) {
            // Axios place l'erreur du backend dans error.response.data
            throw new Error(error.response?.data?.message || "Erreur d'inscription");
        }
    },

    // Connexion
    login: async (credentials) => {
        try {
            const response = await api.post('/auth/login', credentials);
            const data = response.data;

            localStorage.setItem('token', data.token);
            localStorage.setItem('userId', data.id);
            localStorage.setItem('userEmail', data.email);
            localStorage.setItem('userRoles', JSON.stringify(data.roles));
            if (data.lastLogin) localStorage.setItem('lastLogin', data.lastLogin);

            return data;
        } catch (error) {
            throw new Error(error.response?.data?.message || "Identifiants invalides");
        }
    },

    // Récupération des logs (Plus besoin de headers manuels !)
    getLogs: async () => {
        try {
            const response = await api.get('/auth/logs');
            return response.data;
        } catch (error) {
            throw new Error("Impossible de récupérer les logs");
        }
    },

    forgotPassword: async (email) => {
        try {
            const response = await api.post('/auth/forgot-password', { email });
            return response.data;
        } catch (error) {
            throw new Error(error.response?.data?.message || "Erreur lors de la demande");
        }
    },

    resetPassword: async (data) => {
        try {
            // data contient { email, token, newPassword }
            const response = await api.post('/auth/reset-password', data);
            return response.data;
        } catch (error) {
            throw new Error(error.response?.data?.message || "Erreur lors de la réinitialisation.");
        }
    },

    // Test Admin
    testAdmin: async () => {
        try {
            const response = await api.get('/auth/test-admin');
            return response.data;
        } catch (error) {
            throw new Error(error.response?.data?.message || "Accès refusé");
        }
    },

    logout: () => {
        localStorage.clear();
        window.location.href = '/login';
    }
};

export default authService;