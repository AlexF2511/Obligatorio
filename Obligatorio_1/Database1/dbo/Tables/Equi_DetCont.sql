CREATE TABLE [dbo].[Equi_DetCont] (
    [IDEquipo]              INT NOT NULL,
    [IDDetalleContratacion] INT NOT NULL,
    [IDContratacion]        INT NOT NULL,
    PRIMARY KEY CLUSTERED ([IDEquipo] ASC, [IDDetalleContratacion] ASC, [IDContratacion] ASC),
    FOREIGN KEY ([IDEquipo]) REFERENCES [dbo].[Equipo] ([IDEquipo]),
    FOREIGN KEY ([IDDetalleContratacion], [IDContratacion]) REFERENCES [dbo].[DetalleContratacion] ([IDDetalleContratacion], [IDContratacion])
);

