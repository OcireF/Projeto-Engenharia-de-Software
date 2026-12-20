import { useEffect, useState } from 'react';
import { apiRequest } from '../../api.js';
import { Alert, EmptyState, Loading, PageHeading } from '../../components/Ui.jsx';

export default function HistoricoView({ token }) {
  const [history, setHistory] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let active = true;
    apiRequest('/cliente/historico', { token }).then((entries) => {
      if (!active) return;
      setHistory(entries || []);
      setLoading(false);
    }).catch((requestError) => {
      if (!active) return;
      setError(requestError.message);
      setLoading(false);
    });
    return () => { active = false; };
  }, [token]);

  return (
    <section>
      <PageHeading eyebrow="Consistência é progresso" title="Histórico" description="Os Workouts que concluíste ficam guardados aqui." action={<span className="count-badge">{history.length} {history.length === 1 ? 'Workout' : 'Workouts'}</span>} />
      <Alert>{error}</Alert>
      {loading ? <Loading label="A carregar histórico..." /> : history.length === 0 ? <EmptyState title="O teu primeiro Workout começa aqui">Quando marcares um Workout como concluído, vais encontrá-lo nesta lista.</EmptyState> : (
        <div className="panel history-panel">
          <div className="history-table-head"><span>Workout</span><span>Data de conclusão</span></div>
          {history.map((item) => (
            <div className="history-row" key={item.id}>
              <div className="history-workout"><span className="history-icon">✓</span><div><strong>{item.nomeWorkout}</strong><span className="muted">Workout concluído</span></div></div>
              <time dateTime={item.dataRealizado}>{new Date(`${item.dataRealizado}T00:00:00`).toLocaleDateString('pt-PT', { day: '2-digit', month: 'long', year: 'numeric' })}</time>
            </div>
          ))}
        </div>
      )}
    </section>
  );
}
