import { useEffect, useState } from 'react';
import { apiRequest } from '../../api.js';
import { Alert, EmptyState, Loading, PageHeading } from '../../components/Ui.jsx';

const PRAZOS = { Diario: 'Diário', Semanal: 'Semanal', Mensal: 'Mensal' };

export default function ObjetivosView({ token, email }) {
  const storageKey = `fittrack:objetivos:${email}`;
  const [goals, setGoals] = useState(() => {
    try { return JSON.parse(localStorage.getItem(storageKey) || '[]'); } catch { return []; }
  });
  const [history, setHistory] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [name, setName] = useState('');
  const [target, setTarget] = useState(3);
  const [period, setPeriod] = useState('Semanal');

  useEffect(() => {
    let active = true;

    async function loadHistory() {
      try {
        const entries = await apiRequest('/cliente/historico', { token });
        if (!active) return;
        setHistory(entries || []);
      } catch (requestError) {
        if (!active) return;
        setError(requestError.message);
      } finally {
        if (active) setLoading(false);
      }
    }

    loadHistory();
    return () => { active = false; };
  }, [token]);
  useEffect(() => { localStorage.setItem(storageKey, JSON.stringify(goals)); }, [goals, storageKey]);

  function addGoal(event) {
    event.preventDefault();
    const cleanName = name.trim();
    if (!cleanName) return;
    setGoals((current) => [{ id: `${Date.now()}`, nome: cleanName, meta: Number(target), prazo: period, criadoEm: new Date().toISOString().slice(0, 10) }, ...current]);
    setName('');
  }

  function progressFor(goal) {
    const completed = history.filter((item) => item.dataRealizado >= goal.criadoEm).length;
    return Math.min(completed, goal.meta);
  }

  return (
    <section>
      <PageHeading eyebrow="Pequenas metas, grandes mudanças" title="Os meus objetivos" description="Define uma meta de Workouts e acompanha o teu progresso." />
      <Alert>{error}</Alert>
      <Alert tone="info">Os objetivos são guardados apenas neste navegador. A API atual ainda não disponibiliza operações de objetivos.</Alert>
      <div className="goals-layout">
        <form className="panel goal-form form-stack" onSubmit={addGoal}>
          <div><p className="eyebrow">Nova meta</p><h2>O próximo passo</h2></div>
          <label className="field-label" htmlFor="goal-name">Nome do objetivo</label>
          <input id="goal-name" className="text-input" value={name} onChange={(event) => setName(event.target.value)} placeholder="Ex.: Manter a rotina" minLength="5" maxLength="50" required />
          <div className="form-two-columns">
            <div className="form-stack compact-stack"><label className="field-label" htmlFor="goal-target">Workouts</label><input id="goal-target" className="text-input" type="number" min="1" max="100" value={target} onChange={(event) => setTarget(event.target.value)} required /></div>
            <div className="form-stack compact-stack"><label className="field-label" htmlFor="goal-period">Período</label><select id="goal-period" className="text-input" value={period} onChange={(event) => setPeriod(event.target.value)}>{Object.entries(PRAZOS).map(([value, label]) => <option key={value} value={value}>{label}</option>)}</select></div>
          </div>
          <button className="button button-primary button-wide" type="submit">Criar objetivo <span aria-hidden="true">+</span></button>
        </form>
        <div className="goal-list-wrap">
          <div className="section-title-row"><div><p className="eyebrow">A tua jornada</p><h2>Objetivos ativos</h2></div><span className="count-badge">{goals.length}</span></div>
          {loading ? <Loading label="A calcular progresso..." /> : goals.length === 0 ? <EmptyState title="Ainda sem objetivos">Cria uma meta para começares a acompanhar o teu ritmo.</EmptyState> : <div className="goal-list">{goals.map((goal) => {
            const progress = progressFor(goal);
            const percentage = Math.round(progress / goal.meta * 100);
            return <article className="panel goal-card" key={goal.id}><div className="goal-card-top"><span className="category-pill">{PRAZOS[goal.prazo] || goal.prazo}</span><button className="icon-button danger-text" type="button" onClick={() => setGoals((current) => current.filter((item) => item.id !== goal.id))} aria-label={`Remover objetivo ${goal.nome}`}>×</button></div><h3>{goal.nome}</h3><div className="goal-progress-label"><span>{progress} de {goal.meta} Workouts</span><strong>{percentage}%</strong></div><div className="progress-track"><span style={{ width: `${percentage}%` }} /></div><p className="muted small">Progresso baseado nos Workouts concluídos desde {new Date(`${goal.criadoEm}T00:00:00`).toLocaleDateString('pt-PT')}.</p></article>;
          })}</div>}
        </div>
      </div>
    </section>
  );
}
