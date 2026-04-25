# Инструкция по настройке в Unity Editor

## 1. Настройка сцены
1. Откройте сцену `Assets/Scenes/MainScene.unity`
2. Убедитесь, что есть:
   - Main Camera (ортографическая, Size: 5)
   - Directional Light
   - GameManager GameObject

## 2. Создание PlayerShip
1. Создайте новый GameObject (GameObject > Create Empty)
2. Назовите его "PlayerShip"
3. Добавьте компоненты:
   - SpriteRenderer
     - Sprite: создайте простой квадрат или импортируйте спрайт
     - Color: синий (#0000FF)
   - CircleCollider2D
     - Radius: 0.5
     - Is Trigger: ✓
   - Rigidbody2D
     - Body Type: Dynamic
     - Gravity Scale: 0
     - Linear Drag: 1
     - Angular Drag: 1
   - PlayerShip.cs (из Assets/Scripts/Player/)
4. Настройте PlayerShip:
   - Move Speed: 5
   - Rotation Speed: 180
   - Fire Rate: 0.5
   - Max Health: 100
   - Max Shield: 50
5. Создайте дочерний GameObject "FirePoint":
   - Position: (0, 0.8, 0)
   - Присвойте его в PlayerShip.FirePoint
6. Перетащите PlayerShip в папку `Assets/Prefabs/Player/`

## 3. Создание Projectile префаба
1. Создайте новый GameObject
2. Назовите его "Projectile"
3. Добавьте компоненты:
   - SpriteRenderer
     - Sprite: маленький круг
     - Color: желтый (#FFFF00)
   - CircleCollider2D
     - Radius: 0.2
     - Is Trigger: ✓
   - Projectile.cs (из Assets/Scripts/Player/)
   - TrailRenderer (опционально)
4. Настройте Projectile:
   - Speed: 10
   - Damage: 10
   - Lifetime: 3
5. Перетащите Projectile в папку `Assets/Prefabs/Projectiles/`
6. Присвойте Projectile префаб в PlayerShip.ProjectilePrefab

## 4. Создание Enemy префаба
1. Создайте новый GameObject
2. Назовите его "Enemy"
3. Добавьте компоненты:
   - SpriteRenderer
     - Sprite: квадрат или круг
     - Color: красный (#FF0000)
   - CircleCollider2D
     - Radius: 0.5
   - Enemy.cs (из Assets/Scripts/Enemies/)
4. Настройте Enemy:
   - Max Health: 30
   - Move Speed: 2
   - Score Value: 10
   - Damage: 5
   - Attack Cooldown: 1
5. Перетащите Enemy в папку `Assets/Prefabs/Enemies/`

## 5. Настройка EnemySpawner
1. Создайте новый GameObject "EnemySpawner"
2. Добавьте компонент EnemySpawner.cs
3. Настройте:
   - Enemy Prefab: перетащите Enemy префаб
   - Spawn Interval: 3
   - Max Enemies: 10
   - Spawn Radius: 8
   - Enemies Per Wave: 5
   - Wave Cooldown: 10

## 6. Создание Canvas и UI
1. Создайте Canvas (GameObject > UI > Canvas)
2. Настройки Canvas:
   - Render Mode: Screen Space - Overlay
   - Pixel Perfect: ✓
3. Добавьте Canvas Scaler:
   - UI Scale Mode: Scale With Screen Size
   - Reference Resolution: 1920 x 1080
   - Screen Match Mode: 0.5
4. Добавьте Graphic Raycaster

## 7. Создание UI элементов
### Health Bar:
1. Создайте Slider (GameObject > UI > Slider)
2. Назовите "HealthSlider"
3. Настройте:
   - Min Value: 0, Max Value: 1
   - Value: 1
   - Handle Slide Area: удалить
   - Background: темно-красный
   - Fill Area/Fill: зеленый
4. Добавьте TextMeshPro Text как дочерний:
   - Назовите "HealthText"
   - Text: "100/100"
   - Alignment: Center

### Shield Bar:
1. Скопируйте HealthSlider, назовите "ShieldSlider"
2. Настройте цвета:
   - Background: темно-синий
   - Fill: голубой
3. Текст: "50/50"

### Score Text:
1. Создайте TextMeshPro Text
2. Назовите "ScoreText"
3. Позиция: Top-Left
4. Text: "Score: 0"

### Wave Text:
1. Создайте TextMeshPro Text
2. Назовите "WaveText"
3. Позиция: Top-Center
4. Text: "Wave: 1"

## 8. Настройка UIManager
1. Создайте новый GameObject "UIManager"
2. Добавьте компонент UIManager.cs
3. Присвойте все UI элементы:
   - HealthSlider, HealthText, HealthFill
   - ShieldSlider, ShieldText, ShieldFill
   - ScoreText, WaveText, LevelText

## 9. Настройка GameManager
1. Выберите GameManager в сцене
2. Присвойте ссылки:
   - PlayerShip: перетащите PlayerShip
   - PauseMenu: создайте позже
   - GameOverMenu: создайте позже

## 10. Создание Pause Menu
1. Создайте Panel в Canvas
2. Назовите "PauseMenu"
3. Настройте:
   - Color: черный с прозрачностью 0.7
   - Добавьте дочерние элементы:
     - Text: "PAUSED"
     - Button "Resume"
     - Button "Restart"
     - Button "Quit"
4. Присвойте в GameManager.PauseMenu

## 11. Тестирование
1. Нажмите Play
2. Проверьте:
   - Управление: WASD/Стрелки
   - Стрельба: Пробел/ЛКМ
   - Пауза: Escape
   - UI обновление
   - Спавн врагов
   - Столкновения и урон

## 12. Дополнительные улучшения
1. Добавьте звуки:
   - Выстрелов
   - Взрывов
   - Фоновую музыку
2. Добавьте частицы:
   - Взрывы врагов
   - Эффекты двигателя
   - Попадания снарядов
3. Добавьте разные типы врагов
4. Добавьте систему волн
5. Добавьте боссов