-- Settings.db schema (no data). Create with: sqlite3 bin\Debug\Database\Settings.db < Settings.schema.sql
CREATE TABLE SqlSettings (
    Id          INTEGER PRIMARY KEY CHECK (Id = 1),
    Server      TEXT    NOT NULL DEFAULT '',
    Database_   TEXT    NOT NULL DEFAULT '',
    Username    TEXT    NOT NULL DEFAULT '',
    Password    TEXT    NOT NULL DEFAULT '',
    UpdatedAt   TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);
CREATE TABLE LogoSettings (
    Id          INTEGER PRIMARY KEY CHECK (Id = 1),
    SetupPath   TEXT    NOT NULL DEFAULT '',
    Username    TEXT    NOT NULL DEFAULT '',
    Password    TEXT    NOT NULL DEFAULT '',
    FirmaNo     TEXT    NOT NULL DEFAULT '',
    DonemNo     TEXT    NOT NULL DEFAULT '',
    FirmaDB     TEXT    NOT NULL DEFAULT '',
    UpdatedAt   TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);
CREATE TABLE AppLog (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Level       TEXT    NOT NULL DEFAULT 'INFO',
    Message     TEXT    NOT NULL DEFAULT '',
    Detail      TEXT,
    CreatedAt   TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);
CREATE TABLE Users (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Username  TEXT    NOT NULL UNIQUE,
    Password  TEXT    NOT NULL,
    FullName  TEXT    NOT NULL DEFAULT '',
    Role      TEXT    NOT NULL DEFAULT 'user',
    Theme     TEXT    NOT NULL DEFAULT 'dark',
    IsActive  INTEGER NOT NULL DEFAULT 1,
    CreatedAt TEXT    NOT NULL DEFAULT (datetime('now','localtime')),
    UpdatedAt TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);
