
    CREATE OR ALTER PROCEDURE dbo.VE5_BuscarAutorPorId
         @Id INT
     AS
    BEGIN
    SET NOCOUNT ON;
    SELECT Autor
    FROM dbo.VE5_Comentarios
    WHERE Id = @Id;
   END;