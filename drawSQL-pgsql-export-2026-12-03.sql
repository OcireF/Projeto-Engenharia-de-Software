CREATE TABLE "Utilizador"(
    "id" INTEGER NOT NULL,
    "email" TEXT NOT NULL,
    "estado" TEXT NOT NULL,
    "bloqueadoAté" DATE NOT NULL,
    "password_hash" TEXT NOT NULL
);
ALTER TABLE
    "Utilizador" ADD PRIMARY KEY("id");
ALTER TABLE
    "Utilizador" ADD CONSTRAINT "utilizador_email_unique" UNIQUE("email");
CREATE TABLE "Cliente"("id" INTEGER NOT NULL);
ALTER TABLE
    "Cliente" ADD PRIMARY KEY("id");
CREATE TABLE "Personal_Trainer"("id" INTEGER NOT NULL);
ALTER TABLE
    "Personal_Trainer" ADD PRIMARY KEY("id");
CREATE TABLE "Gestor_Sistema"("id" INTEGER NOT NULL);
ALTER TABLE
    "Gestor_Sistema" ADD PRIMARY KEY("id");
CREATE TABLE "Gestor_Acao"(
    "id" INTEGER NOT NULL,
    "gestor_Id" INTEGER NOT NULL,
    "utilizador_alvo_id" INTEGER NOT NULL,
    "data" TIMESTAMP(0) WITHOUT TIME ZONE NOT NULL,
    "acao" TEXT NOT NULL
);
ALTER TABLE
    "Gestor_Acao" ADD PRIMARY KEY("id");
ALTER TABLE
    "Gestor_Acao" ADD CONSTRAINT "gestor_acao_gestor_id_unique" UNIQUE("gestor_Id");
ALTER TABLE
    "Gestor_Acao" ADD CONSTRAINT "gestor_acao_utilizador_alvo_id_unique" UNIQUE("utilizador_alvo_id");
CREATE TABLE "Inscricao"(
    "id" INTEGER NOT NULL,
    "cliente_id" INTEGER NOT NULL,
    "personal_trainer_id" INTEGER NOT NULL,
    "estado" TEXT NOT NULL,
    "data_pedido" TIMESTAMP(0) WITHOUT TIME ZONE NOT NULL
);
ALTER TABLE
    "Inscricao" ADD PRIMARY KEY("id");
ALTER TABLE
    "Inscricao" ADD CONSTRAINT "inscricao_cliente_id_unique" UNIQUE("cliente_id");
ALTER TABLE
    "Inscricao" ADD CONSTRAINT "inscricao_personal_trainer_id_unique" UNIQUE("personal_trainer_id");
CREATE TABLE "Exercicio"(
    "id" INTEGER NOT NULL,
    "personal_trainer_id" INTEGER NOT NULL,
    "nome" TEXT NOT NULL,
    "descricao" TEXT NOT NULL,
    "grupo_muscular" TEXT NOT NULL,
    "instrucoes" TEXT NOT NULL,
    "imagem" TEXT NOT NULL
);
ALTER TABLE
    "Exercicio" ADD PRIMARY KEY("id");
CREATE TABLE "Workout"(
    "id" INTEGER NOT NULL,
    "personal_trainer_id" INTEGER NOT NULL,
    "nome" TEXT NOT NULL,
    "descricao" TEXT NOT NULL,
    "categoria" TEXT NOT NULL,
    "publico" BOOLEAN NOT NULL
);
ALTER TABLE
    "Workout" ADD PRIMARY KEY("id");
CREATE TABLE "Objetivo"(
    "id" INTEGER NOT NULL,
    "cliente_id" INTEGER NOT NULL,
    "nome" TEXT NOT NULL,
    "resumo" TEXT NOT NULL,
    "tipo_workout" TEXT NOT NULL,
    "tipo_prazo" TEXT NOT NULL,
    "meta" INTEGER NOT NULL,
    "progresso" INTEGER NOT NULL
);
ALTER TABLE
    "Objetivo" ADD PRIMARY KEY("id");
CREATE TABLE "Execucao_Workout"(
    "id" INTEGER NOT NULL,
    "cliente_id" INTEGER NOT NULL,
    "workout_id" INTEGER NOT NULL,
    "data_realizado" DATE NOT NULL,
    "nome_workout" TEXT NOT NULL
);
ALTER TABLE
    "Execucao_Workout" ADD PRIMARY KEY("id");
CREATE TABLE "Exercicio_workout"(
    "id" INTEGER NOT NULL,
    "workout_id" INTEGER NOT NULL,
    "exercicio_id" INTEGER NOT NULL,
    "ordem" INTEGER NOT NULL,
    "series" INTEGER NOT NULL,
    "repeticoes" INTEGER NOT NULL,
    "duracao" INTEGER NOT NULL
);
ALTER TABLE
    "Exercicio_workout" ADD PRIMARY KEY("id");
ALTER TABLE
    "Exercicio_workout" ADD CONSTRAINT "exercicio_workout_ordem_unique" UNIQUE("ordem");
ALTER TABLE
    "Utilizador" ADD CONSTRAINT "utilizador_id_foreign" FOREIGN KEY("id") REFERENCES "Personal_Trainer"("id");
ALTER TABLE
    "Workout" ADD CONSTRAINT "workout_personal_trainer_id_foreign" FOREIGN KEY("personal_trainer_id") REFERENCES "Personal_Trainer"("id");
ALTER TABLE
    "Gestor_Acao" ADD CONSTRAINT "gestor_acao_gestor_id_foreign" FOREIGN KEY("gestor_Id") REFERENCES "Gestor_Sistema"("id");
ALTER TABLE
    "Objetivo" ADD CONSTRAINT "objetivo_cliente_id_foreign" FOREIGN KEY("cliente_id") REFERENCES "Cliente"("id");
ALTER TABLE
    "Inscricao" ADD CONSTRAINT "inscricao_personal_trainer_id_foreign" FOREIGN KEY("personal_trainer_id") REFERENCES "Personal_Trainer"("id");
ALTER TABLE
    "Exercicio_workout" ADD CONSTRAINT "exercicio_workout_workout_id_foreign" FOREIGN KEY("workout_id") REFERENCES "Workout"("id");
ALTER TABLE
    "Execucao_Workout" ADD CONSTRAINT "execucao_workout_workout_id_foreign" FOREIGN KEY("workout_id") REFERENCES "Workout"("id");
ALTER TABLE
    "Utilizador" ADD CONSTRAINT "utilizador_id_foreign" FOREIGN KEY("id") REFERENCES "Gestor_Sistema"("id");
ALTER TABLE
    "Cliente" ADD CONSTRAINT "cliente_id_foreign" FOREIGN KEY("id") REFERENCES "Utilizador"("id");
ALTER TABLE
    "Exercicio" ADD CONSTRAINT "exercicio_personal_trainer_id_foreign" FOREIGN KEY("personal_trainer_id") REFERENCES "Personal_Trainer"("id");
ALTER TABLE
    "Gestor_Acao" ADD CONSTRAINT "gestor_acao_utilizador_alvo_id_foreign" FOREIGN KEY("utilizador_alvo_id") REFERENCES "Utilizador"("id");
ALTER TABLE
    "Inscricao" ADD CONSTRAINT "inscricao_cliente_id_foreign" FOREIGN KEY("cliente_id") REFERENCES "Cliente"("id");
ALTER TABLE
    "Exercicio_workout" ADD CONSTRAINT "exercicio_workout_exercicio_id_foreign" FOREIGN KEY("exercicio_id") REFERENCES "Exercicio"("id");
ALTER TABLE
    "Execucao_Workout" ADD CONSTRAINT "execucao_workout_cliente_id_foreign" FOREIGN KEY("cliente_id") REFERENCES "Cliente"("id");