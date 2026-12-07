-- Флаг активности пользователя (выполняется автоматически при старте API, скрипт — для ручного запуска)
IF COL_LENGTH('Users', 'IsActive') IS NULL
    ALTER TABLE Users ADD IsActive bit NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1;
