import { useCallback, useEffect, useState } from 'react';
import { apiRequest } from '../../api.js';
import { Alert, Loading, PageHeading } from '../../components/Ui.jsx';

export default function InscreverPTView({ token, onNotify }) {
  const [subscription, setSubscription] = useState(null);
  const [trainerId, setTrainerId] = useState('');
  const [loading, setLoading] = useState(true);
  const [working, setWorking] = useState(false);
  const [error, setError] = useState('');
  const [message, setMessage] = useState('');
  const [noSubscription, setNoSubscription] = useState(false);

  const loadSubscription = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const current = await apiRequest('/cliente/inscricao', { token });
      setError('');
      setSubscription(current);
      setNoSubscription(false);
    } catch (requestError) {
      if (requestError.message.toLowerCase().includes('sem inscrição')) {
        setSubscription(null);
        setNoSubscription(true);
      } else {
        setError(requestError.message);
      }
    } finally {
      setLoading(false);
    }
  }, [token]);

  useEffect(() => {
    let active = true;
    apiRequest('/cliente/inscricao', { token }).then((current) => {
      if (!active) return;
      setSubscription(current);
      setNoSubscription(false);
    }).catch((requestError) => {
      if (!active) return;
      if (requestError.message.toLowerCase().includes('sem inscrição')) {
        setSubscription(null);
        setNoSubscription(true);
      } else {
        setError(requestError.message);
      }
    }).finally(() => {
      if (active) setLoading(false);
    });
    return () => { active = false; };
  }, [token]);

  async function requestSubscription(event) {
    event.preventDefault();
    setWorking(true);
    setError('');
    setMessage('');
    try {
      await apiRequest(`/cliente/inscricao?ptId=${encodeURIComponent(trainerId)}`, { method: 'POST', token });
      setMessage('Pedido de inscrição enviado. Aguarda a aprovação do Personal Trainer.');
      setTrainerId('');
      await loadSubscription();
      onNotify('Pedido de inscrição enviado.');
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setWorking(false);
    }
  }

  async function cancelSubscription() {
    setWorking(true);
    setError('');
    setMessage('');
    try {
      await apiRequest('/cliente/cancelarInscricao', { method: 'POST', token });
      setSubscription(null);
      setNoSubscription(true);
      setMessage('A inscrição foi cancelada.');
      onNotify('Inscrição cancelada.');
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setWorking(false);
    }
  }

  const stateLabel = subscription?.estado === 'Ativa' ? 'Inscrição ativa' : 'Pedido pendente';

  return (
    <section>
      <PageHeading eyebrow="Treina acompanhado" title="Personal Trainer" description="Pede acesso ao plano de um Personal Trainer e treina com orientação." />
      <Alert>{error}</Alert>
      <Alert tone="success">{message}</Alert>
      {loading ? <Loading label="A verificar inscrição..." /> : subscription ? (
        <div className="panel subscription-card"><div className="subscription-icon">{subscription.estado === 'Ativa' ? '✓' : '…'}</div><div className="subscription-content"><span className={subscription.estado === 'Ativa' ? 'status-pill status-active' : 'status-pill status-pending'}>{stateLabel}</span><h2>Personal Trainer #{subscription.personalTrainerId}</h2><p className="muted">Pedido submetido em {new Date(subscription.dataPedido).toLocaleDateString('pt-PT')}.</p>{subscription.estado === 'Pendente' && <p className="muted small">O pedido aguarda uma resposta. Os pedidos podem expirar após 24 horas.</p>}</div><button className="button button-secondary danger-button" type="button" onClick={cancelSubscription} disabled={working}>Cancelar inscrição</button></div>
      ) : (
        <div className="subscription-layout"><div className="subscription-intro"><span className="large-icon">↗</span><h2>Encontra o teu próximo parceiro de treino.</h2><p className="muted">Envia um pedido de inscrição para aceder aos treinos do teu Personal Trainer. O pedido fica pendente até ser aceite.</p><div className="feature-line"><span>01</span><span>Recebe planos de treino personalizados</span></div><div className="feature-line"><span>02</span><span>Acompanha a tua evolução com orientação</span></div></div><form className="panel trainer-request form-stack" onSubmit={requestSubscription}><p className="eyebrow">Novo pedido</p><h2>Inscrever-me</h2><p className="muted small">A API ainda não disponibiliza uma lista de Personal Trainers; pede o ID ao teu treinador.</p><label className="field-label" htmlFor="trainer-id">ID do Personal Trainer</label><input className="text-input" id="trainer-id" type="number" min="1" step="1" value={trainerId} onChange={(event) => setTrainerId(event.target.value)} placeholder="Ex.: 2" required /><button className="button button-primary button-wide" type="submit" disabled={working || !noSubscription}>{working ? 'A enviar...' : 'Enviar pedido'} <span aria-hidden="true">→</span></button></form></div>
      )}
    </section>
  );
}
