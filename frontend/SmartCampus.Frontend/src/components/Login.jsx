import { useState } from 'react';
import { Link, useNavigate, useLocation } from 'react-router-dom';
import authService from '../services/authService'; // Import de notre nouveau service
import logo from '../assets/logo_smart_campus.jpg';

export default function Login() {
  const navigate = useNavigate();
  const location = useLocation();

  // États pour capturer les saisies et gérer l'affichage
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  // Message de succès provenant éventuellement d'une redirection après inscription
  const [successMessage, setSuccessMessage] = useState(location.state?.successMessage || '');

  // Fonction de soumission simplifiée grâce au service
  const handleLogin = async (e) => {
    e.preventDefault();
    setError('');
    setSuccessMessage('');
    setLoading(true);

    try {
      // On appelle la méthode login du service. 
      // Le service s'occupe de la requête et du stockage du token/email/rôles.
      await authService.login({ email, password });

      // Si aucune erreur n'est lancée par le service, on redirige
      navigate('/dashboard');
      
      // Optionnel : tu peux garder l'alerte ou la supprimer pour plus de fluidité
      console.log('Connexion réussie !'); 

    } catch (err) {
      // On récupère l'erreur lancée par le service (ex: "Identifiants invalides")
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="flex min-h-screen items-center justify-center bg-gray-50">
      <div className="w-full max-w-md rounded-lg bg-white p-8 shadow-md border border-gray-100">
        
        <div className="mb-8 text-center">
          <img 
            src={logo} 
            alt="Smart Campus Logo" 
            className="mx-auto h-32 w-auto mb-4 drop-shadow-sm" 
          />
          <h1 className="text-3xl font-extrabold text-blue-900 tracking-tight">Smart Campus</h1>
          <p className="text-gray-500 mt-2 font-medium">Connectez-vous à votre espace</p>
        </div>

        {/* Message de succès (Post-inscription) */}
        {successMessage && (
          <div className="mb-4 rounded-md bg-green-50 p-3 text-sm text-green-700 border border-green-200">
            {successMessage}
          </div>
        )}

        {/* Affichage des erreurs d'authentification */}
        {error && (
          <div className="mb-4 rounded-md bg-red-50 p-3 text-sm text-red-700 border border-red-200">
            {error}
          </div>
        )}

        <form onSubmit={handleLogin} className="space-y-6">
          <div>
            <label className="block text-sm font-semibold text-gray-700">Adresse Email</label>
            <input
              type="email"
              required
              className="mt-1 block w-full rounded-md border border-gray-300 px-4 py-2 focus:border-blue-500 focus:ring-2 focus:ring-blue-200 outline-none transition-all"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="votre.email@campus.edu"
            />
          </div>

          <div>
            <label className="block text-sm font-semibold text-gray-700">Mot de passe</label>
            <input
              type="password"
              required
              className="mt-1 block w-full rounded-md border border-gray-300 px-4 py-2 focus:border-blue-500 focus:ring-2 focus:ring-blue-200 outline-none transition-all"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="••••••••"
            />
          </div>
          <div className="text-right mt-1">
            <Link to="/forgot-password" className="text-xs font-semibold text-blue-600 hover:underline">Mot de passe oublié ?</Link>
          </div>

          <button
            type="submit"
            disabled={loading}
            className={`w-full rounded-md bg-blue-600 px-4 py-2.5 text-white font-bold shadow-sm transition-all
              ${loading ? 'opacity-70 cursor-not-allowed' : 'hover:bg-blue-700 active:scale-95'}`}
          >
            {loading ? (
              <span className="flex items-center justify-center">
                <svg className="animate-spin -ml-1 mr-3 h-5 w-5 text-white" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
                  <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4"></circle>
                  <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
                </svg>
                Vérification...
              </span>
            ) : 'Se connecter'}
          </button>
        </form>

        <div className="mt-8 text-center text-sm">
          <p className="text-gray-600">
            Pas encore de compte ?{' '}
            <Link to="/register" className="font-bold text-blue-600 hover:text-blue-500 underline-offset-4 hover:underline">
              S'inscrire gratuitement
            </Link>
          </p>
        </div>

      </div>
    </div>
  );
}