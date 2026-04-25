# Инструкция по настройке проекта

## 1. Создание префаба PlayerShip
1. Создайте новый GameObject в сцене
2. Назовите его "PlayerShip"
3. Добавьте компоненты:
   - SpriteRenderer (для визуализации)
   - CircleCollider2D (для коллизий)
   - Rigidbody2D (физика)
     - Body Type: Dynamic
     - Gravity Scale: 0
     - Linear Drag: 1
   - PlayerShip.cs (из Assets/Scripts/Player/)
   - PlayerController.cs (из Assets/Scripts/Player/)
   - PlayerStats.cs (из Assets/Scripts/Player/)
   - ModuleManager.cs (из Assets/Scripts/Player/)
4. Перетащите в папку Assets/Prefabs/Player/

## 2. Настройка Canvas
1. Создайте Canvas (GameObject > UI > Canvas)
2. Настройки Canvas:
   - Render Mode: Screen Space - Overlay
   - Pixel Perfect: ✓
3. Добавьте Canvas Scaler:
   - UI Scale Mode: Scale With Screen Size
   - Reference Resolution: 1920 x 1080
   - Screen Match Mode: 0.5
4. Добавьте Graphic Raycaster

## 3. Создание UI элементов
1. Внутри Canvas создайте:
   - HealthBar (Slider)
   - ShieldBar (Slider)
   - EnergyBar (Slider)
   - LevelText (TextMeshPro)
   - ScoreText (TextMeshPro)
   - ModuleButtons (панель с 4 кнопками)
   - CombatLog (ScrollView с TextMeshPro)
   - MiniMap (RawImage)
   - PauseButton (Button)

## 4. Настройка камеры
1. Выберите Main Camera
2. Projection: Orthographic
3. Size: 5
4. Background Color: черный (#000000)

## 5. Настройка Input System
1. Откройте Window > Package Manager
2. Установите Input System Package
3. Создайте Input Actions Asset:
   - Player/Move (Vector2)
   - Player/Fire (Button)
   - Player/Module1-4 (Buttons)
   - UI/Pause (Button)

## 6. Создание GameManager
1. Создайте пустой GameObject "GameManager"
2. Добавьте компоненты:
   - GameManager.cs
   - WaveManager.cs
   - CombatManager.cs
   - EventManager.cs
3. Настройте ссылки в инспекторе

## 7. Тестирование
1. Добавьте PlayerShip префаб в сцену
2. Нажмите Play
3. Проверьте:
   - Управление кораблем (WASD/Стрелки)
   - Стрельбу (ЛКМ/Пробел)
   - UI обновление
   - Систему модулей (1-4)

## 8. Создание врагов
1. Создайте префабы для каждого типа врага
2. Настройте EnemySpawner
3. Добавьте WaveManager в GameManager

## 9. Визуальные эффекты
1. Создайте Particle Systems для:
   - Взрывов
   - Попаданий
   - Щитов
   - Двигателей
2. Настройте VisualEffects компонент

## 10. Звуки
1. Добавьте AudioSource компоненты
2. Настройте звуки выстрелов, взрывов, двигателей