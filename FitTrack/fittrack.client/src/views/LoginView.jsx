import { useState } from 'react';
import { Alert } from '../components/Ui.jsx';

const demos = {
  Cliente: { email: 'cliente@fittrack.com', password: 'Cliente#123' },
  PersonalTrainer: { email: 'pt@fittrack.com', password: 'Trainer#123' },
};

export default function LoginView({ onLogin, onSignUp }) {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [role, setRole] = useState('Cliente');
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  async function submit(event) {
    event.preventDefault();
    setError('');
    setSubmitting(true);
    try {
      await onLogin({ email: email.trim(), password, role });
    } catch (loginError) {
      setError(loginError.message);
    } finally {
      setSubmitting(false);
    }
  }

  function fillDemo() {
    const demo = demos[role];
    setEmail(demo.email);
    setPassword(demo.password);
  }

  return (
    <main className="auth-page">
      <section className="auth-visual" aria-label="FitTrack">
        <a className="brand brand-light" href="#inicio" aria-label="FitTrack início">
          <span className="brand-mark">F</span><span>fittrack<span className="brand-dot">.</span></span>
        </a>
        <div className="auth-promo">
          <p className="eyebrow">O teu ritmo. A tua evolução.</p>
          <h1>Treina com intenção. Acompanha cada conquista.</h1>
          <p>Um espaço simples para aproximar atletas e personal trainers na criação de Workouts.</p>
        </div>
        <div className="auth-stat"><span className="stat-line" /><span>Mais consistência, um dia de cada vez.</span></div>
      </section>

      <section className="auth-panel">
        <div className="auth-card">
          <div className="mobile-brand brand"><span className="brand-mark">F</span><span>fittrack<span className="brand-dot">.</span></span></div>
          <p className="eyebrow">Bem-vindo de volta</p>
          <h2>Entra na tua conta</h2>
          <p className="auth-subtitle">Acede ao teu espaço FitTrack.</p>
          <Alert>{error}</Alert>
          <form className="form-stack" onSubmit={submit}>
            <fieldset className="role-picker">
              <legend>Vou entrar como</legend>
              <button type="button" className={role === 'Cliente' ? 'role-option selected' : 'role-option'} onClick={() => setRole('Cliente')}>Cliente</button>
              <button type="button" className={role === 'PersonalTrainer' ? 'role-option selected' : 'role-option'} onClick={() => setRole('PersonalTrainer')}>Personal trainer</button>
            </fieldset>
            <label className="field-label" htmlFor="login-email">Email</label>
            <input id="login-email" className="text-input" type="email" autoComplete="username" placeholder="nome@email.com" value={email} onChange={(event) => setEmail(event.target.value)} required />
            <label className="field-label" htmlFor="login-password">Palavra-passe</label>
            <input id="login-password" className="text-input" type="password" autoComplete="current-password" placeholder="A tua palavra-passe" value={password} onChange={(event) => setPassword(event.target.value)} required />
            <button className="button button-primary button-wide" type="submit" disabled={submitting}>{submitting ? 'A entrar...' : 'Entrar'} <span aria-hidden="true">→</span></button>
          </form>
          <button className="text-button demo-button" type="button" onClick={fillDemo}>Preencher conta de demonstração</button>
          <div className="auth-divider"><span>Primeira vez aqui?</span></div>
          <button className="button button-secondary button-wide" type="button" onClick={onSignUp}>Ver opções de acesso</button>
          <p className="auth-footnote">A autenticação é feita pela API FitTrack.</p>
        </div>
      </section>
    </main>
  );
}
