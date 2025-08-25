
CREATE TABLE Filmes (
    IdFilme INT PRIMARY KEY IDENTITY(1,1),
    Titulo NVARCHAR(150) NOT NULL,
    Genero NVARCHAR(50),
    Ano INT
);

CREATE TABLE Sessoes (
    IdSessao INT PRIMARY KEY IDENTITY(1,1),
    IdFilme INT NOT NULL,
    Data DATE NOT NULL,
    Hora TIME NOT NULL,

    CONSTRAINT FK_Sessoes_Filmes FOREIGN KEY (IdFilme)
        REFERENCES Filmes(IdFilme)
        ON DELETE CASCADE
);