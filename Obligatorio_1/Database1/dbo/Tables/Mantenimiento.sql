CREATE TABLE [dbo].[Mantenimiento] (
    [IDMantenimiento]   INT IDENTITY(1,1)  NOT NULL,
    [IDEquipo]          INT  NOT NULL,
    [Fecha]             DATE         NOT NULL,
    [Motivo]            VARCHAR (60) NOT NULL,
    [TrabajoRealizado]  VARCHAR (60) NOT NULL,
    [TipoMantenimiento] VARCHAR (60) NOT NULL,
    [Observacion]       VARCHAR (60) NULL,
    PRIMARY KEY CLUSTERED ([IDMantenimiento] ASC),
    FOREIGN KEY ([IDEquipo]) REFERENCES [dbo].[Equipo] ([IDEquipo])
);

