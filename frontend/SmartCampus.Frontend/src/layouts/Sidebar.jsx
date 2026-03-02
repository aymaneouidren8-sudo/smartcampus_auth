import { Link, useLocation } from 'react-router-dom';

export default function Sidebar() {
  const location = useLocation();

  // Petite fonction pour savoir si le lien est actif et le mettre en surbrillance
  const isActive = (path) => location.pathname === path;

  return (
    <aside className="w-64 bg-blue-900 text-white flex flex-col min-h-screen shadow-xl">
      <div className="h-16 flex items-center justify-center border-b border-blue-800">
        <h1 className="text-2xl font-bold tracking-wider">Smart<span className="text-blue-400">Campus</span></h1>
      </div>
      
      <nav className="flex-1 px-4 py-6 space-y-2">
        <Link 
          to="/dashboard" 
          className={`block px-4 py-3 rounded-lg transition-colors ${isActive('/dashboard') ? 'bg-blue-800 text-white' : 'text-blue-200 hover:bg-blue-800 hover:text-white'}`}
        >
          Tableau de bord
        </Link>
        <Link 
          to="#" 
          className="block px-4 py-3 rounded-lg text-blue-200 transition-colors hover:bg-blue-800 hover:text-white"
        >
          Gestion des Salles
        </Link>
        <Link 
          to="#" 
          className="block px-4 py-3 rounded-lg text-blue-200 transition-colors hover:bg-blue-800 hover:text-white"
        >
          Gestion des étudiants
        </Link>
        <Link 
          to="#" 
          className="block px-4 py-3 rounded-lg text-blue-200 transition-colors hover:bg-blue-800 hover:text-white"
        >
          Gestion des professeurs
        </Link>
        <Link 
          to="#" 
          className="block px-4 py-3 rounded-lg text-blue-200 transition-colors hover:bg-blue-800 hover:text-white"
        >
          Gestion des réservations
        </Link>
      </nav>

      <div className="p-4 border-t border-blue-800 text-xs text-blue-400 text-center">
        © 2026 Smart Campus
      </div>
    </aside>
  );
}