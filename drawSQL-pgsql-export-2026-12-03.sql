CREATE TABLE "utilizador"(
    "id" INTEGER NOT NULL,
    "email" TEXT NOT NULL,
    "estado" TEXT NOT NULL DEFAULT 'ativa',
    "bloqueado_ate" TIMESTAMP(0) WITHOUT TIME ZONE NOT NULL,
    "password_hash" TEXT NOT NULL,
    "tentativas_falhadas" INTEGER NOT NULL DEFAULT 0
);
ALTER TABLE
    "utilizador" ADD PRIMARY KEY("id");
ALTER TABLE
    "utilizador" ADD CONSTRAINT "utilizador_email_unique" UNIQUE("email");
CREATE TABLE "cliente"("id" INTEGER NOT NULL);
ALTER TABLE
    "cliente" ADD PRIMARY KEY("id");
CREATE TABLE "personal_trainer"("id" INTEGER NOT NULL);
ALTER TABLE
    "personal_trainer" ADD PRIMARY KEY("id");
CREATE TABLE "gestor_sistema"("id" INTEGER NOT NULL);
ALTER TABLE
    "gestor_sistema" ADD PRIMARY KEY("id");
CREATE TABLE "gestor_acao"(
    "id" INTEGER NOT NULL,
    "gestor_id" INTEGER NOT NULL,
    "utilizador_alvo_id" INTEGER NOT NULL,
    "data" TIMESTAMP(0) WITHOUT TIME ZONE NOT NULL,
    "acao" TEXT NOT NULL
);
ALTER TABLE
    "gestor_acao" ADD PRIMARY KEY("id");
CREATE TABLE "inscricao"(
    "id" INTEGER NOT NULL,
    "cliente_id" INTEGER NOT NULL,
    "personal_trainer_id" INTEGER NOT NULL,
    "estado" TEXT NOT NULL,
    "data_pedido" TIMESTAMP(0) WITHOUT TIME ZONE NOT NULL
);
ALTER TABLE
    "inscricao" ADD PRIMARY KEY("id");
ALTER TABLE
    "inscricao" ADD CONSTRAINT "inscricao_cliente_id_unique" UNIQUE("cliente_id");
CREATE TABLE "exercicio"(
    "id" INTEGER NOT NULL,
    "personal_trainer_id" INTEGER NOT NULL,
    "nome" TEXT NOT NULL,
    "descricao" TEXT NOT NULL,
    "grupo_muscular" TEXT NOT NULL,
    "instrucoes" TEXT NOT NULL,
    "imagem" TEXT NOT NULL,
    "ativo" BOOLEAN NOT NULL DEFAULT 'tru'
);
ALTER TABLE
    "exercicio" ADD PRIMARY KEY("id");
CREATE TABLE "workout"(
    "id" INTEGER NOT NULL,
    "personal_trainer_id" INTEGER NOT NULL,
    "nome" TEXT NOT NULL,
    "descricao" TEXT NOT NULL,
    "categoria" TEXT NOT NULL,
    "publico" BOOLEAN NOT NULL DEFAULT FALSE,
    "ativo" BOOLEAN NOT NULL DEFAULT TRUE
);
ALTER TABLE
    "workout" ADD PRIMARY KEY("id");
CREATE TABLE "objetivo"(
    "id" INTEGER NOT NULL,
    "cliente_id" INTEGER NOT NULL,
    "nome" TEXT NOT NULL,
    "resumo" TEXT NOT NULL,
    "tipo_workout" TEXT NOT NULL,
    "tipo_prazo" TEXT NOT NULL,
    "meta" INTEGER NOT NULL,
    "progresso" INTEGER NOT NULL DEFAULT 0
);
ALTER TABLE
    "objetivo" ADD PRIMARY KEY("id");
CREATE TABLE "execucao_workout"(
    "id" INTEGER NOT NULL,
    "cliente_id" INTEGER NOT NULL,
    "workout_id" INTEGER NOT NULL,
    "data_realizado" DATE NOT NULL,
    "nome_workout" TEXT NOT NULL
);
ALTER TABLE
    "execucao_workout" ADD PRIMARY KEY("id");
CREATE TABLE "exercicio_workout"(
    "id" INTEGER NOT NULL,
    "workout_id" INTEGER NOT NULL,
    "exercicio_id" INTEGER NOT NULL,
    "ordem" INTEGER NOT NULL,
    "series" INTEGER NOT NULL,
    "repeticoes" INTEGER NOT NULL,
    "duracao" INTEGER NOT NULL
);
ALTER TABLE
    "exercicio_workout" ADD CONSTRAINT "exercicio_workout_workout_id_ordem_unique" UNIQUE("workout_id", "ordem");
ALTER TABLE
    "exercicio_workout" ADD CONSTRAINT "exercicio_workout_workout_id_exercicio_id_unique" UNIQUE("workout_id", "exercicio_id");
ALTER TABLE
    "exercicio_workout" ADD PRIMARY KEY("id");
ALTER TABLE
    "utilizador" ADD CONSTRAINT "utilizador_id_foreign" FOREIGN KEY("id") REFERENCES "personal_trainer"("id");
ALTER TABLE
    "workout" ADD CONSTRAINT "workout_personal_trainer_id_foreign" FOREIGN KEY("personal_trainer_id") REFERENCES "personal_trainer"("id");
ALTER TABLE
    "gestor_acao" ADD CONSTRAINT "gestor_acao_gestor_id_foreign" FOREIGN KEY("gestor_id") REFERENCES "gestor_sistema"("id");
ALTER TABLE
    "objetivo" ADD CONSTRAINT "objetivo_cliente_id_foreign" FOREIGN KEY("cliente_id") REFERENCES "cliente"("id");
ALTER TABLE
    "inscricao" ADD CONSTRAINT "inscricao_personal_trainer_id_foreign" FOREIGN KEY("personal_trainer_id") REFERENCES "personal_trainer"("id");
ALTER TABLE
    "exercicio_workout" ADD CONSTRAINT "exercicio_workout_workout_id_foreign" FOREIGN KEY("workout_id") REFERENCES "workout"("id");
ALTER TABLE
    "execucao_workout" ADD CONSTRAINT "execucao_workout_workout_id_foreign" FOREIGN KEY("workout_id") REFERENCES "workout"("id");
ALTER TABLE
    "utilizador" ADD CONSTRAINT "utilizador_id_foreign" FOREIGN KEY("id") REFERENCES "gestor_sistema"("id");
ALTER TABLE
    "cliente" ADD CONSTRAINT "cliente_id_foreign" FOREIGN KEY("id") REFERENCES "utilizador"("id");
ALTER TABLE
    "exercicio" ADD CONSTRAINT "exercicio_personal_trainer_id_foreign" FOREIGN KEY("personal_trainer_id") REFERENCES "personal_trainer"("id");
ALTER TABLE
    "gestor_acao" ADD CONSTRAINT "gestor_acao_utilizador_alvo_id_foreign" FOREIGN KEY("utilizador_alvo_id") REFERENCES "utilizador"("id");
ALTER TABLE
    "inscricao" ADD CONSTRAINT "inscricao_cliente_id_foreign" FOREIGN KEY("cliente_id") REFERENCES "cliente"("id");
ALTER TABLE
    "exercicio_workout" ADD CONSTRAINT "exercicio_workout_exercicio_id_foreign" FOREIGN KEY("exercicio_id") REFERENCES "exercicio"("id");
ALTER TABLE
    "execucao_workout" ADD CONSTRAINT "execucao_workout_cliente_id_foreign" FOREIGN KEY("cliente_id") REFERENCES "cliente"("id");