# Лабораторна робота №17. Патерн Adapter

**Мета:** зробити сумісними класи з різними інтерфейсами.

Сцена: `Assets/Lab17_Adapter/Scenes/Lab17_Adapter.unity`. Гравець (капсула) рухається через `IInputController`.

## Що реалізовано
- `InputAdapters.cs` — `IInputController` (Target), `OldInputSystem` (Adaptee з методами `Is…Pressed`), `OldInputAdapter`, друге джерело `ArrowKeysInput`. `PlayerMover` перемикає джерело вводу (WASD / стрілки) без змін у логіці руху.
- `AudioAdapters.cs` — `IAudioPlayer`, `LegacySoundSystem` + `AudioAdapter` (приклад методички), **самостійна робота:** `FmodAdapter` для іншого аудіо-API та `UnityAudioAdapter` для `AudioSource`.
- `Lab17AudioDemo` — клієнт працює лише з `IAudioPlayer`; кнопки змінюють систему звуку.

## Примітка
Проєкт створено без пакета Input System, тому адаптер «старий вхід → новий інтерфейс» показано на власному інтерфейсі `IInputController`. Адаптер для пакета Input System пишеться аналогічно.

## Відмінності
- **Adapter** змінює інтерфейс існуючого класу; **Decorator** зберігає інтерфейс і додає поведінку; **Facade** спрощує роботу з групою класів.

## Як відкрити
Відкрити теку проєкту в Unity Hub (**Unity 6.3 LTS, 6000.3.29f1**), відкрити сцену з теки `Assets/Lab17_Adapter/Scenes` і натиснути **Play**.
