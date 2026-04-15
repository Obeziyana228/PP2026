-- ============================================================
-- Схема БД PostgreSQL + тестовые данные
-- psql -U postgres -d logistika_db -f schema.sql
-- ============================================================

-- Пересоздаём БД (закомментируй если уже существует)
-- DROP DATABASE IF EXISTS logistika_db;
-- CREATE DATABASE logistika_db;
-- \c logistika_db;

-- ============================================================
-- ТАБЛИЦЫ
-- ============================================================

CREATE TABLE IF NOT EXISTS users (
    id SERIAL PRIMARY KEY,
    username VARCHAR(100) NOT NULL UNIQUE,
    password_hash VARCHAR(256) NOT NULL,
    full_name VARCHAR(200) NOT NULL DEFAULT '',
    role VARCHAR(50) NOT NULL DEFAULT 'logist',
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    is_active BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS clients (
    id SERIAL PRIMARY KEY,
    name VARCHAR(200) NOT NULL,
    contact_person VARCHAR(200) NOT NULL DEFAULT '',
    phone VARCHAR(50) NOT NULL DEFAULT '',
    email VARCHAR(200) NOT NULL DEFAULT '',
    address VARCHAR(500) NOT NULL DEFAULT '',
    inn VARCHAR(20) NOT NULL DEFAULT '',
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    is_active BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS drivers (
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(200) NOT NULL,
    license_number VARCHAR(50) NOT NULL DEFAULT '',
    phone VARCHAR(50) NOT NULL DEFAULT '',
    status VARCHAR(50) NOT NULL DEFAULT 'available',
    hired_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    is_active BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS vehicles (
    id SERIAL PRIMARY KEY,
    license_plate VARCHAR(20) NOT NULL,
    model VARCHAR(200) NOT NULL,
    type VARCHAR(50) NOT NULL DEFAULT 'truck',
    load_capacity_ton NUMERIC(10,2) NOT NULL DEFAULT 0,
    fuel_consumption_per100_km NUMERIC(10,2) NOT NULL DEFAULT 0,
    tariff_per_km NUMERIC(10,2) NOT NULL DEFAULT 0,
    status VARCHAR(50) NOT NULL DEFAULT 'available',
    last_maintenance_date TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    driver_id INT REFERENCES drivers(id) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS warehouses (
    id SERIAL PRIMARY KEY,
    name VARCHAR(200) NOT NULL,
    address VARCHAR(500) NOT NULL DEFAULT '',
    city VARCHAR(100) NOT NULL DEFAULT '',
    capacity_m3 NUMERIC(10,2) NOT NULL DEFAULT 0,
    occupied_m3 NUMERIC(10,2) NOT NULL DEFAULT 0,
    contact_phone VARCHAR(50) NOT NULL DEFAULT '',
    is_active BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS orders (
    id SERIAL PRIMARY KEY,
    order_number VARCHAR(50) NOT NULL UNIQUE,
    client_id INT NOT NULL REFERENCES clients(id),
    vehicle_id INT REFERENCES vehicles(id) ON DELETE SET NULL,
    origin_warehouse_id INT REFERENCES warehouses(id) ON DELETE SET NULL,
    destination_warehouse_id INT REFERENCES warehouses(id) ON DELETE SET NULL,
    destination_address VARCHAR(500) NOT NULL DEFAULT '',
    cargo_weight_ton NUMERIC(10,2) NOT NULL DEFAULT 0,
    cargo_volume_m3 NUMERIC(10,2) NOT NULL DEFAULT 0,
    cargo_description VARCHAR(500) NOT NULL DEFAULT '',
    distance_km NUMERIC(10,2) NOT NULL DEFAULT 0,
    status VARCHAR(50) NOT NULL DEFAULT 'new',
    priority VARCHAR(50) NOT NULL DEFAULT 'normal',
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    planned_delivery_date TIMESTAMPTZ,
    actual_delivery_date TIMESTAMPTZ,
    total_cost NUMERIC(14,2),
    created_by_user_id INT REFERENCES users(id) ON DELETE SET NULL,
    notes TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS order_status_history (
    id SERIAL PRIMARY KEY,
    order_id INT NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    old_status VARCHAR(50) NOT NULL DEFAULT '',
    new_status VARCHAR(50) NOT NULL DEFAULT '',
    comment TEXT NOT NULL DEFAULT '',
    changed_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    changed_by_user_id INT REFERENCES users(id) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS decision_records (
    id SERIAL PRIMARY KEY,
    order_id INT NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    selected_vehicle_id INT REFERENCES vehicles(id) ON DELETE SET NULL,
    calculated_cost NUMERIC(14,2) NOT NULL DEFAULT 0,
    estimated_time_hours NUMERIC(10,2) NOT NULL DEFAULT 0,
    reliability_score NUMERIC(6,4) NOT NULL DEFAULT 0,
    risk_coefficient NUMERIC(6,4) NOT NULL DEFAULT 1,
    weather_condition VARCHAR(50) NOT NULL DEFAULT 'normal',
    traffic_condition VARCHAR(50) NOT NULL DEFAULT 'normal',
    justification TEXT NOT NULL DEFAULT '',
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    created_by_user_id INT REFERENCES users(id) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS risk_settings (
    id SERIAL PRIMARY KEY,
    setting_key VARCHAR(100) NOT NULL UNIQUE,
    value NUMERIC(10,4) NOT NULL DEFAULT 1,
    description VARCHAR(300) NOT NULL DEFAULT '',
    category VARCHAR(100) NOT NULL DEFAULT ''
);

-- Индексы
CREATE INDEX IF NOT EXISTS idx_orders_status      ON orders(status);
CREATE INDEX IF NOT EXISTS idx_orders_client_id   ON orders(client_id);
CREATE INDEX IF NOT EXISTS idx_orders_created_at  ON orders(created_at DESC);
CREATE INDEX IF NOT EXISTS idx_vehicles_status    ON vehicles(status);
CREATE INDEX IF NOT EXISTS idx_history_order_id   ON order_status_history(order_id);
CREATE INDEX IF NOT EXISTS idx_decisions_order_id ON decision_records(order_id);


-- ============================================================
-- КОЭФФИЦИЕНТЫ РИСКОВ
-- ============================================================

INSERT INTO risk_settings (setting_key, value, description, category) VALUES
('weather_normal',       1.00, 'Нормальные условия',           'weather'),
('weather_rain',         1.15, 'Дождь',                        'weather'),
('weather_snow',         1.35, 'Снег / гололёд',               'weather'),
('weather_fog',          1.20, 'Туман',                        'weather'),
('traffic_low',          1.00, 'Свободные дороги',             'traffic'),
('traffic_medium',       1.15, 'Средняя загруженность',        'traffic'),
('traffic_heavy',        1.30, 'Высокая загруженность дорог',  'traffic'),
('urgency_normal',       1.00, 'Обычный приоритет',            'urgency'),
('urgency_high',         1.20, 'Высокий приоритет',            'urgency'),
('urgency_urgent',       1.40, 'Срочная доставка',             'urgency'),
('fuel_price_per_liter', 65.0, 'Цена топлива (руб/л)',         'fuel'),
('idle_cost_per_hour',  500.0, 'Стоимость простоя (руб/ч)',    'fuel')
ON CONFLICT (setting_key) DO NOTHING;


-- ============================================================
-- ПОЛЬЗОВАТЕЛИ  (пароль = plain text)
-- ============================================================

INSERT INTO users (username, password_hash, full_name, role) VALUES
('admin',    'admin',    'Администратор системы',      'admin'),
('ivanov',   'pass123',  'Иванов Сергей Петрович',     'logist'),
('petrova',  'pass123',  'Петрова Анна Владимировна',  'logist'),
('sidorov',  'pass123',  'Сидоров Дмитрий Игоревич',   'logist')
ON CONFLICT (username) DO NOTHING;


-- ============================================================
-- КЛИЕНТЫ
-- ============================================================

INSERT INTO clients (name, contact_person, phone, email, address, inn) VALUES
('ООО «СтройМаш»',          'Козлов Андрей Николаевич',   '+7 (495) 123-45-67', 'info@stroymash.ru',      'г. Москва, ул. Промышленная, д. 12',        '7701234567'),
('АО «МегаТорг»',           'Лебедева Ирина Сергеевна',   '+7 (812) 987-65-43', 'office@megатorg.ru',     'г. Санкт-Петербург, пр. Невский, д. 88',    '7801234568'),
('ИП Смирнов В.А.',         'Смирнов Василий Алексеевич', '+7 (383) 555-11-22', 'smirnov@mail.ru',        'г. Новосибирск, ул. Ленина, д. 5, оф. 3',  '540112345678'),
('ООО «АгроПром»',          'Фёдорова Наталья Юрьевна',   '+7 (863) 444-77-88', 'agroprom@yandex.ru',     'г. Ростов-на-Дону, ул. Садовая, д. 34',     '6101234569'),
('ЗАО «ХимТех»',            'Морозов Игорь Владимирович', '+7 (343) 321-00-11', 'himtech@himtech.ru',      'г. Екатеринбург, ул. Малышева, д. 101',     '6601234570'),
('ООО «ЛесПром»',           'Новикова Светлана Борисовна','+7 (3952) 66-33-44', 'lesprom@lesprom.ru',     'г. Иркутск, ул. Байкальская, д. 7',         '3801234571'),
('ПАО «ЭнергоСбыт»',        'Волков Константин Иванович', '+7 (846) 777-22-33', 'energo@energosbyt.ru',   'г. Самара, ул. Молодогвардейская, д. 210',  '6301234572'),
('ООО «МедТехника»',        'Соколова Елена Дмитриевна',  '+7 (351) 888-55-66', 'med@medteh.ru',          'г. Челябинск, ул. Кирова, д. 159',          '7401234573'),
('ИП Захаров Р.О.',         'Захаров Роман Олегович',     '+7 (831) 222-99-00', 'zakharov@bk.ru',         'г. Нижний Новгород, ул. Горького, д. 44',   '520112345679'),
('ООО «АвтоЗапчасть»',      'Павлова Марина Александровна','+7 (391) 333-66-77','avtozap@avtozap.ru',     'г. Красноярск, ул. Мира, д. 93',            '2401234574');


-- ============================================================
-- ВОДИТЕЛИ
-- ============================================================

INSERT INTO drivers (full_name, license_number, phone, status, hired_at) VALUES
('Громов Алексей Петрович',      'AB 123456', '+7 (916) 111-22-33', 'available', '2021-03-15'),
('Тихонов Владимир Сергеевич',   'CD 234567', '+7 (916) 222-33-44', 'available', '2020-07-01'),
('Орлов Николай Иванович',       'EF 345678', '+7 (916) 333-44-55', 'on_route',  '2019-11-20'),
('Беляев Дмитрий Андреевич',     'GH 456789', '+7 (916) 444-55-66', 'available', '2022-01-10'),
('Крылов Евгений Михайлович',    'IJ 567890', '+7 (916) 555-66-77', 'available', '2021-09-05'),
('Зайцев Артём Олегович',        'KL 678901', '+7 (916) 666-77-88', 'on_route',  '2020-04-18'),
('Соловьёв Павел Викторович',    'MN 789012', '+7 (916) 777-88-99', 'vacation',  '2018-06-30'),
('Медведев Сергей Николаевич',   'OP 890123', '+7 (916) 888-99-00', 'available', '2023-02-14');


-- ============================================================
-- ТРАНСПОРТНЫЕ СРЕДСТВА
-- ============================================================

INSERT INTO vehicles (license_plate, model, type, load_capacity_ton, fuel_consumption_per100_km, tariff_per_km, status, last_maintenance_date, driver_id) VALUES
('А123БВ 77', 'КАМАЗ 5490',          'truck',        20.0, 28.0, 42.0, 'available',   '2026-01-15', 1),
('В456ГД 77', 'МАЗ 6430',            'truck',        25.0, 32.0, 48.0, 'on_route',    '2025-11-20', 3),
('Е789ЖЗ 78', 'Volvo FH',            'truck',        22.0, 26.0, 55.0, 'available',   '2026-02-10', 2),
('И012КЛ 66', 'Mercedes Actros',     'truck',        18.0, 24.0, 58.0, 'available',   '2026-03-01', 4),
('М345НО 54', 'ГАЗель Next',         'van',           1.5,  9.5, 22.0, 'available',   '2026-01-28', 5),
('П678РС 61', 'Ford Transit',        'van',           2.0, 10.0, 24.0, 'on_route',    '2025-12-05', 6),
('Т901УФ 74', 'КАМАЗ 5308',          'refrigerator', 10.0, 30.0, 50.0, 'available',   '2026-02-20', NULL),
('Х234ЦЧ 24', 'Scania R500',         'truck',        24.0, 29.0, 60.0, 'maintenance', '2025-09-10', NULL),
('Ш567ЩЪ 38', 'MAN TGX',            'truck',        21.0, 27.0, 52.0, 'available',   '2026-03-15', 8),
('Ы890ЭЮ 42', 'КАМАЗ-Рефрижератор', 'refrigerator', 12.0, 33.0, 53.0, 'available',   '2026-01-05', NULL);


-- ============================================================
-- СКЛАДЫ
-- ============================================================

INSERT INTO warehouses (name, address, city, capacity_m3, occupied_m3, contact_phone) VALUES
('Склад №1 Центральный',   'ул. Складская, д. 1',         'Москва',           5000.0, 3200.0, '+7 (495) 100-10-01'),
('Склад №2 Северный',      'ул. Промышленная, д. 44',     'Москва',           3000.0, 1800.0, '+7 (495) 100-10-02'),
('Склад СПб',              'пр. Обуховской Обороны, д. 7','Санкт-Петербург',  4000.0, 2500.0, '+7 (812) 200-20-01'),
('Склад Екатеринбург',     'ул. Цеховая, д. 18',          'Екатеринбург',     2500.0,  900.0, '+7 (343) 300-30-01'),
('Склад Новосибирск',      'ул. Логистическая, д. 3',     'Новосибирск',      3500.0, 2100.0, '+7 (383) 400-40-01'),
('Склад Ростов',           'ул. Портовая, д. 22',         'Ростов-на-Дону',   2000.0,  750.0, '+7 (863) 500-50-01'),
('Склад Самара',           'ул. Заводская, д. 9',         'Самара',           1800.0,  600.0, '+7 (846) 600-60-01');


-- ============================================================
-- ЗАЯВКИ
-- ============================================================

INSERT INTO orders (order_number, client_id, vehicle_id, origin_warehouse_id, destination_address, cargo_weight_ton, cargo_volume_m3, cargo_description, distance_km, status, priority, created_at, planned_delivery_date, actual_delivery_date, total_cost, created_by_user_id, notes) VALUES

-- Завершённые
('ORD-20260301-0001', 1, 1, 1, 'г. Екатеринбург, ул. Малышева, д. 101',  18.0, 60.0, 'Строительные конструкции',  1800.0, 'completed', 'normal', '2026-03-01 08:00', '2026-03-03 18:00', '2026-03-03 16:30', 112400.00, 2, 'Доставлено без замечаний'),
('ORD-20260302-0001', 2, 3, 3, 'г. Москва, ул. Тверская, д. 15',          5.0, 20.0, 'Электроника',                700.0, 'completed', 'high',   '2026-03-02 09:00', '2026-03-03 12:00', '2026-03-03 11:45',  52500.00, 2, ''),
('ORD-20260305-0001', 3, 5, 5, 'г. Новосибирск, ул. Ленина, д. 5',         1.2,  4.0, 'Канцелярские товары',        15.0, 'completed', 'low',    '2026-03-05 10:00', '2026-03-05 14:00', '2026-03-05 13:20',   4800.00, 3, ''),
('ORD-20260310-0001', 4, 7, 6, 'г. Краснодар, ул. Красная, д. 55',        9.5, 35.0, 'Продукты питания (заморозка)',850.0, 'completed', 'urgent', '2026-03-10 06:00', '2026-03-11 10:00', '2026-03-11 09:15',  68000.00, 2, 'Срочная доставка, температурный режим -18°C'),
('ORD-20260315-0001', 5, 9, 4, 'г. Пермь, ул. Ленина, д. 78',            20.0, 70.0, 'Химическое сырьё',          350.0, 'completed', 'normal', '2026-03-15 07:00', '2026-03-16 15:00', '2026-03-16 14:00',  28700.00, 3, 'Опасный груз класс 3'),
('ORD-20260318-0001', 6, 1, 2, 'г. Воронеж, ул. Плехановская, д. 10',    15.0, 55.0, 'Пиломатериалы',             520.0, 'completed', 'normal', '2026-03-18 08:00', '2026-03-19 20:00', '2026-03-19 19:30',  38400.00, 2, ''),
('ORD-20260320-0001', 7, 4, 1, 'г. Самара, ул. Молодогвардейская, д. 210',16.0, 58.0, 'Промышленное оборудование', 1000.0,'completed', 'high',   '2026-03-20 09:00', '2026-03-22 12:00', '2026-03-22 11:00',  82000.00, 2, 'Хрупкий груз, осторожно'),

-- В пути
('ORD-20260401-0001', 8, 2, 3, 'г. Москва, ул. Профсоюзная, д. 33',       4.0, 15.0, 'Медицинское оборудование',  700.0, 'in_progress','high',  '2026-04-01 07:00', '2026-04-02 14:00', NULL,                 NULL, 2, 'Хрупкий груз'),
('ORD-20260402-0001', 9, 6, 5, 'г. Томск, ул. Советская, д. 77',           1.8,  6.0, 'Запчасти для станков',      280.0, 'in_progress','normal','2026-04-02 09:00', '2026-04-03 18:00', NULL,                 NULL, 3, ''),

-- Запланированные
('ORD-20260405-0001', 1, 9, 1, 'г. Тула, ул. Советская, д. 14',           19.0, 65.0, 'Металлопрокат',             180.0, 'planned',   'normal', '2026-04-05 10:00', '2026-04-06 16:00', NULL,                 NULL, 2, ''),
('ORD-20260405-0002', 3, 7, 5, 'г. Барнаул, ул. Ленина, д. 3',            10.0, 38.0, 'Молочная продукция',        230.0, 'planned',   'urgent', '2026-04-05 11:00', '2026-04-06 08:00', NULL,                 NULL, 3, 'Температурный режим +4°C'),
('ORD-20260405-0003', 5, 4, 4, 'г. Тюмень, ул. Республики, д. 52',        17.0, 60.0, 'Лабораторные реактивы',     320.0, 'planned',   'high',   '2026-04-05 12:00', '2026-04-07 10:00', NULL,                 NULL, 2, 'Опасный груз'),

-- Новые (ещё не обработаны DSS)
('ORD-20260406-0001', 2, NULL, 3, 'г. Казань, ул. Баумана, д. 9',          8.0, 28.0, 'Текстиль',                  820.0, 'new',       'normal', '2026-04-06 08:00', '2026-04-08 18:00', NULL,                 NULL, 2, ''),
('ORD-20260406-0002', 4, NULL, 6, 'г. Волгоград, пр. Ленина, д. 100',     22.0, 75.0, 'Зерно',                     400.0, 'new',       'normal', '2026-04-06 09:00', '2026-04-08 12:00', NULL,                 NULL, 3, 'Навалочный груз'),
('ORD-20260406-0003', 6, NULL, 2, 'г. Архангельск, ул. Воскресенская, д. 3',14.0,50.0,'Доски обрезные',           1200.0, 'new',       'low',    '2026-04-06 10:00', '2026-04-10 16:00', NULL,                 NULL, 2, ''),
('ORD-20260406-0004', 10,NULL, 4, 'г. Уфа, ул. Ленина, д. 28',             6.0, 22.0, 'Автозапчасти',              550.0, 'new',       'high',   '2026-04-06 11:00', '2026-04-07 20:00', NULL,                 NULL, 3, 'Срочно нужны на производство'),

-- Отменённые
('ORD-20260325-0001', 9, NULL, 5, 'г. Омск, ул. Ленина, д. 1',             3.0, 10.0, 'Бытовая техника',           650.0, 'cancelled', 'normal', '2026-03-25 09:00', '2026-03-27 18:00', NULL,                 NULL, 2, 'Клиент отказался от заказа');


-- ============================================================
-- ИСТОРИЯ СТАТУСОВ
-- ============================================================

INSERT INTO order_status_history (order_id, old_status, new_status, comment, changed_at, changed_by_user_id) VALUES
(1,  'new',         'planned',     'ТС назначено, маршрут согласован',    '2026-03-01 10:00', 2),
(1,  'planned',     'in_progress', 'Водитель выехал со склада',           '2026-03-01 14:00', 2),
(1,  'in_progress', 'completed',   'Груз доставлен, документы подписаны', '2026-03-03 16:30', 2),
(2,  'new',         'planned',     'Срочная заявка, ТС выделено',         '2026-03-02 09:30', 2),
(2,  'planned',     'in_progress', 'Выезд',                               '2026-03-02 11:00', 2),
(2,  'in_progress', 'completed',   'Доставлено',                          '2026-03-03 11:45', 2),
(4,  'new',         'planned',     'Срочно! ТС-рефрижератор назначен',    '2026-03-10 06:30', 2),
(4,  'planned',     'in_progress', 'Выезд',                               '2026-03-10 08:00', 2),
(4,  'in_progress', 'completed',   'Доставлено в срок',                   '2026-03-11 09:15', 2),
(8,  'new',         'planned',     'ТС назначено',                        '2026-04-01 08:00', 2),
(8,  'planned',     'in_progress', 'Водитель выехал',                     '2026-04-01 10:00', 2),
(9,  'new',         'planned',     'Согласовано',                         '2026-04-02 09:30', 3),
(9,  'planned',     'in_progress', 'В пути',                              '2026-04-02 11:00', 3),
(17, 'new',         'cancelled',   'Клиент позвонил и отменил заявку',    '2026-03-25 15:00', 2);


-- ============================================================
-- РЕШЕНИЯ DSS
-- ============================================================

INSERT INTO decision_records (order_id, selected_vehicle_id, calculated_cost, estimated_time_hours, reliability_score, risk_coefficient, weather_condition, traffic_condition, justification, created_at, created_by_user_id) VALUES
(1, 1, 112400.00, 22.5, 0.8720, 1.150, 'rain',   'medium', 'КАМАЗ 5490 (А123БВ 77): грузоподъёмность 20т, расчётная стоимость 112400 руб., время в пути ~22.5 ч., уровень риска: Средний (погода: rain, трафик: medium).', '2026-03-01 09:00', 2),
(2, 3, 52500.00,   9.2, 0.9100, 1.000, 'normal', 'low',    'Volvo FH (Е789ЖЗ 78): грузоподъёмность 22т, расчётная стоимость 52500 руб., время в пути ~9.2 ч., уровень риска: Низкий (погода: normal, трафик: low).',    '2026-03-02 09:15', 2),
(4, 7, 68000.00,  11.3, 0.7800, 1.400, 'snow',   'heavy',  'КАМАЗ 5308-Рефрижератор (Т901УФ 74): грузоподъёмность 10т, расчётная стоимость 68000 руб., время в пути ~11.3 ч., уровень риска: Высокий (погода: snow, трафик: heavy).', '2026-03-10 06:15', 2),
(8, 2, 58100.00,   9.8, 0.8500, 1.200, 'normal', 'medium', 'МАЗ 6430 (В456ГД 77): грузоподъёмность 25т, расчётная стоимость 58100 руб., время в пути ~9.8 ч., уровень риска: Средний (погода: normal, трафик: medium).', '2026-04-01 07:30', 2);
