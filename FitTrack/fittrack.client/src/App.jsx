import { useEffect, useState } from 'react';
import { apiRequest } from './api.js';
import { Alert } from './components/Ui.jsx';
import LoginView from './views/LoginView.jsx';
import SignIn from './views/SignIn.jsx';
import EscolherWorkoutView from './views/client/EscolherWorkoutView.jsx';
import HistoricoView from './views/client/HistoricoView.jsx';
import ObjetivosView from './views/client/ObjetivosView.jsx';
import InscreverPTView from './views/client/InscreverPTView.jsx';
import ExerciciosView from './views/trainer/ExerciciosView.jsx';
import WorkoutView from './views/trainer/WorkoutView.jsx';
import ClientesDataView from './views/trainer/ClientesDataView.jsx';
import './App.css';

const SESSION_KEY = 'fittrack:session';

const navigation = {
  Cliente: [
    { id: 'workouts', label: 'Escolher Workouts', icon: '⌁', component: EscolherWorkoutView },
    { id: 'history', label: 'Histórico', icon: '◷', component: HistoricoView },
    { id: 'goals', label: 'Objetivos', icon: '◎', component: ObjetivosView },
    { id: 'trainer', label: 'Personal Trainer', icon: '↗', component: InscreverPTView },
  ],
  PersonalTrainer: [
    { id: 'exercises', label: 'Exercícios', icon: '▦', component: ExerciciosView },
    { id: 'workouts', label: 'Workouts', icon: '⌁', component: WorkoutView },
    { id: 'clients', label: 'Clientes', icon: '♧', component: ClientesDataView },
  ],
};

function App() {
  const [session, setSession] = useState(() => {
    try { return JSON.parse(localStorage.getItem(SESSION_KEY) || 'null'); } catch { return null; }
  });
  const [authPage, setAuthPage] = useState('login');
  const [activePage, setActivePage] = useState('workouts');
  const [notice, setNotice] = useState('');

  useEffect(() => {
    if (!notice) return undefined;
    const timeout = window.setTimeout(() => setNotice(''), 4200);
    return () => window.clearTimeout(timeout);
  }, [notice]);

  async function login({ email, password, role }) {
    const result = await apiRequest('/auth/login?useCookies=false', {
      method: 'POST',
      body: { email, password },
    });
    if (!result?.accessToken) {
      throw new Error('A API não devolveu um token de acesso. Verifica a configuração de autenticação.');
    }
    const nextSession = { token: result.accessToken, email, role };
    localStorage.setItem(SESSION_KEY, JSON.stringify(nextSession));
    setSession(nextSession);
    setActivePage(role === 'Cliente' ? 'workouts' : 'exercises');
  }

  function logout() {
    localStorage.removeItem(SESSION_KEY);
    setSession(null);
    setAuthPage('login');
    setNotice('');
  }

  if (!session) {
    return authPage === 'signup'
      ? <SignIn onBack={() => setAuthPage('login')} />
      : <LoginView onLogin={login} onSignUp={() => setAuthPage('signup')} />;
  }

  const items = navigation[session.role];
  if (!items) {
    localStorage.removeItem(SESSION_KEY);
    return <LoginView onLogin={login} onSignUp={() => setAuthPage('signup')} />;
  }
  const activeItem = items.find((item) => item.id === activePage) || items[0];
  const Page = activeItem.component;

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <a className="brand sidebar-brand" href="#inicio" onClick={(event) => { event.preventDefault(); setActivePage(items[0].id); }}>
          <span className="brand-mark">F</span><span>fittrack<span className="brand-dot">.</span></span>
        </a>
        <div className="sidebar-label">MENU PRINCIPAL</div>
        <nav className="main-nav" aria-label="Navegação principal">
          {items.map((item) => <button className={`nav-item ${activeItem.id === item.id ? 'nav-item-active' : ''}`} key={item.id} type="button" onClick={() => setActivePage(item.id)} aria-current={activeItem.id === item.id ? 'page' : undefined}><span className="nav-icon" aria-hidden="true">{item.icon}</span><span>{item.label}</span>{activeItem.id === item.id && <span className="nav-active-indicator" />}</button>)}
        </nav>
        <div className="sidebar-bottom">
          <div className="sidebar-tip"><span className="tip-spark">✦</span><strong>Um passo de cada vez</strong><p>A consistência transforma esforço em progresso.</p></div>
          <button className="profile-button" type="button" onClick={logout} title="Terminar sessão"><span className="profile-avatar">{session.email.slice(0, 1).toUpperCase()}</span><span className="profile-copy"><strong>{session.email}</strong><span>{session.role === 'Cliente' ? 'Cliente' : 'Personal trainer'}</span></span><span className="logout-icon" aria-hidden="true">↗</span></button>
        </div>
      </aside>

      <main className="main-area">
        <header className="topbar"><div className="breadcrumb"><span>FitTrack</span><span aria-hidden="true">/</span><strong>{activeItem.label}</strong></div><div className="topbar-actions"><span className="online-dot" /> Plataforma de Workouts <span className="topbar-divider" /> <span className="today-date">{new Date().toLocaleDateString('pt-PT', { weekday: 'short', day: 'numeric', month: 'short' })}</span></div></header>
        <div className="page-content">
          {notice && <Alert tone="success" onDismiss={() => setNotice('')}>{notice}</Alert>}
          <Page token={session.token} email={session.email} onNotify={setNotice} />
          <footer className="page-footer"><span>FitTrack <span className="brand-dot">.</span></span><span>Workouts para evoluir, todos os dias.</span></footer>
        </div>
      </main>
    </div>
  );
}

export default App;
