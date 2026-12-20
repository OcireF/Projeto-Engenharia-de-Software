import { useCallback, useEffect, useState } from 'react';
import { apiRequest } from '../../api.js';
import { Alert, EmptyState, Loading, PageHeading } from '../../components/Ui.jsx';

const GROUPS = ['Peito', 'Costas', 'Ombros', 'Bicipites', 'Tricipites', 'Pernas', 'Gluteos', 'Abdominais'];

export default function ExerciciosView({ token, onNotify }) {
  const [exercises, setExercises] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [form, setForm] = useState({ nome: '', descricao: '', grupoMuscular: 0, instrucoes: '' });

  const loadExercises = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const catalog = await apiRequest('/personalTrainer/CatalogoExercicios', { token });
      setError('');
      setExercises(catalog || []);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }, [token]);

  useEffect(() => {
    let active = true;
    apiRequest('/personalTrainer/CatalogoExercicios', { token }).then((catalog) => {
      if (!active) return;
      setExercises(catalog || []);
      setLoading(false);
    }).catch((requestError) => {
      if (!active) return;
      setError(requestError.message);
      setLoading(false);
    });
    return () => { active = false; };
  }, [token]);

  async function createExercise(event) {
    event.preventDefault();
    setSaving(true);
    setError('');
    try {
      await apiRequest('/personalTrainer/exercicio', { method: 'POST', token, body: { ...form, grupoMuscular: Number(form.grupoMuscular), imagemPath: null } });
      setForm({ nome: '', descricao: '', grupoMuscular: 0, instrucoes: '' });
      onNotify('Exercício adicionado ao catálogo.');
      await loadExercises();
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  async function deleteExercise(exercise) {
    if (!window.confirm(`Remover o exercício "${exercise.nome}"?`)) return;
    setError('');
    try {
      await apiRequest(`/personalTrainer/exercicio/${exercise.id}`, { method: 'DELETE', token });
      setExercises((current) => current.filter((item) => item.id !== exercise.id));
      onNotify('Exercício removido.');
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  return (
    <section>
      <PageHeading eyebrow="O teu catálogo" title="Exercícios" description="Cria e organiza os exercícios que vais usar nos teus planos." action={<span className="count-badge">{exercises.length} exercícios</span>} />
      <Alert>{error}</Alert>
      <div className="trainer-content-grid">
        <form className="panel form-stack create-form" onSubmit={createExercise}>
          <div><p className="eyebrow">Novo exercício</p><h2>Adicionar ao catálogo</h2></div>
          <label className="field-label" htmlFor="exercise-name">Nome</label><input id="exercise-name" className="text-input" value={form.nome} onChange={(event) => setForm({ ...form, nome: event.target.value })} minLength="3" maxLength="25" required placeholder="Ex.: Agachamento" />
          <label className="field-label" htmlFor="exercise-group">Grupo muscular</label><select id="exercise-group" className="text-input" value={form.grupoMuscular} onChange={(event) => setForm({ ...form, grupoMuscular: event.target.value })}>{GROUPS.map((group, index) => <option key={group} value={index}>{group}</option>)}</select>
          <label className="field-label" htmlFor="exercise-description">Descrição <span className="muted">(opcional)</span></label><input id="exercise-description" className="text-input" value={form.descricao} onChange={(event) => setForm({ ...form, descricao: event.target.value })} maxLength="50" placeholder="Breve descrição" />
          <label className="field-label" htmlFor="exercise-instructions">Instruções</label><textarea id="exercise-instructions" className="text-input textarea" value={form.instrucoes} onChange={(event) => setForm({ ...form, instrucoes: event.target.value })} minLength="10" maxLength="100" required placeholder="Explica como executar o exercício" />
          <button className="button button-primary button-wide" type="submit" disabled={saving}>{saving ? 'A guardar...' : 'Criar exercício'} <span aria-hidden="true">+</span></button>
        </form>
        <div className="exercise-catalog"><div className="section-title-row"><div><p className="eyebrow">Biblioteca pessoal</p><h2>Os teus exercícios</h2></div><button className="icon-button" type="button" onClick={loadExercises} aria-label="Atualizar catálogo">↻</button></div>
          {loading ? <Loading label="A carregar catálogo..." /> : exercises.length === 0 ? <EmptyState title="O catálogo está vazio">Adiciona o primeiro exercício para começar a criar Workouts.</EmptyState> : <div className="exercise-card-list">{exercises.map((exercise) => <article className="panel exercise-card" key={exercise.id}><div className="exercise-avatar">{(exercise.nome || 'E').slice(0, 1).toUpperCase()}</div><div className="exercise-card-info"><div className="exercise-card-title"><h3>{exercise.nome}</h3><span className="category-pill">{typeof exercise.grupoMuscular === 'number' ? GROUPS[exercise.grupoMuscular] : exercise.grupoMuscular}</span></div><p className="muted small">{exercise.descricao || 'Sem descrição.'}</p><p className="muted exercise-instructions">{exercise.instrucoes}</p></div><button className="icon-button danger-text" type="button" onClick={() => deleteExercise(exercise)} aria-label={`Remover ${exercise.nome}`}>×</button></article>)}</div>}
        </div>
      </div>
    </section>
  );
}
