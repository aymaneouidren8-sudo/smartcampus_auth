import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import * as signalR from '@microsoft/signalr';
import axios from 'axios';

// URL de l'API de Notification (À ajuster si ton port Kestrel change)
const NOTIF_API_BASE_URL = "http://localhost:5153/api/notifications";

export default function Navbar() {
  const navigate = useNavigate();
  const userEmail = localStorage.getItem('userEmail') || 'Utilisateur';
  const userId = localStorage.getItem('userId');

  const [notifications, setNotifications] = useState([]);
  const [unreadCount, setUnreadCount] = useState(0);
  const [isNotifOpen, setIsNotifOpen] = useState(false);
  const [toastNotif, setToastNotif] = useState(null);

  useEffect(() => {
    if (!userId) return;

    // 1. Charger l'historique depuis la BDD au démarrage
    const fetchHistory = async () => {
      try {
        const response = await axios.get(`${NOTIF_API_BASE_URL}/user/${userId}`);
        const history = response.data;
        setNotifications(history);
        // Compter uniquement celles qui ne sont pas lues
        setUnreadCount(history.filter(n => !n.isRead).length);
      } catch (error) {
        console.error("Erreur chargement historique :", error);
      }
    };
    fetchHistory();

    // 2. Initialiser SignalR pour le Temps Réel
    const connection = new signalR.HubConnectionBuilder()
      .withUrl("http://localhost:5153/ws-notifications")
      .withAutomaticReconnect()
      .build();

    connection.start()
      .then(() => connection.invoke("RegisterUser", userId))
      .catch(err => console.error("Erreur SignalR : ", err));

    connection.on("ReceiveNotification", (notification) => {
      setNotifications(prev => [notification, ...prev]);
      setUnreadCount(prev => prev + 1);
      
      setToastNotif(notification);
      setTimeout(() => setToastNotif(null), 5000);
    });

    return () => connection.stop();
  }, [userId]);

  // 3. Fonction pour marquer UNE notification comme lue (Clic sur l'élément)
  const handleMarkAsRead = async (notifId, isAlreadyRead) => {
    if (isAlreadyRead) return; // Inutile de rappeler l'API si c'est déjà lu

    try {
      await axios.patch(`${NOTIF_API_BASE_URL}/${notifId}/read`);
      // Mise à jour de l'état visuel local
      setNotifications(prev => 
        prev.map(n => n.id === notifId ? { ...n, isRead: true } : n)
      );
      setUnreadCount(prev => Math.max(0, prev - 1));
    } catch (error) {
      console.error("Erreur lors du marquage comme lu", error);
    }
  };

  // 4. Fonction pour TOUT marquer comme lu
  const handleMarkAllAsRead = async (e) => {
    e.stopPropagation();
    try {
      await axios.patch(`${NOTIF_API_BASE_URL}/user/${userId}/read-all`);
      setNotifications(prev => prev.map(n => ({ ...n, isRead: true })));
      setUnreadCount(0);
    } catch (error) {
      console.error("Erreur lors du marquage global", error);
    }
  };

  const handleLogout = () => {
    localStorage.clear();
    navigate('/login');
  };

  return (
    <>
      <header className="h-16 bg-white shadow-sm flex items-center justify-between px-6 z-10 relative">
        <div className="flex items-center">
          <span className="text-gray-800 font-medium">Administration du campus</span>
        </div>
        
        <div className="flex items-center space-x-6">
          <div className="relative cursor-pointer" onClick={() => setIsNotifOpen(!isNotifOpen)}>
            <svg className="w-6 h-6 text-gray-600 hover:text-blue-600 transition" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9"></path>
            </svg>
            
            {unreadCount > 0 && (
              <span className="absolute -top-1 -right-1 bg-red-500 text-white text-[10px] font-bold w-4 h-4 rounded-full flex items-center justify-center animate-bounce">
                {unreadCount}
              </span>
            )}

            {isNotifOpen && (
              <div className="absolute right-0 mt-3 w-96 bg-white border border-gray-100 rounded-lg shadow-2xl z-50 overflow-hidden" onClick={e => e.stopPropagation()}>
                <div className="bg-blue-50 px-4 py-3 border-b border-gray-100 flex justify-between items-center">
                  <span className="font-bold text-sm text-blue-800">Dernières alertes</span>
                  {unreadCount > 0 && (
                    <span className="text-xs text-blue-600 cursor-pointer hover:underline font-semibold" onClick={handleMarkAllAsRead}>
                      Tout marquer lu
                    </span>
                  )}
                </div>
                <div className="max-h-80 overflow-y-auto">
                  {notifications.length === 0 ? (
                    <div className="p-6 text-center text-gray-400 text-sm">Aucune notification</div>
                  ) : (
                    notifications.map((notif) => (
                      <div 
                        key={notif.id} 
                        onClick={() => handleMarkAsRead(notif.id, notif.isRead)}
                        // 🔥 CSS DYNAMIQUE : Si c'est lu, on grise l'arrière plan et on rend le texte moins fort
                        className={`px-4 py-3 border-b border-gray-50 transition cursor-pointer 
                          ${notif.isRead ? 'bg-gray-50 opacity-60' : 'bg-white hover:bg-blue-50 border-l-4 border-l-blue-500'}`}
                      >
                        <p className={`text-sm ${notif.isRead ? 'font-medium text-gray-600' : 'font-bold text-gray-900'}`}>
                          {notif.title}
                        </p>
                        <p className={`text-xs mt-1 ${notif.isRead ? 'text-gray-500' : 'text-gray-700'}`}>
                          {notif.content}
                        </p>
                        <p className="text-[10px] text-gray-400 mt-2">{new Date(notif.createdAt).toLocaleTimeString()}</p>
                      </div>
                    ))
                  )}
                </div>
              </div>
            )}
          </div>

          <div className="flex items-center space-x-2">
            <div className="w-8 h-8 rounded-full bg-blue-100 flex items-center justify-center text-blue-700 font-bold">
              {userEmail.charAt(0).toUpperCase()}
            </div>
            <span className="text-sm font-medium text-gray-700">{userEmail}</span>
          </div>
          
          <button onClick={handleLogout} className="text-sm text-red-600 hover:text-red-800 font-medium px-3 py-1 rounded-md hover:bg-red-50 transition">
            Déconnexion
          </button>
        </div>
      </header>

      {toastNotif && (
        <div className="fixed bottom-6 right-6 bg-white border-l-4 border-blue-500 rounded-lg shadow-2xl p-4 w-80 animate-in slide-in-from-bottom-5 fade-in duration-300 z-50 cursor-pointer" onClick={() => handleMarkAsRead(toastNotif.id, false)}>
          <div className="flex justify-between items-start">
            <div>
              <h4 className="font-bold text-gray-800 text-sm">{toastNotif.title}</h4>
              <p className="text-xs text-gray-600 mt-1">{toastNotif.content}</p>
            </div>
            <button onClick={(e) => { e.stopPropagation(); setToastNotif(null); }} className="text-gray-400 hover:text-gray-600">&times;</button>
          </div>
        </div>
      )}
    </>
  );
}