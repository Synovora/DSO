-- Lire-Temps-Attente.sql : temps d'attente relevés par les postes Oasis, sur les 30 derniers jours.
--
-- Lecture seule. A lancer dans SSMS sur la base oasis.
--   mesures  : nombre d'ouvertures (ou d'envois, de signatures...)
--   typique  : la moitié des attentes sont plus courtes
--   lent     : une attente sur dix est plus longue
--   lectures : connexions à la base par ouverture, en moyenne
-- « (échec) » : le serveur n'a pas répondu ou a refusé.
--
-- Une ligne de oa_log regroupe les mesures d'un écran sur dix minutes, pour un poste :
--   version=1.0.0.12; nombre=3; lectures=60; ms=1850,1420,1390
SET NOCOUNT ON;
DECLARE @depuis datetime = DATEADD(DAY, -30, GETDATE());

WITH lignes AS (
    SELECT origine,
           SUBSTRING(description, 9, CHARINDEX('; nombre=', description) - 9) AS version,
           CAST(SUBSTRING(description, CHARINDEX('; lectures=', description) + 11,
                CHARINDEX('; ms=', description) - CHARINDEX('; lectures=', description) - 11) AS int) AS lectures,
           CAST('<m>' + REPLACE(SUBSTRING(description, CHARINDEX('; ms=', description) + 5, LEN(description)),
                ',', '</m><m>') + '</m>' AS xml) AS mesures
    FROM oasis.oa_log
    WHERE type_log = 'INFO' AND origine LIKE 'Temps - %' AND date_creation >= @depuis
), mesures AS (
    SELECT l.origine, l.version, m.v.value('.', 'int') AS ms
    FROM lignes l CROSS APPLY l.mesures.nodes('/m') AS m(v)
), centiles AS (
    SELECT origine, version, ms,
           PERCENTILE_CONT(0.5) WITHIN GROUP (ORDER BY ms) OVER (PARTITION BY origine, version) AS typique,
           PERCENTILE_CONT(0.9) WITHIN GROUP (ORDER BY ms) OVER (PARTITION BY origine, version) AS lent
    FROM mesures
), lectures AS (
    SELECT origine, version, SUM(lectures) AS total FROM lignes GROUP BY origine, version
)
SELECT SUBSTRING(c.origine, 9, 50)               AS [ecran ou action],
       c.version,
       COUNT(*)                                  AS mesures,
       CAST(MAX(c.typique) / 1000 AS decimal(9, 2)) AS [typique (s)],
       CAST(MAX(c.lent) / 1000 AS decimal(9, 2))    AS [lent (s)],
       CAST(MAX(c.ms) / 1000.0 AS decimal(9, 2))    AS [maximum (s)],
       CAST(1.0 * MAX(l.total) / COUNT(*) AS decimal(9, 1)) AS lectures
FROM centiles c JOIN lectures l ON l.origine = c.origine AND l.version = c.version
GROUP BY c.origine, c.version
ORDER BY [typique (s)] DESC;

-- Ménage, avec un compte administrateur (les postes n'ont pas le droit de supprimer) :
-- DELETE FROM oasis.oa_log WHERE type_log = 'INFO' AND origine LIKE 'Temps - %' AND date_creation < DATEADD(DAY, -90, GETDATE());
