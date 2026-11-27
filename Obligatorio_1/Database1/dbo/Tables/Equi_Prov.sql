CREATE TABLE [dbo].[Equi_Prov] (
    [IDEquipo]    INT NOT NULL,
    [IDProveedor] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([IDEquipo] ASC, [IDProveedor] ASC),
    FOREIGN KEY ([IDEquipo]) REFERENCES [dbo].[Equipo] ([IDEquipo]),
    FOREIGN KEY ([IDProveedor]) REFERENCES [dbo].[Proveedor] ([IDProveedor])
);

