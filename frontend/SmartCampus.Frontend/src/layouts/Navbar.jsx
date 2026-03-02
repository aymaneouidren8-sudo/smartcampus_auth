import { useNavigate } from 'react-router-dom';

export default function Navbar() {
  const navigate = useNavigate();
  const userEmail = localStorage.getItem('userEmail') || 'Utilisateur';
  
  // On déplace la logique de déconnexion ici, car elle est globale à l'application
  const handleLogout = () => {
    localStorage.clear();
    navigate('/login');
  };

  return (
    <header className="h-16 bg-white shadow-sm flex items-center justify-between px-6 z-10">
      <div className="flex items-center">
        <span className="text-gray-800 font-medium">Administration du campus</span>
      </div>
      
      <div className="flex items-center space-x-4">
        <div className="flex items-center space-x-2">
          <div className="w-8 h-8 rounded-full bg-blue-100 flex items-center justify-center text-blue-700 font-bold">
            {userEmail.charAt(0).toUpperCase()}
          </div>
          <span className="text-sm font-medium text-gray-700">{userEmail}</span>
        </div>
        
        <button 
          onClick={handleLogout}
          className="text-sm text-red-600 hover:text-red-800 font-medium px-3 py-1 rounded-md hover:bg-red-50 transition"
        >
          Déconnexion
        </button>
      </div>
    </header>
  );
}