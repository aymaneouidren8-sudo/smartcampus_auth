import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import authService from '../services/authService'; // Import de notre service

export default function AdminDashboard() {
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');
  
  // États pour les informations de session
  const [userEmail, setUserEmail] = useState('');
  const [userRoles, setUserRoles] = useState([]);
  const [lastLogin, setLastLogin] = useState('');
  const [logs, setLogs] = useState([]);

  const navigate = useNavigate();

  // Chargement initial des données de session
  useEffect(() => {
    const token = localStorage.getItem('token');
    if (!token) {
      navigate('/login');
      return;
    }

    setUserEmail(localStorage.getItem('userEmail') || '');
    
    try {
      setUserRoles(JSON.parse(localStorage.getItem('userRoles')) || []);
    } catch {
      setUserRoles([]);
    }

    const storedDate = localStorage.getItem('lastLogin');
    if (storedDate && storedDate !== "undefined") {
        const dateObj = new Date(storedDate);
        setLastLogin(dateObj.toLocaleString('fr-FR', { dateStyle: 'long', timeStyle: 'short' }));
    } else {
        setLastLogin("Première connexion !");
    }
  }, [navigate]);

  // Appel au service pour récupérer les logs
  const fetchLogs = async () => {
    setError('');
    try {
      const data = await authService.getLogs();
      setLogs(data);
    } catch (err) {
      setError(err.message);
    }
  };
  
  // Appel au service pour tester les droits
  const handleTestAdmin = async () => {
    setMessage('');
    setError('');
    try {
      const data = await authService.testAdmin();
      setMessage(data.message);
    } catch (err) {
      setError(err.message);
    }
  };

  return (
    <div className="max-w-5xl mx-auto space-y-6">
      {/* Titre de la page */}
      <div className="mb-8">
        <h1 className="text-3xl font-bold text-gray-800">Tableau de bord</h1>
        <p className="text-gray-600">Vue d'ensemble et audit du système d'authentification.</p>
      </div>

      {/* Carte d'Identité Session */}
      <div className="bg-white rounded-xl shadow-sm border border-gray-200 p-6 flex items-center justify-between">
        <div className="space-y-1">
          <p className="text-sm text-gray-500 uppercase font-semibold tracking-wider">Session active</p>
          <p className="text-lg font-medium text-gray-800">{userEmail}</p>
        </div>
        <div className="text-right space-y-1 border-l pl-6">
          <p className="text-sm text-gray-500 font-semibold uppercase tracking-wider">Dernière connexion</p>
          <p className="text-gray-700">{lastLogin}</p>
        </div>
      </div>

      {/* Zone d'actions */}
      <div className="bg-white rounded-xl shadow-sm border border-gray-200 p-6">
        <h2 className="text-lg font-bold text-gray-800 mb-4">Actions de contrôle</h2>
        <div className="flex flex-wrap gap-4">
          <button 
            onClick={handleTestAdmin} 
            className="flex-1 min-w-[200px] bg-blue-600 hover:bg-blue-700 text-white font-bold py-3 px-6 rounded-lg transition-all active:scale-95 shadow-md"
          >
            Vérifier droits Admin
          </button>
          <button 
            onClick={fetchLogs} 
            className="flex-1 min-w-[200px] bg-white border-2 border-blue-600 text-blue-600 hover:bg-blue-50 font-bold py-3 px-6 rounded-lg transition-all active:scale-95"
          >
            Rafraîchir les logs
          </button>
        </div>

        {/* Retours API */}
        <div className="mt-6">
          {message && (
            <div className="rounded-lg border-l-4 border-green-500 bg-green-50 p-4 text-green-800 animate-in fade-in duration-500">
              <p className="font-bold flex items-center">
                <span className="mr-2">✅</span> Accès autorisé
              </p>
              <p className="text-sm">{message}</p>
            </div>
          )}

          {error && (
            <div className="rounded-lg border-l-4 border-red-500 bg-red-50 p-4 text-red-800 animate-in fade-in duration-500">
              <p className="font-bold flex items-center">
                <span className="mr-2">❌</span> Erreur
              </p>
              <p className="text-sm">{error}</p>
            </div>
          )}
        </div>
      </div>

      {/* Journal d'Audit */}
      {logs.length > 0 && (
        <div className="bg-white rounded-xl shadow-sm border border-gray-200 overflow-hidden">
          <div className="p-6 border-b border-gray-100">
            <h2 className="text-lg font-bold text-gray-800">Journal d'Audit Système</h2>
          </div>
          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm text-gray-600">
              <thead className="bg-gray-50 text-xs uppercase text-gray-500 font-bold">
                <tr>
                  <th className="px-6 py-4">Horodatage</th>
                  <th className="px-6 py-4">Événement</th>
                  <th className="px-6 py-4">Détails de l'opération</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100">
                {logs.map((log) => (
                  <tr key={log.id} className="hover:bg-gray-50 transition-colors">
                    <td className="px-6 py-4 whitespace-nowrap text-gray-500">
                      {new Date(log.timestamp).toLocaleString('fr-FR')}
                    </td>
                    <td className="px-6 py-4">
                      <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-bold leading-4 ${
                        log.action.includes('SUCCESS') ? 'bg-green-100 text-green-800' : 
                        log.action.includes('FAILED') ? 'bg-red-100 text-red-800' : 'bg-blue-100 text-blue-800'
                      }`}>
                        {log.action}
                      </span>
                    </td>
                    <td className="px-6 py-4 text-gray-700">{log.details}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}