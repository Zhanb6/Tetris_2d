# Tetris

> Tetris is a tile-matching video game created by Russian software engineer Alexey Pajitnov in 1984. In Tetris, players complete lines by moving differently shaped pieces (tetrominoes), which descend onto the playing field. The completed lines disappear and grant the player points, and the player can proceed to fill the vacated spaces. The game ends when the playing field is filled. The longer the player can delay this inevitable outcome, the higher their score will be.

- **Topics**: Game Logic, Tilemaps, Grids, Physics 2D, Animation, Audio Systems

---

## 📋 Описание проекта

Полнофункциональный прототип Тетриса, реализованный в Unity с использованием современных игровых систем и механик. Проект демонстрирует полный игровой цикл от главного меню до экрана окончания игры с интегрированными системами физики, анимации, аудио и UI.

## 🎮 Основные возможности

### Геймплей
- ✅ Классические правила Тетриса с 7 типами тетромино
- ✅ **Множество игровых режимов:**
  - **Endless** - бесконечный режим (классический)
  - **Target Level** - достигни определенного уровня и победи! (5, 10, 15, 20)
  - **Line Clear** - очисти заданное количество линий (25, 50, 100)
  - **Time Attack** - набери максимум очков за ограниченное время (2, 3, 5 минут)
- ✅ Система очистки линий (1-4 линии за раз)
- ✅ Прогрессивная система уровней (скорость увеличивается каждые 10 линий)
- ✅ Ghost piece (предпросмотр позиции падения)
- ✅ Next piece display (следующая фигура)
- ✅ Система паузы с меню
- ✅ High Score система с сохранением
- ✅ Экран победы при достижении цели

### Управление
- **A/D** или **←/→** - Движение влево/вправо
- **S** или **↓** - Мягкое падение (soft drop)
- **Пробел** - Жесткое падение (hard drop)
- **Q** - Поворот против часовой стрелки
- **E** - Поворот по часовой стрелке
- **ESC** или кнопка **Pause** - Пауза

### Визуальные эффекты
- ✅ Particle system при очистке линий (физические частицы с Rigidbody2D)
- ✅ Camera shake эффекты (разная интенсивность для 1-4 линий)
- ✅ Game Over визуальные эффекты (fade + flash)
- ✅ Mecanim анимации для очистки линий
- ✅ Цветные тайлы для каждого типа тетромино

### Аудио система
- ✅ Фоновая музыка (4 трека с возможностью переключения)
- ✅ Звуковые эффекты: движение, поворот, падение, очистка линий, game over
- ✅ Управление громкостью в меню настроек

### UI система
- ✅ Главное меню с настройками
- ✅ In-game HUD (Score, Lines, Level, High Score, Next Piece)
- ✅ Меню паузы (Resume, Main Menu)
- ✅ Game Over экран с результатами и индикатором нового рекорда

### Физика
- ✅ Unity Physics 2D система
- ✅ Kinematic Rigidbody2D для границ игрового поля
- ✅ Dynamic Rigidbody2D для частиц эффектов
- ✅ Collision detection для физических взаимодействий

## 🏗️ Архитектура проекта

### Структура скриптов (19 total)

#### Основной геймплей
- **Board.cs** - Управление игровым полем, проверка позиций, очистка линий
- **Piece.cs** - Логика падающей фигуры, управление, таймеры
- **Tetromino.cs** - Данные тетромино (форма, цвет)
- **Data.cs** - Структуры данных
- **Ghost.cs** - Призрачная фигура предпросмотра
- **NextPieceDisplay.cs** - Отображение следующей фигуры

#### Управляющие системы (Managers)
- **ScoreManager.cs** - Подсчет очков, линий, уровней, рекорды
- **AudioManager.cs** - Управление музыкой и звуковыми эффектами
- **EffectsManager.cs** - Визуальные эффекты и анимации
- **GameOverManager.cs** - Экран окончания игры (поражение)
- **VictoryManager.cs** - Экран победы (достижение цели) ⭐
- **GameModeManager.cs** - Управление игровыми режимами и условиями победы ⭐
- **GameUI.cs** - Управление игровым UI (пауза, возобновление)
- **MainMenu.cs** - Главное меню, навигация и выбор режимов ⭐

#### Эффекты
- **ParticleBlock.cs** - Физические частицы при очистке линий
- **CameraShake.cs** - Эффект тряски камеры
- **GameOverEffect.cs** - Визуальные эффекты окончания игры
- **BoardBoundary.cs** - Физические границы поля (Kinematic)

## 🎯 Соответствие академическим требованиям

### ✅ Обязательные элементы Unity
- [x] GameObjects и Components
- [x] Camera с эффектами (Camera Shake)
- [x] Материалы и Текстуры (Tiles, Sprites)
- [x] Physics System (2D Rigidbody, Colliders)
- [x] C# Scripting (19 скриптов, ~2000+ строк кода)
- [x] Mecanim Animation System
- [x] Audio система (музыка + SFX)
- [x] GUI / UI (меню, HUD, экраны)

### ✅ Геймплей и дизайн
- [x] Четкая цель игрока (набрать максимум очков / достичь цели в режиме)
- [x] Условия поражения (Game Over)
- [x] Условия победы (Victory в целевых режимах) ⭐
- [x] Система прогрессии (очки/линии/уровни)
- [x] 5+ взаимодействующих механик
- [x] Визуальная, аудио и UI обратная связь

### ✅ Физика и взаимодействия
- [x] Static объекты (границы поля)
- [x] Dynamic объекты (частицы)
- [x] Kinematic объекты (BoardBoundary)
- [x] Physics-based interactions

## 🚀 Установка и запуск

1. Откройте проект в Unity 2020.3 LTS или выше
2. Откройте сцену `Assets/Scenes/MainMenu.unity`
3. Нажмите Play

### Настройка для билда
1. File → Build Settings
2. Добавьте сцены:
   - MainMenu (index 0)
   - Tetris (index 1)
3. Выберите платформу (PC, Mac, WebGL)
4. Нажмите Build

## 📊 Статистика проекта

- **Скриптов:** 19
- **Строк кода:** ~2000+
- **Сцен:** 2 (MainMenu, Tetris)
- **Префабов:** 2 (Blocks, ParticleBlock)
- **Аудио:** 4 музыкальных трека + 5 звуковых эффектов
- **Спрайтов:** 9 tile assets
- **Игровых режимов:** 4 (Endless, Target Level, Line Clear, Time Attack)

## 🔧 Технические детали

### Система очков
- 1 линия: 100 × уровень
- 2 линии: 300 × уровень
- 3 линии: 500 × уровень  
- 4 линии: 800 × уровень

### Прогрессия
- Уровень увеличивается каждые 10 линий
- Скорость падения адаптируется под уровень
- High Score сохраняется через PlayerPrefs

### Игровые режимы ⭐

#### 1. Endless Mode (Бесконечный режим)
- Классический Tetris без ограничений
- Цель: набрать максимум очков
- Поражение: поле заполнено

#### 2. Target Level Mode (Целевой уровень)
- Цель: достичь определенного уровня (5, 10, 15, 20)
- При достижении цели — экран победы
- Можно продолжить играть в Endless режиме
- Усложнение: скорость увеличивается с каждым уровнем

#### 3. Line Clear Mode (Очистка линий)
- Цель: очистить определенное количество линий (25, 50, 100)
- Счетчик прогресса показывает текущий прогресс
- Победа при достижении цели

#### 4. Time Attack Mode (Режим на время)
- Цель: набрать максимум очков за ограниченное время (2, 3, 5 минут)
- Обратный отсчет времени
- Победа: выживание до конца времени
- Поражение: поле заполнено или время вышло

## 📝 Важные замечания

### После импорта проекта в Unity:

1. **Назначьте компоненты:**
   - Main Camera → добавьте CameraShake.cs
   - Board GameObject → добавьте BoardBoundary.cs
   - Canvas → добавьте GameModeManager.cs
   - Canvas → добавьте VictoryManager.cs
   
2. **Проверьте ссылки в Inspector:**
   - GameUI.pausePanel → PausePanel GameObject
   - ScoreManager → все UI Text элементы
   - AudioManager → AudioSource компоненты и AudioClip'ы
   - EffectsManager → ParticleBlockPrefab и Animator'ы
   - GameModeManager → modeText, goalText, victoryPanel
   - VictoryManager → victoryPanel, scoreText, linesText, levelText

3. **Для GameOverEffect:**
   - Создайте UI Image для fade эффекта
   - Назначьте в GameOverEffect.fadeImage

4. **Для игровых режимов (Main Menu):**
   - Создайте кнопки выбора режимов:
     - Target Level 5/10/15/20
     - Line Clear 25/50/100
     - Time Attack 2/3/5 минут
   - Привяжите методы MainMenu.cs (PlayTargetLevel5, PlayLineClear25, и т.д.)
   - Или создайте универсальную систему с инпутами для кастомных целей

## 🎓 Образовательная ценность

Проект демонстрирует:
- Управление состоянием игры (несколько игровых режимов) ⭐
- Работу с Unity Physics 2D (Static, Dynamic, Kinematic)
- UI систему и навигацию между сценами
- Паттерны проектирования (Singleton)
- Аудио систему Unity
- Mecanim Animation System
- Particle System с физикой
- Сохранение данных (PlayerPrefs) для передачи между сценами ⭐
- Модульную архитектуру кода
- Условия победы и поражения ⭐
- Расширяемую систему игровых режимов ⭐

## 📄 Лицензия

Учебный проект. Свободен для использования в образовательных целях.

---

**Version:** 1.0  
**Unity Version:** 2020.3 LTS+  
**Platform:** PC / Mac / WebGL

🎮 **Приятной игры!**
