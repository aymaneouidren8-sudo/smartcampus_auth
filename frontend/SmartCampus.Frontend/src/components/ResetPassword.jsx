import { useState, useEffect } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import authService from '../services/authService';
import logo from '../assets/logo_smart_campus.jpg';

export default function ResetPassword() {
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [message, setMessage] = useState({ text: '', type: '' });
  const [loading, setLoading] = useState(false);
  const [email, setEmail] = useState('');
  const [token, setToken] = useState('');

  const navigate = useNavigate();
  const location = useLocation();

  // Au chargement, on extrait l'email et le token depuis l'URL
  useEffect(() => {
    const searchParams = new URLSearchParams(location.search);
    const emailParam = searchParams.get('email');
    const tokenParam = searchParams.get('token');

    if (emailParam && tokenParam) {
      setEmail(emailParam);
      setToken(tokenParam);
    } else {
      setMessage({ text: 'Lien de réinitialisation invalide ou manquant.', type: 'error' });
    }
  }, [location]);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setMessage({ text: '', type: '' });

    if (password !== confirmPassword) {
      setMessage({ text: 'Les mots de passe ne correspondent pas.', type: 'error' });
      return;
    }

    setLoading(true);

    try {
      // On envoie le token, l'email et le NOUVEAU mot de passe
      const response = await authService.resetPassword({ email, token, newPassword: password });
      
      // Si succès, on redirige vers le login avec un message
      navigate('/login', { 
        state: { successMessage: "Votre mot de passe a été réinitialisé avec succès. Vous pouvez maintenant vous connecter." } 
      });
    } catch (err) {
      setMessage({ text: err.message, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="flex min-h-screen items-center justify-center bg-gray-50 p-4">
      <div className="w-full max-w-md rounded-xl bg-white p-8 shadow-lg border border-gray-100">
        
        <div className="mb-8 text-center">
          <img src={logo} alt="Smart Campus Logo" className="mx-auto h-24 w-auto mb-4 drop-shadow-sm" />
          <h1 className="text-2xl font-extrabold text-gray-900">Nouveau mot de passe</h1>
          <p className="text-gray-500 mt-2 text-sm">Veuillez choisir un nouveau mot de passe pour votre compte.</p>
        </div>

        {message.text && (
          <div className={`mb-6 rounded-lg p-4 text-sm font-medium ${
            message.type === 'error' ? 'bg-red-50 text-red-700 border border-red-200' : 'bg-green-50 text-green-700 border border-green-200'
          }`}>
            {message.text}
          </div>
        )}

        {/* On masque le formulaire si le token est manquant */}
        {email && token && (
          <form onSubmit={handleSubmit} className="space-y-4">
            <div>
              <label className="block text-sm font-semibold text-gray-700">Nouveau mot de passe</label>
              <input
                type="password"
                required
                className="mt-1 block w-full rounded-lg border border-gray-300 px-4 py-3 focus:border-blue-500 focus:ring-2 focus:ring-blue-200 outline-none transition-all"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                placeholder="••••••••"
              />
               <p className="mt-1.5 text-[11px] text-gray-500 leading-tight">
                Requis : 8 caractères, 1 majuscule, 1 chiffre et 1 symbole.
              </p>
            </div>

            <div>
              <label className="block text-sm font-semibold text-gray-700">Confirmer le mot de passe</label>
              <input
                type="password"
                required
                className="mt-1 block w-full rounded-lg border border-gray-300 px-4 py-3 focus:border-blue-500 focus:ring-2 focus:ring-blue-200 outline-none transition-all"
                value={confirmPassword}
                onChange={(e) => setConfirmPassword(e.target.value)}
                placeholder="••••••••"
              />
            </div>

            <button
              type="submit"
              disabled={loading}
              className={`w-full rounded-lg bg-blue-600 px-4 py-3 text-white font-bold shadow-md transition-all mt-4
                ${loading ? 'opacity-70 cursor-not-allowed' : 'hover:bg-blue-700 active:scale-[0.98]'}`}
            >
              {loading ? "Mise à jour..." : "Enregistrer le mot de passe"}
            </button>
          </form>
        )}
      </div>
    </div>
  );
}