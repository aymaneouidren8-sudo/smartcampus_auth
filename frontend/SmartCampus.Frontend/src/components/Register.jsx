import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import authService from '../services/authService'; // Notre nouveau service

export default function Register() {
  // États pour les champs du formulaire
  const [firstName, setFirstName] = useState('');
  const [lastName, setLastName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [role, setRole] = useState('Etudiant');
  
  // État pour les retours utilisateur (erreurs ou chargement)
  const [message, setMessage] = useState({ text: '', type: '' });
  const [loading, setLoading] = useState(false);

  const navigate = useNavigate();

  const handleRegister = async (e) => {
    e.preventDefault();
    setMessage({ text: '', type: '' });
    setLoading(true);

    try {
      // Utilisation du service factorisé
      // On lui passe un objet contenant toutes les données nécessaires
      await authService.register({ 
        firstName, 
        lastName, 
        email, 
        password, 
        role 
      });

      // Si le service ne renvoie pas d'erreur, on redirige vers le login
      // en passant le message de succès via le "state" de la navigation
      navigate('/login', { 
        state: { successMessage: "Inscription réussie ! Vous pouvez vous connecter dès maintenant." } 
      });

    } catch (err) {
      // Capture de l'erreur lancée par le service
      setMessage({ text: err.message, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="flex min-h-screen items-center justify-center bg-gray-50 p-4">
      <div className="w-full max-w-md rounded-xl bg-white p-8 shadow-lg border border-gray-100">
        
        <div className="mb-8 text-center">
          <h1 className="text-3xl font-extrabold text-gray-900">Smart Campus</h1>
          <p className="text-gray-500 mt-2">Rejoignez la plateforme intelligente</p>
        </div>

        {/* Affichage des messages d'erreur uniquement (le succès redirige) */}
        {message.text && (
          <div className={`mb-6 rounded-lg p-4 text-sm font-medium ${
            message.type === 'error' ? 'bg-red-50 text-red-700 border border-red-200' : 'bg-green-50 text-green-700 border border-green-200'
          }`}>
            {message.text}
          </div>
        )}

        <form onSubmit={handleRegister} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-semibold text-gray-700">Prénom</label>
              <input
                type="text"
                required
                className="mt-1 block w-full rounded-lg border border-gray-300 px-3 py-2.5 focus:border-blue-500 focus:ring-2 focus:ring-blue-200 outline-none transition-all"
                value={firstName}
                onChange={(e) => setFirstName(e.target.value)}
                placeholder="Jean"
              />
            </div>
            <div>
              <label className="block text-sm font-semibold text-gray-700">Nom</label>
              <input
                type="text"
                required
                className="mt-1 block w-full rounded-lg border border-gray-300 px-3 py-2.5 focus:border-blue-500 focus:ring-2 focus:ring-blue-200 outline-none transition-all"
                value={lastName}
                onChange={(e) => setLastName(e.target.value)}
                placeholder="Dupont"
              />
            </div>
          </div>

          <div>
            <label className="block text-sm font-semibold text-gray-700">Adresse Email</label>
            <input
              type="email"
              required
              className="mt-1 block w-full rounded-lg border border-gray-300 px-3 py-2.5 focus:border-blue-500 focus:ring-2 focus:ring-blue-200 outline-none transition-all"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="jean.dupont@campus.edu"
            />
          </div>

          <div>
            <label className="block text-sm font-semibold text-gray-700">Mot de passe</label>
            <input
              type="password"
              required
              className="mt-1 block w-full rounded-lg border border-gray-300 px-3 py-2.5 focus:border-blue-500 focus:ring-2 focus:ring-blue-200 outline-none transition-all"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="••••••••"
            />
            <p className="mt-1.5 text-[11px] text-gray-500 leading-tight">
              Requis : 8 caractères, 1 majuscule, 1 chiffre et 1 symbole.
            </p>
          </div>

          <div>
            <label className="block text-sm font-semibold text-gray-700">Rôle au sein du campus</label>
            <select
              className="mt-1 block w-full rounded-lg border border-gray-300 bg-white px-3 py-2.5 focus:border-blue-500 focus:ring-2 focus:ring-blue-200 outline-none transition-all cursor-pointer"
              value={role}
              onChange={(e) => setRole(e.target.value)}
            >
              <option value="Etudiant">Étudiant</option>
              <option value="Professeur">Professeur</option>
              <option value="Admin">Administrateur</option>
            </select>
          </div>

          <button
            type="submit"
            disabled={loading}
            className={`w-full rounded-lg bg-green-600 px-4 py-3 text-white font-bold shadow-md transition-all mt-4
              ${loading ? 'opacity-70 cursor-not-allowed' : 'hover:bg-green-700 active:scale-[0.98]'}`}
          >
            {loading ? (
              <span className="flex items-center justify-center">
                <svg className="animate-spin h-5 w-5 mr-3 text-white" viewBox="0 0 24 24">
                  <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" fill="none"></circle>
                  <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
                </svg>
                Création du compte...
              </span>
            ) : "Créer mon compte"}
          </button>
        </form>

        <div className="mt-8 text-center text-sm">
          <p className="text-gray-600">
            Déjà inscrit ?{' '}
            <Link to="/login" className="font-bold text-green-600 hover:text-green-700 hover:underline underline-offset-4">
              Connectez-vous ici
            </Link>
          </p>
        </div>

      </div>
    </div>
  );
}