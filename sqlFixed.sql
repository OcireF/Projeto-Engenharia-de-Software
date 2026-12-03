-- =====================================================
-- FitTrack - esquema PostgreSQL
-- =====================================================

-- ========== UTILIZADORES ==========
CREATE TABLE utilizador (
    id                  INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email               TEXT NOT NULL UNIQUE,
    estado              TEXT NOT NULL DEFAULT 'ativa'
                        CHECK (estado IN ('ativa', 'bloqueada', 'desativada', 'a_eliminar')),
    bloqueado_ate       TIMESTAMP(0) WITHOUT TIME ZONE,
    eliminar_em         TIMESTAMP(0) WITHOUT TIME ZONE,
    password_hash       TEXT NOT NULL,
    tentativas_falhadas INTEGER NOT NULL DEFAULT 0 CHECK (tentativas_falhadas >= 0)
);

-- Subtipos: o id é PK e FK para utilizador
CREATE TABLE cliente (
    id INTEGER PRIMARY KEY REFERENCES utilizador(id) ON DELETE CASCADE
);

CREATE TABLE personal_trainer (
    id INTEGER PRIMARY KEY REFERENCES utilizador(id) ON DELETE CASCADE
);

CREATE TABLE gestor_sistema (
    id INTEGER PRIMARY KEY REFERENCES utilizador(id) ON DELETE CASCADE
);

-- ========== AÇÕES DO GESTOR ==========
CREATE TABLE gestor_acao (
    id                 INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    gestor_id          INTEGER NOT NULL REFERENCES gestor_sistema(id) ON DELETE RESTRICT,
    utilizador_alvo_id INTEGER NOT NULL REFERENCES utilizador(id)     ON DELETE RESTRICT,
    data               TIMESTAMP(0) WITHOUT TIME ZONE NOT NULL DEFAULT now(),
    acao               TEXT NOT NULL
);

-- ========== INSCRIÇÃO CLIENTE <-> PERSONAL TRAINER ==========
CREATE TABLE inscricao (
    id                  INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    cliente_id          INTEGER NOT NULL UNIQUE REFERENCES cliente(id) ON DELETE CASCADE,
    personal_trainer_id INTEGER NOT NULL REFERENCES personal_trainer(id) ON DELETE RESTRICT,
    estado              TEXT NOT NULL DEFAULT 'pendente'
                        CHECK (estado IN ('pendente', 'ativa', 'recusada', 'expirada', 'cancelada')),
    data_pedido         TIMESTAMP(0) WITHOUT TIME ZONE NOT NULL DEFAULT now()
);

-- ========== CATÁLOGO ==========
CREATE TABLE exercicio (
    id                  INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    personal_trainer_id INTEGER NOT NULL REFERENCES personal_trainer(id) ON DELETE RESTRICT,
    nome                TEXT NOT NULL,
    descricao           TEXT NOT NULL,
    grupo_muscular      TEXT NOT NULL,
    instrucoes          TEXT NOT NULL,
    imagem              TEXT NOT NULL,   -- referência (id/URL) da imagem
    ativo               BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE workout (
    id                  INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    personal_trainer_id INTEGER NOT NULL REFERENCES personal_trainer(id) ON DELETE RESTRICT,
    nome                TEXT NOT NULL,
    descricao           TEXT NOT NULL,
    categoria           TEXT NOT NULL,
    publico             BOOLEAN NOT NULL DEFAULT FALSE,
    ativo               BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE exercicio_workout (
    id           INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    workout_id   INTEGER NOT NULL REFERENCES workout(id)   ON DELETE CASCADE,
    exercicio_id INTEGER NOT NULL REFERENCES exercicio(id) ON DELETE RESTRICT,
    ordem        INTEGER NOT NULL CHECK (ordem BETWEEN 1 AND 20),   -- máx. 20 exercícios
    series       INTEGER NOT NULL CHECK (series > 0),
    repeticoes   INTEGER NOT NULL CHECK (repeticoes > 0),
    duracao      INTEGER NOT NULL CHECK (duracao > 0),
    CONSTRAINT exercicio_workout_workout_id_ordem_unique        UNIQUE (workout_id, ordem),
    CONSTRAINT exercicio_workout_workout_id_exercicio_id_unique UNIQUE (workout_id, exercicio_id)
);

-- ========== CLIENTE: OBJETIVOS E HISTÓRICO ==========
CREATE TABLE objetivo (
    id           INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    cliente_id   INTEGER NOT NULL REFERENCES cliente(id) ON DELETE CASCADE,
    nome         TEXT NOT NULL,
    resumo       TEXT NOT NULL,
    tipo_workout TEXT NOT NULL,
    tipo_prazo   TEXT NOT NULL CHECK (tipo_prazo IN ('diario', 'semanal', 'mensal')),
    meta         INTEGER NOT NULL CHECK (meta > 0),
    progresso    INTEGER NOT NULL DEFAULT 0 CHECK (progresso >= 0)
);

CREATE TABLE execucao_workout (
    id             INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    cliente_id     INTEGER NOT NULL REFERENCES cliente(id) ON DELETE CASCADE,
    workout_id     INTEGER NOT NULL REFERENCES workout(id) ON DELETE RESTRICT,
    data_realizado DATE NOT NULL DEFAULT CURRENT_DATE,
    nome_workout   TEXT NOT NULL
);

-- ========== ÍNDICES NAS FK ==========
CREATE INDEX idx_inscricao_pt        ON inscricao(personal_trainer_id);
CREATE INDEX idx_exercicio_pt        ON exercicio(personal_trainer_id);
CREATE INDEX idx_workout_pt          ON workout(personal_trainer_id);
CREATE INDEX idx_workout_publico     ON workout(publico) WHERE publico;
CREATE INDEX idx_objetivo_cliente    ON objetivo(cliente_id);
CREATE INDEX idx_execucao_cliente    ON execucao_workout(cliente_id, data_realizado);
CREATE INDEX idx_execucao_workout    ON execucao_workout(workout_id);
CREATE INDEX idx_exercicio_workout_e ON exercicio_workout(exercicio_id);
CREATE INDEX idx_gestor_acao_gestor  ON gestor_acao(gestor_id);
CREATE INDEX idx_gestor_acao_alvo    ON gestor_acao(utilizador_alvo_id);