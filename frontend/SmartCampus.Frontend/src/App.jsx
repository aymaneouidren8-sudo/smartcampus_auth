import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import Login from './components/Login';
import Register from './components/Register';
import ForgotPassword from './components/ForgotPassword'; // 🔥 AJOUT DE L'IMPORT
import AdminDashboard from './components/AdminDashboard';
import AdminLayout from './layouts/AdminLayout';
import ResetPassword from './components/ResetPassword';

function App() {
  return (
    <Router>
      <Routes>
        {/* Redirection par défaut */}
        <Route path="/" element={<Navigate to="/login" replace />} />
        
        {/* === ROUTES PUBLIQUES (Non connectées) === */}
        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />
        <Route path="/forgot-password" element={<ForgotPassword />} /> {/* 🔥 NOUVELLE ROUTE */}
        <Route path="/reset-password" element={<ResetPassword />} />
        
        {/* === ROUTES PRIVÉES (Connectées - via le Layout) === */}
        <Route element={<AdminLayout />}>
          <Route path="/dashboard" element={<AdminDashboard />} />
          {/* Les futures pages (Gestion salles, étudiants, etc.) viendront ici */}
        </Route>

      </Routes>
    </Router>
  );
}

export default App;