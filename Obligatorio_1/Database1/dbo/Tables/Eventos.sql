CREATE TABLE [dbo].[Eventos] (
    [IDEvento]      INT IDENTITY(1,1)  NOT NULL,
    [Fecha]         DATE         NOT NULL,
    [Ubicacion]     VARCHAR (60) NOT NULL,
    [HoraInicio]    DATETIME     NOT NULL,
    [HoraFin]       DATETIME     NOT NULL,
    [CantAsist]     INT          NOT NULL,
    [IDCliente]     INT NOT NULL,
    [IDTipoEvento] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([IDEvento] ASC),
    FOREIGN KEY ([IDCliente]) REFERENCES [dbo].[Cliente] ([IDCliente]),
    FOREIGN KEY ([IDTipoEvento]) REFERENCES [dbo].[TipoEvento] ([IDTipoEvento])
);

