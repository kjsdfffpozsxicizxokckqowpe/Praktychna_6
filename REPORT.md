# Практична робота №6

## Тема

Поліморфізм, віртуальні методи, `virtual` та `override`.

## Виконано

Створено ієрархію фігур: абстрактний клас `Shape` і похідні класи `Circle`, `Rectangle`, `Triangle`, `Square`. Базовий клас містить властивості `Name`, `Color`, віртуальні методи `CalculateArea()` і `CalculatePerimeter()`, а також абстрактний метод `GetDescription()`.

Реалізовано інтерфейси `IResizable`, `IDrawable`, `IPrintable`. Фігури змінюють розмір, імітують малювання в консолі та повертають друковану інформацію через інтерфейс.

У `Student` додано `List<Shape>`, а в `StudentGroup` реалізовано `GetTotalAreaOfAllShapes()`, `DrawAllShapes()`, `ResizeAllShapes(double factor)`, поліморфний вивід і демонстрацію динамічного зв'язування через `List<Shape>`.

Індивідуальний варіант 2 виконано через ієрархію платежів `Payment`, `CardPayment`, `CashPayment`, `CryptoPayment`.

## Висновки

Поліморфізм дозволяє працювати з різними об'єктами через спільний базовий тип або інтерфейс. У програмі список `List<Shape>` містить різні фігури, але виклик `CalculateArea()`, `CalculatePerimeter()` і `GetDescription()` автоматично переходить до реалізації конкретного класу.

Абстрактний клас використано для спільного стану і частини поведінки фігур. Інтерфейси використано для окремих можливостей: зміна розміру, малювання і друк.

## Git

Репозиторій: https://github.com/kjsdfffpozsxicizxokckqowpe/Praktychna_6

За методичкою створено гілки `develop`, `feature/polymorphism-base`, `feature/shape-hierarchy`, `feature/interfaces`, `feature/student-shapes-integration`, `feature/group-polymorphism`, `feature/menu-polymorphism`, `feature/variant-2`, `refactor/polymorphism-cleanup` і тег `v6.0`.

Для перевірки історії:

```bash
git log --oneline --graph --all
```
