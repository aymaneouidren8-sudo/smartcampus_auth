import { useState } from 'react';
import { Link } from 'react-router-dom';
import authService from '../services/authService';
import logo from '../assets/logo_smart_campus.jpg';

export default function ForgotPassword() {
  const [email, setEmail] = useState('');
  const [message, setMessage] = useState({ text: '', type: '' });
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setMessage({ text: '', type: '' });
    setLoading(true);

    try {
      const response = await authService.forgotPassword(email);
      // On affiche le message générique de sécurité du backend
      setMessage({ text: response.message, type: 'success' });
      setEmail(''); // On vide le champ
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
          <h1 className="text-2xl font-extrabold text-gray-900">Mot de passe oublié</h1>
          <p className="text-gray-500 mt-2 text-sm">Entrez votre email pour recevoir un lien de réinitialisation.</p>
        </div>

        {message.text && (
          <div className={`mb-6 rounded-lg p-4 text-sm font-medium ${
            message.type === 'error' ? 'bg-red-50 text-red-700 border border-red-200' : 'bg-blue-50 text-blue-700 border border-blue-200'
          }`}>
            {message.text}
          </div>
        )}

        <form onSubmit={handleSubmit} className="space-y-6">
          <div>
            <label className="block text-sm font-semibold text-gray-700">Adresse Email</label>
            <input
              type="email"
              required
              className="mt-1 block w-full rounded-lg border border-gray-300 px-4 py-3 focus:border-blue-500 focus:ring-2 focus:ring-blue-200 outline-none transition-all"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="votre.email@campus.edu"
            />
          </div>

          <button
            type="submit"
            disabled={loading || message.type === 'success'}
            className={`w-full rounded-lg bg-blue-600 px-4 py-3 text-white font-bold shadow-md transition-all 
              ${(loading || message.type === 'success') ? 'opacity-70 cursor-not-allowed' : 'hover:bg-blue-700 active:scale-[0.98]'}`}
          >
            {loading ? "Envoi en cours..." : "Envoyer le lien"}
          </button>
        </form>

        <div className="mt-8 text-center text-sm">
          <Link to="/login" className="font-bold text-gray-600 hover:text-gray-900 hover:underline underline-offset-4 flex items-center justify-center">
            <svg className="w-4 h-4 mr-1" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M10 19l-7-7m0 0l7-7m-7 7h18"></path></svg>
            Retour à la connexion
          </Link>
        </div>

      </div>
    </div>
  );
}