CREATE TABLE [dbo].[MovimientoEquipo] (
    [IDMovimientoEquipo] INT IDENTITY(1,1)  NOT NULL,
    [IDEquipo]           INT  NOT NULL,
    [FechaLlegada]       DATE         NOT NULL,
    [FechaSalida]        DATE         NOT NULL,
    [Motivo]             VARCHAR (60) NOT NULL,
    [IDDeposito]         INT  NULL,
    PRIMARY KEY CLUSTERED ([IDMovimientoEquipo] ASC),
    FOREIGN KEY ([IDDeposito]) REFERENCES [dbo].[Deposito] ([IDDeposito]),
    FOREIGN KEY ([IDEquipo]) REFERENCES [dbo].[Equipo] ([IDEquipo])
);

