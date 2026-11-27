CREATE TABLE [dbo].[Equipo] (
    [IDEquipo]           INT IDENTITY(1,1)  NOT NULL,
    [Codigo]             VARCHAR(20) NOT NULL,
    [Estado]             VARCHAR (20) NOT NULL,
    [FechaAdquisicion]   DATE         NOT NULL,
    [Observacion]        VARCHAR (60) NULL,
    [IDTipoEquipamiento] INT  NULL,
    [IDDeposito]         INT  NULL,
    PRIMARY KEY CLUSTERED ([IDEquipo] ASC),
    FOREIGN KEY ([IDDeposito]) REFERENCES [dbo].[Deposito] ([IDDeposito]),
    FOREIGN KEY ([IDTipoEquipamiento]) REFERENCES [dbo].[TipoEquipamiento] ([IDTipoEquipamiento]),
    UNIQUE NONCLUSTERED ([Codigo] ASC)
);

