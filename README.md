# SmartPackager 4.2.0

**SmartPackager — библиотека двоичной сериализации для .NET 10.** Она превращает объекты C# в компактные последовательности байтов и восстанавливает их на другом компьютере или после перезапуска игры.

При входе в игру клиенту нужен весь персонаж с именем, координатами и инвентарём. Во время движения часто достаточно одного вектора. SmartPackager умеет упаковать и то и другое прямо из ваших типов C#. Он сам разберёт поля, вложенные структуры и коллекции, поэтому для обычных моделей не придётся регистрировать типы или вручную писать код чтения и записи.

## От сетевого пакета до сохранения

- **Для частых обновлений** можно писать прямо в готовый буфер. В сетевом формате Fast три координаты `float` занимают 12 байт. Имена полей и описание схемы в пакет не попадают.
- **Для сохранений** есть отдельный формат Compatible. Он позволяет переименовать поле, добавить новое со значением по умолчанию или описать преобразование старых данных. Так новая версия игры сможет прочитать старое сохранение.
- **Для работы с файлами без классов приложения** подключите [SmartPackager.Documents](Docs/Documents.md). Расширение читает и редактирует те же файлы SPC4, сохраняя неизвестные поля, ссылки и циклы. Оно не требуется EMI.
- **Для нестандартных данных** можно изменить представление одного поля или задать собственный формат целого класса. Остальные части модели по-прежнему упаковываются автоматически.

SmartPackager находит используемые типы при сборке и заранее создаёт для них код расчёта размера, записи и чтения. Во время игры библиотеке не приходится искать поля через рефлексию. Один и тот же код приложения работает в JIT и NativeAOT.

В [тесте версии 4.0 с 257 персонажами](https://github.com/pnemyakin/SmartPackager/blob/v4.0.0/Docs/ReleaseMeasurements.md) менялись имена и содержимое инвентаря. После прогрева медианное время записи в готовый буфер составило **14,21 нс в JIT и 18,08 нс в NativeAOT** на игрока. В обоих режимах запись обошлась без выделений управляемой памяти.

[Руководство](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Using4.md) · [Формат Fast](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Format4.md) · [Сохранения](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Documents4.md) · [Замеры](https://github.com/pnemyakin/SmartPackager/blob/v4.0.0/Docs/ReleaseMeasurements.md)

## Как запустить примеры

Установите SDK .NET 10. Из исходников соберите пакеты командой `dotnet pack SmartPackager -c Release -o ./feed` и, если нужен файловый API, `dotnet pack SmartPackager.Documents -c Release -o ./feed`. В распакованном архиве папка `feed` уже есть. Выполните команды из каталога с этой папкой. Генератор входит в пакет `SmartPackager`.

```powershell
dotnet new console -f net10.0 -o PackDemo
dotnet add PackDemo/PackDemo.csproj package SmartPackager --version 4.2.0 --source ./feed
```

Для работы из исходников можно [собрать локальный пакет](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Using4.md#local-package) или [подключить проекты напрямую](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Using4.md#source-setup).

Каждый из трёх примеров ниже целиком заменяет `PackDemo/Program.cs`. Запускайте его командой `dotnet run -c Release --project PackDemo`.

## 1. Упаковать значение

```csharp
using System.Numerics;
using SmartPackager;

var position = new Vector3(1, -2, 3);

byte[] packet = Packager.Pack(position);
var copy = Packager.Unpack<Vector3>(packet);
Console.WriteLine($"{packet.Length} {copy == position}"); // 12 True

Span<byte> buffer = stackalloc byte[64];
int written = Packager.Pack(position, buffer);
var other = Packager.Unpack<Vector3>(buffer[..written]);
Console.WriteLine($"{written} {other == position}"); // 12 True
```

Первый вариант создаёт новый массив. Второй пишет прямо в ваш буфер и возвращает число записанных байтов. В `Unpack` передавайте только срез `[..written]`. Лишние байты в конце и обрезанное сообщение считаются ошибкой.

Пример использует `System.Numerics.Vector3`. Для `UnityEngine.Vector3` можно так же передать `transform.position`. [Проверка в Unity 7](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Verification4.md#unity-7) описывает обмен данными между CoreCLR и IL2CPP.

## 2. Настроить поля и конструктор

```csharp
using SmartPackager;
using SmartPackager.Automatic;

var player = new Player(7) { Health = 95, LocalFrame = 42 };
var copy = Packager.Unpack<Player>(Packager.Pack(player));
Console.WriteLine($"{copy.Id} {copy.Health} {copy.LocalFrame}"); // 7 95 0

public sealed class Player
{
    [PackRange(0, ushort.MaxValue)] public int Id { get; }
    [PackRange(0, 100)] public int Health;
    [NotPack] public int LocalFrame;

    public Player(int id) => Id = id;
}
```

`Id` занимает два байта, `Health` один. Границы включены и проверяются при записи и чтении. `LocalFrame` остаётся локальным.

Пустой конструктор здесь не нужен. Генератор сопоставляет параметры с членами модели по имени и типу. При неоднозначности выберите конструктор через `[PackConstructor]`. Явный [обход конструктора](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Using4.md#explicit-construction-bypass) пропускает также инициализаторы полей.

## 3. Задать свой формат

Для нового типа с простым представлением достаточно двух преобразований. Этот адаптер работает и для `ItemId` внутри других моделей.

```csharp
using SmartPackager;

byte[] packet = Packager.Pack(new ItemId(513));
var item = Packager.Unpack<ItemId>(packet);
Console.WriteLine($"{Convert.ToHexString(packet)} {item.Value}"); // 0102 513

public readonly record struct ItemId(int Value);

[PackAs<ItemId, ushort>(version: 1)]
internal static class ItemFormat
{
    public static ushort ToWire(ItemId id) => checked((ushort)id.Value);
    public static ItemId FromWire(ushort value) => new(value);
}
```

Для сложного класса [`PackBody<T>`](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Examples/Inventory/InventoryCodec.cs) позволяет написать расчёт размера, запись и чтение содержимого. Генератор отвечает за `null` и общие ссылки. В примере инвентаря один байт хранит и признак блокировки, и количество предметов. Запустите `dotnet run -c Release --project Examples/Inventory` из корня репозитория. Чтобы управлять и представлением ссылок, используйте [полный кодек](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Using4.md#custom-codecs).

## Какой API выбрать дальше

| Задача | Решение |
| --- | --- |
| Заранее узнать размер пакета | `Packager.Create<Player>().Size(player)` |
| Передать кодек в обобщённый метод другой сборки | [`WireCodec<T>`](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Using4.md#automatic-type-discovery) |
| Описать несколько вариантов одного базового типа | [`PackUnion`](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Using4.md#declaring-groups-records-and-unions) |
| Опубликовать именованный кодек или группу аргументов | [`PackRoot` и `PackGroup`](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Using4.md#explicit-roots) |
| Повторно использовать объекты при чтении | [`UnpackInto`](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Using4.md#updating-an-existing-graph) |
| Читать несколько сообщений из потока | [`WriteFrame` и `ReadFrame`](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Using4.md#streams-and-pipes) |

Генератору нужен конкретный тип, видимый при компиляции. Он прослеживает обобщённые вызовы внутри проекта. Если есть только `object` и тип определяется во время исполнения, заранее опишите допустимые варианты или передайте готовый кодек.

## Как изменить одно поле в файле

Начиная с 4.1.0 можно открыть сохранение без игрового проекта. Пример для поля `float` в корне документа SPC4

```csharp
using SmartPackager.Documents;

using var doc = PackDocument.Open(path);
using var edit = doc.BeginEdit();
edit.Root["Health"].Set(150f);
edit.Commit(path);
```

Если типы доступны, используйте `SaveGame.Compatible.Save(path, player)` и `SaveGame.Compatible.Load(path)`. [Пример с циклом и сравнением версий](Examples/Documents/Program.cs) запускается из исходников через `dotnet run -c Release --project Examples/Documents`. Для файлового API установите второй пакет из того же источника.

```powershell
dotnet add PackDemo/PackDemo.csproj package SmartPackager.Documents --version 4.2.0 --source ./feed
```

## Как изменить граф без классов приложения

В 4.2.0 можно переместить компонент, удалить другой и назначить цель. В этом примере `exports` связывает внешние ключи с номерами объектов исходного файла.

```csharp
using var doc = PackDocument.Open(path);
using var edit = doc.BeginEdit();
var components = edit.Root["Components"];
components.Move(2, 1);
components.RemoveAt(3);
edit.Root["Target"].SetReference(components[1]);
var newIds = edit.CommitWithReferences(path, exports);
```

Если на удалённый элемент всё ещё указывает другое поле, его данные сохранятся. Если экспорт стал недоступен, запись остановится до замены файла. Без таблицы экспортов достаточно `edit.Commit(path)`. В [примере с префабом](Examples/Documents/PrefabExample.cs) создаётся новый объект и цикл, а после загрузки проверяется тождество экземпляров.

[Руководство по Documents](Docs/Documents.md) · [Проверка совместимости и скорости Fast](Docs/DocumentMeasurements42.md)

## Сеть, сохранения и обновление

- **Сеть.** Обычный `Pack` использует Fast. Обе стороны должны согласовать тип и схему. [Проверка схемы](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Verification4.md#compare-the-contract-before-deployment) помогает поймать несовместимое изменение до выпуска.
- **Сохранения.** Если модель будет меняться, задайте `Compatible = true` у `PackRoot` и используйте методы `.Compatible`. [Пример миграции SPC4](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Documents4.md#a-migration-you-can-run) показывает, как переименовать поле и задать значение по умолчанию.
- **Переход с 3.1.** Двоичный формат изменился. Обновляйте обе стороны обмена вместе. Для доверенных сохранений Compatible с одним корнем есть [конвертер SP.Migrate31](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Documents4.md#moving-a-trusted-31-save). [Справочники 3.1](https://github.com/pnemyakin/SmartPackager/tree/v3.1.0/Docs) доступны в теге этой версии.
- **NativeAOT.** Для приоритета скорости задайте `<OptimizationPreference>Speed</OptimizationPreference>` в проекте [конечного приложения](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Using4.md#nativeaot-publishing).

[Проверки и ограничения](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/Verification4.md) · [Техническое задание](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/Docs/SmartPackager-4.md) · [Лицензия MIT](https://github.com/pnemyakin/SmartPackager/blob/v4.1.0/LICENSE.txt)
