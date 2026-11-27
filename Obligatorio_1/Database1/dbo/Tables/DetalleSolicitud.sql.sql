CREATE TABLE [dbo].[DetalleSolicitud] (
    [IDDetalleSolicitud] INT IDENTITY(1,1) NOT NULL,
    [IDSolicitud]        INT NOT NULL,
    [IDTipoEquipamiento] INT NOT NULL,
    [Cantidad]           INT NOT NULL,
    PRIMARY KEY CLUSTERED ([IDDetalleSolicitud] ASC),
    FOREIGN KEY ([IDSolicitud]) REFERENCES [dbo].[Solicitud] ([IDSolicitud]),
    FOREIGN KEY ([IDTipoEquipamiento]) REFERENCES [dbo].[TipoEquipamiento] ([IDTipoEquipamiento])
);

