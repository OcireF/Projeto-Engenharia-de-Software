import { useCallback, useEffect, useState } from 'react';
import { apiRequest } from '../../api.js';
import { Alert, EmptyState, Loading, PageHeading } from '../../components/Ui.jsx';

export default function ClientesDataView({ token, onNotify }) {
  const [pending, setPending] = useState([]);
  const [clients, setClients] = useState([]);
  const [selectedClient, setSelectedClient] = useState(null);
  const [history, setHistory] = useState([]);
  const [loading, setLoading] = useState(true);
  const [historyLoading, setHistoryLoading] = useState(false);
  const [error, setError] = useState('');

  const loadClients = useCallback(async () => {
    setLoading(true);
    setError('');
    const [pendingResult, activeResult] = await Promise.allSettled([
      apiRequest('/personalTrainer/inscricoesPendentes', { token }),
      apiRequest('/personalTrainer/inscricoesAtivas', { token }),
    ]);
    setError('');
    if (pendingResult.status === 'fulfilled') setPending(pendingResult.value || []);
    else setError(pendingResult.reason.message);
    if (activeResult.status === 'fulfilled') setClients(activeResult.value || []);
    else setError((current) => current ? `${current} · ${activeResult.reason.message}` : activeResult.reason.message);
    setLoading(false);
  }, [token]);

  useEffect(() => {
    let active = true;
    Promise.allSettled([
      apiRequest('/personalTrainer/inscricoesPendentes', { token }),
      apiRequest('/personalTrainer/inscricoesAtivas', { token }),
    ]).then(([pendingResult, activeResult]) => {
      if (!active) return;
      if (pendingResult.status === 'fulfilled') setPending(pendingResult.value || []);
      else setError(pendingResult.reason.message);
      if (activeResult.status === 'fulfilled') setClients(activeResult.value || []);
      else setError((current) => current ? `${current} · ${activeResult.reason.message}` : activeResult.reason.message);
      setLoading(false);
    });
    return () => { active = false; };
  }, [token]);

  async function decideRequest(request, accept) {
    setError('');
    try {
      await apiRequest(`/personalTrainer/${accept ? 'aceitarInscricao' : 'recusarInscricao'}/${request.id}`, { method: 'POST', token });
      onNotify(accept ? 'Inscrição aceite.' : 'Inscrição recusada.');
      await loadClients();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function showHistory(client) {
    setSelectedClient(client);
    setHistoryLoading(true);
    setError('');
    try {
      setHistory(await apiRequest(`/personalTrainer/clientes/${client.clienteId}/historico`, { token }) || []);
    } catch (requestError) {
      setError(requestError.message);
      setHistory([]);
    } finally {
      setHistoryLoading(false);
    }
  }

  return (
    <section>
      <PageHeading eyebrow="Acompanha quem treina contigo" title="Clientes" description="Gere pedidos de inscrição e consulta o histórico dos Workouts dos teus clientes." action={<button className="button button-secondary" type="button" onClick={loadClients}>Atualizar <span aria-hidden="true">↻</span></button>} />
      <Alert>{error}</Alert>
      {loading ? <Loading label="A carregar clientes..." /> : <div className="clients-layout"><div className="client-list-column"><div className="section-title-row"><div><p className="eyebrow">A aguardar resposta</p><h2>Pedidos pendentes</h2></div><span className="count-badge">{pending.length}</span></div>{pending.length === 0 ? <EmptyState title="Sem pedidos pendentes">Quando alguém pedir para treinar contigo, o pedido aparece aqui.</EmptyState> : <div className="client-request-list">{pending.map((request) => <article className="panel client-request-card" key={request.id}><div className="client-avatar">{String(request.clienteId).slice(-2)}</div><div className="client-request-info"><strong>Cliente #{request.clienteId}</strong><span className="muted small">Pedido em {new Date(request.dataPedido).toLocaleDateString('pt-PT')}</span></div><div className="request-actions"><button className="button button-primary button-small" type="button" onClick={() => decideRequest(request, true)}>Aceitar</button><button className="button button-quiet button-small" type="button" onClick={() => decideRequest(request, false)}>Recusar</button></div></article>)}</div>}
        <div className="section-title-row active-clients-heading"><div><p className="eyebrow">A treinar contigo</p><h2>Clientes ativos</h2></div><span className="count-badge">{clients.length}</span></div>{clients.length === 0 ? <EmptyState title="Ainda sem clientes ativos">Os pedidos aceites passam a aparecer nesta lista.</EmptyState> : <div className="client-active-list">{clients.map((client) => <button className={`panel active-client-row ${selectedClient?.clienteId === client.clienteId ? 'is-selected' : ''}`} key={client.id} type="button" onClick={() => showHistory(client)}><span className="client-avatar">{String(client.clienteId).slice(-2)}</span><span className="active-client-name"><strong>Cliente #{client.clienteId}</strong><span className="muted small">Inscrição ativa</span></span><span className="client-row-action">Ver histórico →</span></button>)}</div>}</div>
        <aside className="panel client-history-panel"><div><p className="eyebrow">Atividade</p><h2>{selectedClient ? `Cliente #${selectedClient.clienteId}` : 'Histórico de Workouts'}</h2></div>{!selectedClient ? <EmptyState title="Seleciona um cliente">O histórico de Workouts será apresentado aqui.</EmptyState> : historyLoading ? <Loading label="A carregar histórico..." /> : history.length === 0 ? <EmptyState title="Sem Workouts registados">Este cliente ainda não concluiu Workouts.</EmptyState> : <div className="client-history-list">{history.map((item) => <div className="client-history-item" key={item.id}><span className="history-icon">✓</span><div><strong>{item.nomeWorkout}</strong><span className="muted small">{new Date(`${item.dataRealizado}T00:00:00`).toLocaleDateString('pt-PT')}</span></div></div>)}</div>}</aside>
      </div>}
    </section>
  );
}
