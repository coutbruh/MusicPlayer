--CREATE TABLE DownloadsMusic (
--    Id INT IDENTITY(1,1) PRIMARY KEY,      -- уникальный идентификатор
--    Title NVARCHAR(255) NOT NULL,            -- название песни
--    Artist NVARCHAR(255),                      -- исполнитель
--    Album NVARCHAR(255),                       -- альбом
--    DownloadDate DATETIME DEFAULT GETDATE(), -- дата скачивания
--    FilePath NVARCHAR(500),                    -- путь к файлу на диске
--    FileSize INT,                            -- размер файла в байтах
--    Format NVARCHAR(50)                        -- формат файла (например, mp3, wav)
--);
INSERT INTO DownloadsMusic (Title, Artist, Album, DownloadDate, FilePath, FileSize, Format)
VALUES 
('DJ_Andrey', 'Тихая_Река', 'DJ_DURAK', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\DJ_ANDREY_-_Тихая_Река_(sefon.co).mp3', 5000000, 'mp3'),
('-', 'Тихая_Река', 'DJ_DURAK', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\-_Тихая_река_(sefon.co).mp3', 5000000, 'mp3'),
('Анна_Пиркова', 'Тихая_Река', 'DJ_DURAK', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Анна_Пиркова_-_Тихая_река_(sefon.co).mp3', 5000000, 'mp3'),

('День_рождения', 'Ленинград', 'Leningrad_Live', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Ленинград_-_День_рождения_(live_НАШЕСТВИЕ_2014)_(sefon.co).mp3', 5000000, 'mp3'),
('День_рождения', 'Ленинград', 'Leningrad_Live', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Ленинград_-_День_рождения_(live_@_Нашествие-2015)_(sefon.co).mp3', 5000000, 'mp3'),
('День_рождения', 'Ленинград', 'Leningrad_Live', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Ленинград_-_День_Рождения_(Нашествие_2014)_(sefon.co).mp3', 5000000, 'mp3'),

('The Lady Is A Tramp ', 'Lady Gaga', 'Winter', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Tony Bennett & Lady GaGa - The Lady Is A Tramp.mp3', 5000000, 'mp3'),
('Abracadabra', 'Lady Gaga', 'Winter', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Lady Gaga - Abracadabra.mp3', 5000000, 'mp3'),
('Bloody Mary', 'Lady Gaga', 'Winter', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Lady Gaga - Bloody Mary.mp3', 5000000, 'mp3'),
('Judas', 'Lady Gaga', 'Winter', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Lady Gaga - Judas.mp3', 5000000, 'mp3'),

('No Love In LA', 'Palaye Royale', 'Broken', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Palaye Royale - No Love In LA.mp3', 5000000, 'mp3'),
('Broken', 'Palaye Royale', 'Broken', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Palaye Royale - Broken.mp3', 5000000, 'mp3'),
('Death Dance', 'Palaye Royale', 'Broken', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Palaye Royale - Death Dance.mp3', 5000000, 'mp3'),
('Mr. Doctor Man', 'Palaye Royale', 'Broken', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Palaye Royale - Mr. Doctor Man.mp3', 5000000, 'mp3'),
('Oblivion', 'Palaye Royale', 'Broken', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Palaye Royale - Oblivion.mp3', 5000000, 'mp3'),

('505', 'Arctic Monkeys', '5005', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Arctic Monkeys - 505.mp3', 5000000, 'mp3'),
('A Certain Romance', 'Arctic Monkeys', '5005', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Arctic Monkeys - A Certain Romance.mp3', 5000000, 'mp3'),
('American Sports', 'Arctic Monkeys', '5005', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Arctic Monkeys - American Sports.mp3', 5000000, 'mp3'),
('Do I Wanna Know', 'Arctic Monkeys', '5005', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Arctic Monkeys - Do I Wanna Know.mp3', 5000000, 'mp3'),

('Do I Wanna Know', 'Arctic Monkeys', '5005', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Arctic Monkeys - Do I Wanna Know.mp3', 5000000, 'mp3'),
('Do I Wanna Know', 'Arctic Monkeys', '5005', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Arctic Monkeys - Do I Wanna Know.mp3', 5000000, 'mp3'),
('Do I Wanna Know', 'Arctic Monkeys', '5005', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Arctic Monkeys - Do I Wanna Know.mp3', 5000000, 'mp3'),
('Do I Wanna Know', 'Arctic Monkeys', '5005', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Arctic Monkeys - Do I Wanna Know.mp3', 5000000, 'mp3'),
('Do I Wanna Know', 'Arctic Monkeys', '5005', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\Arctic Monkeys - Do I Wanna Know.mp3', 5000000, 'mp3'),

('hometown', 'cleopatric', 'BUMMER', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\cleopatrick - hometown.mp3', 5000000, 'mp3'),
('2008', 'cleopatric', 'BUMMER', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\cleopatrick - 2008.mp3', 5000000, 'mp3'),
('WHY JULY', 'cleopatric', 'BUMMER', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\cleopatrick - WHY JULY.mp3', 5000000, 'mp3'),
('PEPPERS GHOST', 'cleopatric', 'BUMMER', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\cleopatrick - PEPPERS GHOST.mp3', 5000000, 'mp3'),
('ZUCK', 'cleopatric', 'BUMMER', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\cleopatrick - ZUCK.mp3', 5000000, 'mp3'),
('VICTORIA PARK', 'cleopatric', 'BUMMER', GETDATE(), '\\iscsi\profstud\KonuhDA\Desktop\Proect Numbero_1\cleopatrick - VICTORIA PARK.mp3', 5000000, 'mp3')