CREATE TABLE [dbo].[Solicitud] (
    [IDSolicitud] INT IDENTITY(1,1)  NOT NULL,
    [Fecha]       DATE         NOT NULL,
    [Estado]      VARCHAR (20) NOT NULL,
    [Observacion] VARCHAR (60) NULL,
    [IDCliente]   INT NOT NULL,
    [IDEvento]   INT NOT NULL,
    PRIMARY KEY CLUSTERED ([IDSolicitud] ASC),
    FOREIGN KEY ([IDCliente]) REFERENCES [dbo].[Cliente] ([IDCliente]),
    FOREIGN KEY ([IDEvento]) REFERENCES [dbo].[Eventos] ([IDEvento])
);

