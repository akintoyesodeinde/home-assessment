import { useState, useEffect } from 'react';
import { isAuthenticated, logout, checkHealth } from './api';
import LoginForm from './components/LoginForm';
import ProductList from './components/ProductList';
import './index.css';

/**
 * Root application component.
 * Handles authentication state and renders login or product management UI.
 */
export default function App() {
  const [authenticated, setAuthenticated] = useState(isAuthenticated());
  const [apiHealthy, setApiHealthy] = useState(null);

  // Check API health on mount
  useEffect(() => {
    checkHealth()
      .then((data) => setApiHealthy(data?.data?.status === 'Healthy'))
      .catch(() => setApiHealthy(false));
  }, []);

  const handleLogin = () => {
    setAuthenticated(true);
  };

  const handleLogout = () => {
    logout();
    setAuthenticated(false);
  };

  return (
    <div className="app">
      <header className="app-header">
        <div className="header-content">
          <div className="header-brand">
            <div className="header-logo">P</div>
            <div>
              <div className="header-title">Products API</div>
              <div className="header-subtitle">Clean Architecture • .NET 8 + React</div>
            </div>
          </div>

          <div className="header-actions">
            {apiHealthy !== null && (
              <div
                className={`auth-status ${apiHealthy ? 'authenticated' : 'unauthenticated'}`}
                title={apiHealthy ? 'API is healthy' : 'API is unreachable'}
              >
                <span className="auth-status-dot"></span>
                <span>{apiHealthy ? 'API Online' : 'API Offline'}</span>
              </div>
            )}

            {authenticated && (
              <>
                <div className="auth-status authenticated">
                  <span className="auth-status-dot"></span>
                  <span>Authenticated</span>
                </div>
                <button className="btn btn-secondary btn-sm" onClick={handleLogout}>
                  Sign Out
                </button>
              </>
            )}
          </div>
        </div>
      </header>

      <main className="app-main">
        {!apiHealthy && apiHealthy !== null && (
          <div className="alert alert-warning">
            <span>⚡</span>
            API is not reachable. Make sure the backend is running on{' '}
            <strong>http://localhost:5279</strong>
          </div>
        )}

        {authenticated ? (
          <ProductList />
        ) : (
          <LoginForm onLogin={handleLogin} />
        )}
      </main>
    </div>
  );
}
