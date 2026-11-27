CREATE TABLE [dbo].[Resenia] (
    [IDResenia]  INT IDENTITY(1,1)  NOT NULL,
    [IDCliente]  INT  NOT NULL,
    [Valoracion] INT          NULL,
    [Comentario] VARCHAR (60) NULL,
    PRIMARY KEY CLUSTERED ([IDResenia] ASC),
    FOREIGN KEY ([IDCliente]) REFERENCES [dbo].[Cliente] ([IDCliente])
);

