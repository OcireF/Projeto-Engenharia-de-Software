import { Alert } from '../components/Ui.jsx';

export default function SignIn({ onBack }) {
  return (
    <main className="auth-page auth-page-compact">
      <section className="auth-panel auth-panel-full">
        <div className="auth-card signup-card">
          <div className="mobile-brand brand"><span className="brand-mark">F</span><span>fittrack<span className="brand-dot">.</span></span></div>
          <p className="eyebrow">Acesso à plataforma</p>
          <h2>Como começar</h2>
          <p className="auth-subtitle">O registo de contas com perfil ainda não está disponível na API atual.</p>
          <Alert tone="info">Para proteger as áreas de Cliente e Personal Trainer, a API precisa atribuir uma função à conta. Usa uma conta de demonstração ou pede ao administrador do projeto que crie o teu acesso.</Alert>
          <div className="demo-accounts">
            <div className="demo-account"><span className="account-role">CLIENTE</span><strong>cliente@fittrack.com</strong><span>Palavra-passe: Cliente#123</span></div>
            <div className="demo-account"><span className="account-role">PERSONAL TRAINER</span><strong>pt@fittrack.com</strong><span>Palavra-passe: Trainer#123</span></div>
          </div>
          <button className="button button-primary button-wide" type="button" onClick={onBack}>Voltar ao início de sessão</button>
          <p className="auth-footnote">As contas de demonstração são criadas pelo seed de desenvolvimento.</p>
        </div>
      </section>
    </main>
  );
}
