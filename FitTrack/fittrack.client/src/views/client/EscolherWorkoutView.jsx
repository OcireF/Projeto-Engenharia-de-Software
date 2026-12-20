import { useEffect, useState } from 'react';
import { apiRequest } from '../../api.js';
import { Alert, EmptyState, Loading, PageHeading } from '../../components/Ui.jsx';

function WorkoutCard({ workout, onComplete, completing }) {
  return (
    <article className="workout-card">
      <div className="workout-card-top"><span className="category-pill">{workout.categoria || 'Workout'}</span><span className={workout.publico ? 'visibility-pill public' : 'visibility-pill'}>{workout.publico ? 'Público' : 'Do teu PT'}</span></div>
      <h3>{workout.nome}</h3>
      <p className="muted workout-description">{workout.descricao || 'Sem descrição.'}</p>
      <div className="exercise-list">
        {(workout.exercicios || []).map((exercise) => (
          <div className="exercise-line" key={`${workout.id}-${exercise.ordem}-${exercise.exercicioId}`}>
            <span className="exercise-order">{String(exercise.ordem).padStart(2, '0')}</span>
            <span className="exercise-line-name">{exercise.nomeExercicio || exercise.exercicio?.nome || 'Exercício'}</span>
            <span className="muted">{exercise.series} séries{exercise.repeticoes ? ` · ${exercise.repeticoes} rep.` : ''}{exercise.duracaoSegundos ? ` · ${exercise.duracaoSegundos}s` : ''}</span>
          </div>
        ))}
        {(workout.exercicios || []).length === 0 && <p className="muted small">Este Workout ainda não tem exercícios.</p>}
      </div>
      <button className="button button-primary button-wide" type="button" onClick={() => onComplete(workout)} disabled={completing}>
        {completing ? 'A guardar...' : 'Marcar como concluído'} <span aria-hidden="true">✓</span>
      </button>
    </article>
  );
}

export default function EscolherWorkoutView({ token, onNotify }) {
  const [workouts, setWorkouts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [ptError, setPtError] = useState('');
  const [completing, setCompleting] = useState(null);

  useEffect(() => {
    let active = true;
    Promise.allSettled([
      apiRequest('/cliente/workouts/publicos', { token }),
      apiRequest('/cliente/workouts/pt', { token }),
    ]).then(([publicResult, ptResult]) => {
      if (!active) return;
      if (publicResult.status === 'fulfilled') {
        const publicWorkouts = publicResult.value || [];
        const personalWorkouts = ptResult.status === 'fulfilled' ? ptResult.value || [] : [];
        const byId = new Map([...publicWorkouts, ...personalWorkouts].map((workout) => [workout.id, workout]));
        setWorkouts([...byId.values()]);
      } else {
        setError(publicResult.reason.message);
      }
      setPtError(ptResult.status === 'rejected' ? ptResult.reason.message : '');
      setLoading(false);
    });
    return () => { active = false; };
  }, [token]);

  async function getRandomWorkout() {
    setError('');
    try {
      const workout = await apiRequest('/cliente/workouts/random', { token });
      setWorkouts((current) => current.some((item) => item.id === workout.id) ? current : [workout, ...current]);
      onNotify(`Sugestão de Workout: ${workout.nome}`);
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function completeWorkout(workout) {
    setCompleting(workout.id);
    setError('');
    try {
      await apiRequest(`/cliente/historico/${workout.id}`, { method: 'POST', token });
      onNotify(`Workout "${workout.nome}" registado no histórico.`);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setCompleting(null);
    }
  }

  return (
    <section>
      <PageHeading eyebrow="O teu plano" title="Escolher Workout" description="Encontra o próximo Workout e regista a tua evolução." action={<button className="button button-dark" type="button" onClick={getRandomWorkout}>Surpreende-me <span aria-hidden="true">✦</span></button>} />
      <Alert>{error}</Alert>
      {ptError && <Alert tone="info">Workouts do Personal Trainer indisponíveis: {ptError}</Alert>}
      {loading ? <Loading label="A carregar Workouts..." /> : workouts.length === 0 ? <EmptyState title="Ainda não há Workouts disponíveis">Quando o teu Personal Trainer publicar um Workout, ou houver Workouts públicos, vão aparecer aqui.</EmptyState> : (
        <div className="workout-grid">{workouts.map((workout) => <WorkoutCard key={workout.id} workout={workout} onComplete={completeWorkout} completing={completing === workout.id} />)}</div>
      )}
    </section>
  );
}
