Разработать кроссплатформенное десктопное приложение на AvaloniaUI, позволяющее управлять списком задач с сохранением в локальную базу данных через Entity Framework Core (PostgreSQL). 
Приложение должно следовать архитектуре MVVM, использовать Dependency Injection, асинхронность и демонстрировать зрелый подход к проектированию и тестируемости.

Функциональные требования
1. Модель задачи (TaskItem)
public class TaskItem
{
    public Guid Id { get; set; }
    public string Title { get; set; }      // обязательно, до 100 символов
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
}
2. Основной функционал
Отображение списка задач в виде таблицы
Возможность:
Добавить новую задачу (через добавление строки в таблице по нажатию на кнопку Enter)
Отметить задачу как выполненную/невыполненную (чекбокс)
Удалить задачу (soft delete — не показывать в списке)
3. UI/UX требования
Чистый, понятный интерфейс без излишеств
Адаптивность (окно должно корректно масштабироваться)
Обратная связь при ошибках (например, если название задачи пустое — показать сообщение)
Поддержка клавиатурной навигации (по желанию, но плюсом)

Технические требования
Entity Framework Core
Использовать EF Core 8 или 9 с провайдером PostgreSQL
База данных должна храниться в локальном файле (например, tasks.db)
Настроить миграции (Add-Migration InitialCreate, Update-Database)
DbContext должен быть зарегистрирован через scoped lifetime в DI-контейнере
Репозиторий (ITaskRepository) должен инкапсулировать работу с DbSet<TaskItem>
Архитектура
Чёткое разделение на слои:
Domain — сущности и бизнес-логика
Infrastructure — EF Core, репозитории, миграции
Presentation — Avalonia Views + ViewModels
Использовать паттерн MVVM:
View — только XAML + минимальный code-behind
ViewModel — логика, команды (ICommand), привязки
Использовать ReactiveUI или CommunityToolkit.MVVM для упрощения INotifyPropertyChanged
Все операции с БД — асинхронные (async/await)
Прочее
Валидация:
Нельзя сохранить задачу без Title
Отображать ошибки в UI (например, подсветка поля или сообщение)
Обработка ошибок:
Глобальный обработчик исключений (не должно падать при ошибке БД)
Логирование через ILogger<T>
Dependency Injection:
Настроить через Microsoft.Extensions.DependencyInjection
Зарегистрировать MainViewModel, репозиторий, DbContext, логгер
Unit-тесты:
Минимум 2 unit-теста:
Проверка, что задача с пустым Title не сохраняется
Проверка добавления задачи в репозиторий (можно с in-memory PostgreSQL)

Рекомендуемая структура проекта
TaskManager.Desktop/
├── Models/
│   └── TaskItem.cs
├── Services/
│   ├── ITaskRepository.cs
│   └── LiteDbTaskRepository.cs
├── ViewModels/
│   ├── MainViewModel.cs
│   └── AddEditTaskViewModel.cs
├── Views/
│   ├── MainWindow.axaml
│   └── AddEditTaskWindow.axaml
├── App.axaml
├── Program.cs
└── DI / Extensions (настройка сервисов)

TaskManager.Tests/
├── UnitTests/
│   ├── TaskValidationTests.cs
│   ├── RepositoryTests.cs
│   └── MainViewModelTests.cs

Что сдавать?
Ссылка на публичный Git-репозиторий
В README.md:
Как собрать и запустить (dotnet run)
Как применить миграции (или автоматически при старте)
Краткое описание архитектуры
Скриншоты интерфейса (опционально, но приятно)
Указание, какие требования выполнены/не выполнены

# Установка
1. Откройте терминал в папке, куда будет сохранен проект
2. Скачайте исходник проекта, выполнив команду
```cmd
https://github.com/Alexander-Yurtaev/TaskManager.git
```
3. Перейдите в папку с проектом
```cmd
cd TaskManager
```
4. Восстановите зависимости проектов командой
```cmd
dotnet restore
```
5. Соберите проект
```cmd
dotnet build
```
6. Для запуска выполните команду
```cmd
dotnet run --project TaskManager.Desktop/TaskManager.Desktop.csproj
```

![Первый запуск](./docs/FirstStart.png)

```
База данных создается автоматически при запуске (см. метод DatabaseInitializer.Initialize(ServiceProvider);).
Название файла taskmanager.db
```

# Добавление записей
1. При нажатии клавиши Enter в таблицу добавляется новая запись

![Добавление записи](./docs/AddTaskItem.png)

2. Заполните ячейку `Название`
3. Если оставить яячейку пустой и нажать `Сохранить`, то появится сообщение об ощибке

![Сообщение об ошибке](./docs/ErrorMessageBox.png)

4. Не обязательно сохранять каждую запись отдельно. Можно создать несколько записей сразу и вместе их сохранить.
5. Редактировать можно только несохраненные записи.
6. Кроме `Названия` можно устанавливать/снимать галолчку `Завершен`.
7. Для удаления задачи необходимо кликнуть на соответствующую кнопку у задачи.
8. Если задача уже была сохранена, то перед удаление появится окно с запросом на удаление

![Запрос на удаление](./docs/DeleteRequest.png)

# Структура проекта
За основу взята структура, описаная в ТЗ, с небольшими изменениями

1. 

# Технические требования
```Entity Framework Core
Использовать EF Core 8 или 9 с провайдером PostgreSQL
```
Выполнено частично - вместо PostgreSQL используется SQLite.

```
База данных должна храниться в локальном файле (например, tasks.db)
```
Выполнено - файл называется `taskmanager.db`

```
Настроить миграции (Add-Migration InitialCreate, Update-Database)
```
Выполнено - настроена миграция

```
DbContext должен быть зарегистрирован через scoped lifetime в DI-контейнере
```
Выполнено - см. `DI/ServiceCollectionHelper.cs` -> метод `UseDbContext`

```
Репозиторий (ITaskRepository) должен инкапсулировать работу с DbSet<TaskItem>
```
Выполнено - см `Services/LiteDbTaskRepository.cs`

# Архитектура

```
Domain — сущности и бизнес-логика
```
Выполнено - `Models/TaskItem.cs`

```
Infrastructure — EF Core, репозитории, миграции
```
Выполнено.
Основа для DbContext и EF-сущности находятся в проекте `TaskManager.Data`.
В проекте `TaskManager.Data.SQLite` находится конкретная реализация DbContext для SQLite и миграции для неё.
Репозитории находятся в проекте `TaskManager.Desktop` в папке `Services`.

```
Presentation — Avalonia Views + ViewModels
```
Выполнено.
В проекте `TaskManager.Desktop` папки `Views` и `ViewModels` соответственно.

```
Использовать паттерн MVVM:
View — только XAML + минимальный code-behind
```
Выполнено.
Вся логика находится вне Views.
В code-behind у MainWindow реализовано только три обработчика событий UI
- асинхронная загрузка данных после загрузки окна
- обработка нажатия на клавишу Enter. Сама логика добавления таска находится во ViewModel
- запрет на редактирование уже сохраненного таска. В ТЗ не говорится, что сохраненные таски можно редактировать.

```
ViewModel — логика, команды (ICommand), привязки
```
Выполнено.

```
Использовать ReactiveUI или CommunityToolkit.MVVM для упрощения INotifyPropertyChanged
```
Выполнено.
Используется `CommunityToolkit.MVVM`.

```
Все операции с БД — асинхронные (async/await)
```
Выполнено.
