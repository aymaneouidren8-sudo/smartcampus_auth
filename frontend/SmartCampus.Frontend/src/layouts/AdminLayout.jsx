import { Outlet } from 'react-router-dom';
import Sidebar from './Sidebar';
import Navbar from './Navbar';

export default function AdminLayout() {
  return (
    <div className="flex h-screen bg-gray-50 font-sans">
      {/* Barre latérale fixe à gauche */}
      <Sidebar />

      {/* Colonne de droite contenant la Navbar et le contenu de la page */}
      <div className="flex flex-col flex-1 overflow-hidden">
        
        {/* Barre de navigation en haut */}
        <Navbar />

        {/* Zone de contenu défilable (le "Trou" où les pages vont s'injecter) */}
        <main className="flex-1 overflow-x-hidden overflow-y-auto bg-gray-50 p-6">
          <Outlet /> 
        </main>
        
      </div>
    </div>
  );
}