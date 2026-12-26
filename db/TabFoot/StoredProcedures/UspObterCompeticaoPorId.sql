If Exists(Select * From sysobjects Where ID = OBJECT_ID(N'[dbo].[UspObterCompeticaoPorId]') And OBJECTPROPERTY(ID, N'IsProcedure') = 1)
	DROP PROCEDURE [dbo].[UspObterCompeticaoPorId]
GO

SET QUOTED_IDENTIFIER OFF
SET ANSI_NULLS ON

GO

CREATE PROCEDURE [dbo].[UspObterCompeticaoPorId]
	@Id UniqueIdentifier

WITH ENCRYPTION
AS

SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED
SET NOCOUNT ON

 SELECT C.[Id],
        C.[Descricao],
		C.[DataInicio],
		C.[DataTermino],
		C.[PontoVitoria],
		C.[PontoEmpate],
		C.[DataHoraInclusao],
		C.[DataHoraUltimaAlteracao]
   FROM [dbo].[Competicao] AS C WITH(NOLOCK)
  WHERE [C].[Id] = @Id 

GO