-- Corrige EstadoCivil e MeioEntradaBrasil dos imigrantes cadastrados pelo front
-- antes da correção do mapeamento de enums (o front enviava tudo deslocado em +1).
--
-- RODAR UMA ÚNICA VEZ, logo após publicar back + front corrigidos.
-- Registros criados depois do deploy já estão certos: por isso o corte por data.
--
-- Atenção: registros vindos do seeder de demonstração (ImigranteDataSeeder) já
-- estavam corretos. Se a base de produção recebeu esse seed, exclua-os do UPDATE.

-- 1) Ajuste para o momento do deploy (UTC, mesmo fuso de DataCadastro).
SET @corte = '2026-12-03 00:00:00';

-- 2) Backup (nada é apagado; a tabela de backup fica para conferência).
CREATE TABLE imigrantes_backup_20261202 AS SELECT * FROM imigrantes;

-- 3) Prévia: como ficará cada registro.
SELECT Id, Nome, DataCadastro,
       EstadoCivil AS EstadoCivilAtual,
       CASE EstadoCivil
           WHEN 'Casado'     THEN 'Solteiro'
           WHEN 'Divorciado' THEN 'Casado'
           WHEN 'Viuvo'      THEN 'Divorciado'
           WHEN '4'          THEN 'Viuvo'
           WHEN '5'          THEN 'UniaoEstavel'
           WHEN '6'          THEN 'Separado'
           ELSE EstadoCivil
       END AS EstadoCivilCorrigido,
       MeioEntradaBrasil AS MeioAtual,
       CASE MeioEntradaBrasil
           WHEN 'Terrestre' THEN 'Aerea'
           WHEN 'Maritima'  THEN 'Terrestre'
           WHEN 'Fluvial'   THEN 'Maritima'
           WHEN '4'         THEN 'Fluvial'
           ELSE MeioEntradaBrasil
       END AS MeioCorrigido
FROM imigrantes
WHERE DataCadastro < @corte
ORDER BY DataCadastro;

-- 4) Correção. O CASE lê os valores originais da linha, então não há "duplo deslocamento".
START TRANSACTION;

UPDATE imigrantes
SET EstadoCivil = CASE EstadoCivil
        WHEN 'Casado'     THEN 'Solteiro'
        WHEN 'Divorciado' THEN 'Casado'
        WHEN 'Viuvo'      THEN 'Divorciado'
        WHEN '4'          THEN 'Viuvo'
        WHEN '5'          THEN 'UniaoEstavel'
        WHEN '6'          THEN 'Separado'
        ELSE EstadoCivil
    END,
    MeioEntradaBrasil = CASE MeioEntradaBrasil
        WHEN 'Terrestre' THEN 'Aerea'
        WHEN 'Maritima'  THEN 'Terrestre'
        WHEN 'Fluvial'   THEN 'Maritima'
        WHEN '4'         THEN 'Fluvial'
        ELSE MeioEntradaBrasil
    END
WHERE DataCadastro < @corte;

-- Confira o resultado antes de confirmar. Se algo estiver errado: ROLLBACK;
SELECT EstadoCivil, MeioEntradaBrasil, COUNT(*) FROM imigrantes GROUP BY EstadoCivil, MeioEntradaBrasil;

COMMIT;

-- 5) CPFs incompletos aceitos antes da correção. Esses cadastros vão recusar a
--    próxima edição ("CPF deve conter 11 dígitos") até o CPF ser completado.
SELECT Id, Nome, Cpf FROM imigrantes WHERE Cpf IS NOT NULL AND Cpf NOT REGEXP '^[0-9]{11}$';
