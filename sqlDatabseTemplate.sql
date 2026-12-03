-- ========== UTILIZADORES ==========
CREATE TABLE utilizador (
    id                  INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email               VARCHAR(255) NOT NULL UNIQUE,
    password_hash       VARCHAR(255) NOT NULL,
    estado              VARCHAR(20)  NOT NULL DEFAULT 'ativo'
                        CHECK (estado IN ('ativo', 'inativo', 'bloqueado')),
    tentativas_falhadas INT          NOT NULL DEFAULT 0 CHECK (tentativas_falhadas >= 0),
    bloqueado_ate       TIMESTAMPTZ
);

CREATE TABLE cliente (
    id INT PRIMARY KEY REFERENCES utilizador(id) ON DELETE CASCADE
);

CREATE TABLE personal_trainer (
    id INT PRIMARY KEY REFERENCES utilizador(id) ON DELETE CASCADE
);

CREATE TABLE gestor_sistema (
    id INT PRIMARY KEY REFERENCES utilizador(id) ON DELETE CASCADE
);

-- ========== INSCRIÇÃO CLIENTE <-> PERSONAL TRAINER ==========
CREATE TABLE inscricao (
    id                  INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    cliente_id          INT NOT NULL UNIQUE REFERENCES cliente(id) ON DELETE CASCADE,
    personal_trainer_id INT NOT NULL REFERENCES personal_trainer(id) ON DELETE CASCADE,
    estado              VARCHAR(20) NOT NULL DEFAULT 'pendente'
                        CHECK (estado IN ('pendente', 'aceite', 'recusada')),
    data_pedido         DATE NOT NULL DEFAULT CURRENT_DATE
);

-- ========== CATÁLOGO ==========
CREATE TABLE exercicio (
    id                  INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    personal_trainer_id INT REFERENCES personal_trainer(id) ON DELETE CASCADE,
    nome                VARCHAR(150) NOT NULL,
    descricao           TEXT,
    grupo_muscular      VARCHAR(100),
    instrucoes          TEXT,
    imagem              VARCHAR(255)   -- referência (id/URL) da imagem na BD de imagens
);

CREATE TABLE workout (
    id                  INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    personal_trainer_id INT REFERENCES personal_trainer(id) ON DELETE CASCADE,
    nome                VARCHAR(150) NOT NULL,
    descricao           TEXT,
    categoria           VARCHAR(100),
    publico             BOOLEAN NOT NULL DEFAULT FALSE
);

CREATE TABLE exercicio_workout (
    id           INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    workout_id   INT NOT NULL REFERENCES workout(id)   ON DELETE CASCADE,
    exercicio_id INT NOT NULL REFERENCES exercicio(id) ON DELETE RESTRICT, -- não se remove exercício usado num workout
    ordem        INT NOT NULL CHECK (ordem BETWEEN 1 AND 20),              -- máx. 20 exercícios
    series       INT CHECK (series > 0),
    repeticoes   INT CHECK (repeticoes > 0),
    duracao      INT CHECK (duracao > 0),                                  -- p.ex. segundos
    UNIQUE (workout_id, ordem),
    UNIQUE (workout_id, exercicio_id)
);

-- ========== CLIENTE: HISTÓRICO E OBJETIVOS ==========
CREATE TABLE execucao_workout (
    id             INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    cliente_id     INT  NOT NULL REFERENCES cliente(id) ON DELETE CASCADE,
    workout_id     INT  REFERENCES workout(id) ON DELETE SET NULL,
    data_realizado DATE NOT NULL DEFAULT CURRENT_DATE,
    nome_workout   VARCHAR(150) NOT NULL   -- cópia do nome, para o histórico sobreviver a alterações
);

CREATE TABLE objetivo (
    id           INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    cliente_id   INT NOT NULL REFERENCES cliente(id) ON DELETE CASCADE,
    nome         VARCHAR(150) NOT NULL,
    resumo       TEXT,
    tipo_workout VARCHAR(100),
    tipo_prazo   VARCHAR(20) NOT NULL CHECK (tipo_prazo IN ('diario', 'semanal', 'mensal')),
    meta         INT NOT NULL CHECK (meta > 0),
    progresso    INT NOT NULL DEFAULT 0 CHECK (progresso >= 0)
);

-- ========== AÇÕES DO GESTOR ==========
CREATE TABLE gestor_acao (
    id                 INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    gestor_id          INT NOT NULL REFERENCES gestor_sistema(id),
    utilizador_alvo_id INT REFERENCES utilizador(id) ON DELETE SET NULL,
    data               TIMESTAMPTZ NOT NULL DEFAULT now(),
    acao               VARCHAR(255) NOT NULL
);

-- Índices nas FKs mais consultadas
CREATE INDEX idx_inscricao_pt    ON inscricao(personal_trainer_id);
CREATE INDEX idx_workout_pt      ON workout(personal_trainer_id);
CREATE INDEX idx_workout_publico ON workout(publico) WHERE publico;
CREATE INDEX idx_exec_cliente    ON execucao_workout(cliente_id, data_realizado);
CREATE INDEX idx_objetivo_cli    ON objetivo(cliente_id);