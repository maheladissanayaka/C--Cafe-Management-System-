CREATE TABLE [dbo].[users] (
    [id]            INT           IDENTITY (1, 1) NULL,
    [username]      VARCHAR (MAX) NULL,
    [password]      VARCHAR (MAX) NULL,
    [profile_image] VARCHAR (MAX) NULL,
    [role]          VARCHAR (MAX) NULL,
    [status]        VARCHAR (MAX) NULL,
    [data_reg]      DATE          NULL,
    PRIMARY KEY CLUSTERED ([id] ASC)
);

