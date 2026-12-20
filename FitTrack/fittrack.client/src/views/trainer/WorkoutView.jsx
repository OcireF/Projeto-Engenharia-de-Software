import { useCallback, useEffect, useState } from 'react';
import { apiRequest } from '../../api.js';
import { Alert, EmptyState, Loading, PageHeading } from '../../components/Ui.jsx';

const CATEGORIES = ['Forca', 'Cardio', 'Mobilidade', 'CorpoInteiro'];
const CATEGORY_LABELS = ['Força', 'Cardio', 'Mobilidade', 'Corpo inteiro'];
const emptyExercise = () => ({ exercicioId: '', series: 3, tipo: 'repeticoes', repeticoes: 10, duracaoSegundos: 30 });

function categoryName(value) {
  return typeof value === 'number' ? CATEGORY_LABELS[value] || 'Workout' : value;
}

export default function WorkoutView({ token, onNotify }) {
  const [workouts, setWorkouts] = useState([]);
  const [exercises, setExercises] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [form, setForm] = useState({ nome: '', descricao: '', categoria: 'Forca', publico: false, exercicios: [emptyExercise()] });

  const loadData = useCallback(async () => {
    setLoading(true);
    setError('');
    const [workoutResult, exerciseResult] = await Promise.allSettled([
      apiRequest('/personalTrainer/CatalogoWorkouts', { token }),
      apiRequest('/personalTrainer/CatalogoExercicios', { token }),
    ]);
    setError('');
    if (workoutResult.status === 'fulfilled') setWorkouts(workoutResult.value || []);
    else setError(workoutResult.reason.message);
    if (exerciseResult.status === 'fulfilled') setExercises(exerciseResult.value || []);
    else setError((current) => current ? `${current} · ${exerciseResult.reason.message}` : exerciseResult.reason.message);
    setLoading(false);
  }, [token]);

  useEffect(() => {
    let active = true;
    Promise.allSettled([
      apiRequest('/personalTrainer/CatalogoWorkouts', { token }),
      apiRequest('/personalTrainer/CatalogoExercicios', { token }),
    ]).then(([workoutResult, exerciseResult]) => {
      if (!active) return;
      if (workoutResult.status === 'fulfilled') setWorkouts(workoutResult.value || []);
      else setError(workoutResult.reason.message);
      if (exerciseResult.status === 'fulfilled') setExercises(exerciseResult.value || []);
      else setError((current) => current ? `${current} · ${exerciseResult.reason.message}` : exerciseResult.reason.message);
      setLoading(false);
    });
    return () => { active = false; };
  }, [token]);

  function updateExercise(index, field, value) {
    setForm((current) => ({ ...current, exercicios: current.exercicios.map((item, currentIndex) => currentIndex === index ? { ...item, [field]: value } : item) }));
  }

  function addExerciseRow() {
    if (form.exercicios.length < 20) setForm((current) => ({ ...current, exercicios: [...current.exercicios, emptyExercise()] }));
  }

  function removeExerciseRow(index) {
    setForm((current) => ({ ...current, exercicios: current.exercicios.filter((_, currentIndex) => currentIndex !== index) }));
  }

  async function createWorkout(event) {
    event.preventDefault();
    setError('');
    if (form.exercicios.length === 0 || form.exercicios.some((item) => !item.exercicioId)) {
      setError('Seleciona pelo menos um exercício para cada linha do Workout.');
      return;
    }
    setSaving(true);
    const body = {
      nome: form.nome.trim(),
      descricao: form.descricao.trim(),
      categoria: form.categoria,
      publico: form.publico,
      exercicios: form.exercicios.map((item, index) => ({
        exercicioId: Number(item.exercicioId),
        ordem: index + 1,
        series: Number(item.series),
        repeticoes: item.tipo === 'repeticoes' ? Number(item.repeticoes) : null,
        duracaoSegundos: item.tipo === 'duracao' ? Number(item.duracaoSegundos) : null,
      })),
    };
    try {
      await apiRequest('/personalTrainer/workout', { method: 'POST', token, body });
      setForm({ nome: '', descricao: '', categoria: 'Forca', publico: false, exercicios: [emptyExercise()] });
      onNotify('Workout criado com sucesso.');
      await loadData();
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  async function deleteWorkout(workout) {
    if (!window.confirm(`Remover o Workout "${workout.nome}"?`)) return;
    setError('');
    try {
      await apiRequest(`/personalTrainer/workout/${workout.id}`, { method: 'DELETE', token });
      setWorkouts((current) => current.filter((item) => item.id !== workout.id));
      onNotify('Workout removido.');
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  return (
    <section>
      <PageHeading eyebrow="Planeia a evolução" title="Workouts" description="Cria sessões com os exercícios do teu catálogo e partilha-as com os teus clientes." action={<span className="count-badge">{workouts.length} Workouts</span>} />
      <Alert>{error}</Alert>
      <div className="trainer-content-grid workout-editor-layout">
        <form className="panel form-stack create-form workout-form" onSubmit={createWorkout}>
          <div><p className="eyebrow">Novo plano</p><h2>Criar Workout</h2></div>
          <label className="field-label" htmlFor="workout-name">Nome do Workout</label><input id="workout-name" className="text-input" value={form.nome} onChange={(event) => setForm({ ...form, nome: event.target.value })} minLength="3" maxLength="50" required placeholder="Ex.: Força — membros inferiores" />
          <label className="field-label" htmlFor="workout-description">Descrição</label><textarea id="workout-description" className="text-input textarea" value={form.descricao} onChange={(event) => setForm({ ...form, descricao: event.target.value })} maxLength="250" placeholder="Objetivo e recomendações para este Workout" />
          <div className="form-two-columns"><div className="form-stack compact-stack"><label className="field-label" htmlFor="workout-category">Categoria</label><select id="workout-category" className="text-input" value={form.categoria} onChange={(event) => setForm({ ...form, categoria: event.target.value })}>{CATEGORIES.map((category, index) => <option key={category} value={category}>{CATEGORY_LABELS[index]}</option>)}</select></div><label className="switch-field"><input type="checkbox" checked={form.publico} onChange={(event) => setForm({ ...form, publico: event.target.checked })} /><span className="switch-ui" /><span>Workout público</span></label></div>
          <div className="section-title-row form-section-heading"><div><label className="field-label">Exercícios <span className="muted">(1–20)</span></label></div><button className="text-button" type="button" onClick={addExerciseRow} disabled={form.exercicios.length >= 20}>+ Adicionar</button></div>
          {form.exercicios.map((item, index) => <div className="workout-exercise-editor" key={`exercise-row-${index}`}><div className="editor-row-top"><span className="exercise-order">{String(index + 1).padStart(2, '0')}</span><select className="text-input" aria-label={`Exercício ${index + 1}`} value={item.exercicioId} onChange={(event) => updateExercise(index, 'exercicioId', event.target.value)} required><option value="">Seleciona exercício</option>{exercises.map((exercise) => <option key={exercise.id} value={exercise.id}>{exercise.nome}</option>)}</select>{form.exercicios.length > 1 && <button className="icon-button danger-text" type="button" onClick={() => removeExerciseRow(index)} aria-label={`Remover exercício ${index + 1}`}>×</button>}</div><div className="exercise-input-grid"><label className="form-stack compact-stack"><span className="field-label">Séries</span><input className="text-input" type="number" min="1" max="10" value={item.series} onChange={(event) => updateExercise(index, 'series', event.target.value)} required /></label><label className="form-stack compact-stack"><span className="field-label">Tipo</span><select className="text-input" value={item.tipo} onChange={(event) => updateExercise(index, 'tipo', event.target.value)}><option value="repeticoes">Repetições</option><option value="duracao">Duração (seg.)</option></select></label><label className="form-stack compact-stack"><span className="field-label">{item.tipo === 'repeticoes' ? 'Repetições' : 'Duração (seg.)'}</span><input className="text-input" type="number" min="1" max={item.tipo === 'repeticoes' ? 100 : 7200} value={item.tipo === 'repeticoes' ? item.repeticoes : item.duracaoSegundos} onChange={(event) => updateExercise(index, item.tipo === 'repeticoes' ? 'repeticoes' : 'duracaoSegundos', event.target.value)} required /></label></div></div>)}
          {exercises.length === 0 && <p className="form-hint">Cria primeiro pelo menos um exercício no teu catálogo.</p>}
          <button className="button button-primary button-wide" type="submit" disabled={saving || exercises.length === 0}>{saving ? 'A guardar...' : 'Criar Workout'} <span aria-hidden="true">+</span></button>
        </form>
        <div className="workout-catalog"><div className="section-title-row"><div><p className="eyebrow">Planos criados</p><h2>Os teus Workouts</h2></div><button className="icon-button" type="button" onClick={loadData} aria-label="Atualizar Workouts">↻</button></div>
          {loading ? <Loading label="A carregar Workouts..." /> : workouts.length === 0 ? <EmptyState title="Ainda não criaste Workouts">Os planos que criares vão aparecer aqui.</EmptyState> : <div className="trainer-workout-list">{workouts.map((workout) => <article className="panel trainer-workout-card" key={workout.id}><div className="trainer-workout-card-header"><span className="category-pill">{categoryName(workout.categoria)}</span><button className="icon-button danger-text" type="button" onClick={() => deleteWorkout(workout)} aria-label={`Remover Workout ${workout.nome}`}>×</button></div><h3>{workout.nome}</h3><p className="muted small">{workout.descricao || 'Sem descrição.'}</p><div className="trainer-workout-meta"><span>{(workout.exercicios || []).length} exercícios</span><span>{workout.publico ? 'Público' : 'Privado'}</span></div><div className="exercise-list">{(workout.exercicios || []).slice(0, 4).map((exercise) => <div className="exercise-line" key={`${workout.id}-${exercise.id || exercise.ordem}`}><span className="exercise-order">{String(exercise.ordem).padStart(2, '0')}</span><span className="exercise-line-name">{exercise.exercicio?.nome || exercise.nomeExercicio || 'Exercício'}</span><span className="muted">{exercise.series} séries{exercise.repeticoes ? ` · ${exercise.repeticoes} rep.` : ''}</span></div>)}</div></article>)}</div>}
        </div>
      </div>
    </section>
  );
}
