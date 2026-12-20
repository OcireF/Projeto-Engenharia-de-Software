import { useCallback, useEffect, useState } from 'react';
import { apiRequest } from '../../api.js';
import { Alert, Loading, PageHeading } from '../../components/Ui.jsx';

export default function InscreverPTView({ token, onNotify }) {
  const [subscription, setSubscription] = useState(null);
  const [trainers, setTrainers] = useState([]);
  const [trainerId, setTrainerId] = useState('');
  const [loading, setLoading] = useState(true);
  const [trainersLoading, setTrainersLoading] = useState(true);
  const [working, setWorking] = useState(false);
  const [error, setError] = useState('');
  const [trainerError, setTrainerError] = useState('');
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

  useEffect(() => {
    let active = true;
    apiRequest('/cliente/personaltrainers', { token }).then((availableTrainers) => {
      if (active) setTrainers(availableTrainers || []);
    }).catch((requestError) => {
      if (active) setTrainerError(requestError.message);
    }).finally(() => {
      if (active) setTrainersLoading(false);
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
      <Alert>{error || (noSubscription ? trainerError : '')}</Alert>
      <Alert tone="success">{message}</Alert>
      {loading ? <Loading label="A verificar inscrição..." /> : subscription ? (
        <div className="panel subscription-card"><div className="subscription-icon">{subscription.estado === 'Ativa' ? '✓' : '…'}</div><div className="subscription-content"><span className={subscription.estado === 'Ativa' ? 'status-pill status-active' : 'status-pill status-pending'}>{stateLabel}</span><h2>Personal Trainer #{subscription.personalTrainerId}</h2><p className="muted">Pedido submetido em {new Date(subscription.dataPedido).toLocaleDateString('pt-PT')}.</p>{subscription.estado === 'Pendente' && <p className="muted small">O pedido aguarda uma resposta. Os pedidos podem expirar após 24 horas.</p>}</div><button className="button button-secondary danger-button" type="button" onClick={cancelSubscription} disabled={working}>Cancelar inscrição</button></div>
      ) : (
        <div className="subscription-layout"><div className="subscription-intro"><span className="large-icon">↗</span><h2>Encontra o teu próximo parceiro para os Workouts.</h2><p className="muted">Envia um pedido de inscrição para aceder aos Workouts do teu Personal Trainer. O pedido fica pendente até ser aceite.</p><div className="feature-line"><span>01</span><span>Recebe Workouts personalizados</span></div><div className="feature-line"><span>02</span><span>Acompanha a tua evolução com orientação</span></div></div><form className="panel trainer-request form-stack" onSubmit={requestSubscription}><p className="eyebrow">Novo pedido</p><h2>Inscrever-me</h2><label className="field-label" htmlFor="trainer-id">Personal Trainer</label><select className="text-input" id="trainer-id" value={trainerId} onChange={(event) => setTrainerId(event.target.value)} required disabled={trainersLoading || trainers.length === 0}><option value="">{trainersLoading ? 'A carregar treinadores...' : trainers.length === 0 ? 'Sem treinadores disponíveis' : 'Seleciona um Personal Trainer'}</option>{trainers.map((trainer) => <option key={trainer.id} value={trainer.id}>{trainer.email}</option>)}</select><button className="button button-primary button-wide" type="submit" disabled={working || !noSubscription || trainersLoading || trainers.length === 0 || !trainerId}>{working ? 'A enviar...' : 'Enviar pedido'} <span aria-hidden="true">→</span></button></form></div>

      )}
    </section>
  );
}
