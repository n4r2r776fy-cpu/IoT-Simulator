# Система «Розумний будинок» (IoT Simulator)

[cite_start]Цей проєкт є симулятором системи "Розумний будинок", розробленим мовою C#[cite: 38]. [cite_start]Він демонструє застосування принципів об'єктноорієнтованого програмування (ООП), SOLID та класичних патернів проєктування[cite: 40]. 

Проєкт розділено на три основні модулі: `Domain` (бізнес-логіка), `App` (виконавчий модуль) та `Tests` (модульне тестування).


##  Архітектура та UML структура класів

Основна предметна область побудована навколо таких сутностей та компонентів:

* **`SmartHomeFacade`**: Фасад, що координує роботу `IDeviceManager`, `IRepository<ISensor>` та `IRepository<IController>`. Надає спрощений інтерфейс для управління всією системою.
* **`DeviceManager`**: Відповідає за управління екземплярами `IDevice`. Забезпечує групування пристроїв та виконання LINQ-запитів.
* [cite_start]**`Repository<T>`**: Узагальнений (generic) in-memory репозиторій для виконання базових CRUD-операцій[cite: 63].
* **`ControllerBase` / `MainController`**: Контролери, які реєструють сенсори та прилади, а також реагують на події зміни стану (`SensorValueChanged`).
* **`SensorBase` / `TemperatureSensor`**: Сенсори, що надають метод `ReadValue()` та генерують події `ValueChanged` при зміні показників.
```mermaid
classDiagram
    %% Interfaces
    class ISensor {
        <<interface>>
        +double Value
        +event ValueChanged
        +ReadValue() double
    }

    class IDevice {
        <<interface>>
        +string Id
        +bool IsOn
        +TurnOn()
        +TurnOff()
        +ExecuteCommand(string command)
    }

    class IController {
        <<interface>>
        +Update()
    }

    class IRepository~T~ {
        <<interface>>
        +Add(T item)
        +Remove(string id)
        +GetAll() IEnumerable~T~
    }

    %% Base Classes
    class SensorBase {
        <<abstract>>
        -double _currentValue
        +event ValueChanged
        #RaiseValueChanged(double newValue)
    }

    class DeviceBase {
        <<abstract>>
        +string Id
        +string Name
        +bool IsOn
    }

    %% Concrete Classes
    class TemperatureSensor {
        +ReadValue() double
    }

    class LightDevice {
        +Toggle()
    }

    class MainController {
        -List~ISensor~ _sensors
        -List~IDevice~ _devices
        +OnSensorChanged(object sender, double newValue)
    }

    %% Patterns: Decorator
    class DeviceDecorator {
        <<abstract>>
        #IDevice _decoratedDevice
    }

    class EnergySaverDecorator {
        +AutoShutdown()
    }

    %% Patterns: Facade & Repository
    class Repository~T~ {
        -List~T~ _items
    }

    class SmartHomeFacade {
        -IDeviceManager _deviceManager
        -IRepository~ISensor~ _sensors
        -IRepository~IController~ _controllers
        +StartSystem()
        +GetStatusReport()
    }

    %% State & DTO
    class SmartHomeStateDTO {
        +List~DeviceDTO~ Devices
        +List~SensorDTO~ Sensors
    }

    class StateSerializer {
        +Serialize(SmartHomeFacade facade)
        +Deserialize() SmartHomeStateDTO
    }

    %% Relationships
    ISensor <|.. SensorBase
    SensorBase <|-- TemperatureSensor
    
    IDevice <|.. DeviceBase
    DeviceBase <|-- LightDevice
    
    IDevice <|.. DeviceDecorator
    DeviceDecorator <|-- EnergySaverDecorator
    DeviceDecorator o-- IDevice : wraps
    
    IController <|.. MainController
    IRepository <|.. Repository
    
    SmartHomeFacade --> IRepository : uses
    SmartHomeFacade --> IController : coordinates
    
    MainController --> ISensor : observes
    MainController --> IDevice : controls
    
    StateSerializer ..> SmartHomeStateDTO : creates 
```

##  Застосовані патерни проєктування

[cite_start]У проєкті реалізовано наступні патерни[cite: 86, 89, 94]:

* [cite_start]**Facade (Фасад)**: `SmartHomeFacade` приховує складність підсистем та надає єдину точку входу для клієнтського коду[cite: 94].
* [cite_start]**Repository (Репозиторій)**: Клас `Repository<T>` абстрагує логіку зберігання колекцій об'єктів у пам'яті[cite: 63].
* [cite_start]**Decorator (Декоратор)**: Класи `DeviceDecorator` та `EnergySaverDecorator` (у шарі Domain) дозволяють динамічно розширювати функціонал пристроїв[cite: 94].
* **Observer (Спостерігач)**: Реалізовано через систему подій C# (events). [cite_start]Сенсори генерують подію `ValueChanged`, а контролери підписуються на неї та реагують на зміни[cite: 89].


##  Важливі технічні деталі (Notes)

* [cite_start]**Збереження стану (Persistence)**: Для збереження знімків стану пристроїв, сенсорів та контролерів використовується об'єкт `SmartHomeStateDTO` у проєкті `SmartHome.App`[cite: 101]. [cite_start]Дані серіалізуються у формат JSON[cite: 100].
* [cite_start]**Маппінг даних**: Клас `StateSerializer` забезпечує безпечне перетворення (маппінг) між доменними об'єктами та DTO[cite: 101, 102]. [cite_start]Це запобігає виникненню винятків під час читання поточних значень із працюючих (live) сенсорів та уникає проблем із циклічними посиланнями[cite: 100].


##  Інструкція із запуску (Getting Started)

### Передумови (Prerequisites)
Для запуску проєкту на вашому комп'ютері має бути встановлено:
* [cite_start].NET 7.0 SDK (або новіше)[cite: 36].
* Будь-яке середовище розробки (Visual Studio, VS Code, або Rider).

### 1. Клонування та збірка проєкту
Відкрийте термінал та перейдіть у папку, де бажаєте розмістити проєкт, після чого виконайте команди:

```bash
# Клонування репозиторію (якщо використовується Git)
git clone <url_вашого_репозиторію>
cd SmartHome_OOP

# Збірка всього рішення
dotnet build