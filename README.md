# Шаблон выпускного проекта (Диплом)

[![GitHub template](https://img.shields.io/badge/GitHub-Template-blue?logo=github)](https://github.com/)
[![Conventional Commits](https://img.shields.io/badge/Conventional%20Commits-1.0.0-yellow.svg)](https://conventionalcommits.org)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](CONTRIBUTING.md)

Данный репозиторий является официальным шаблоном для выполнения выпускного дипломного проекта студентов **3 и 5 курса** курсов программирования.

---

## 📋 Паспорт проекта

| Параметр | Значение |
| :--- | :--- |
| **Тема проекта** | Разработка стратегической 2D игры |
| **Студент** | Спирин Александр Андреевич |
| **Курс / Группа** | 5 курс, Группа XXX |
| **Преподаватель** | Ярош Павел Владимирович |
| **Учебный год** | 2026 / 2027 |

---

## 🛠 Технологический стек

- **Backend:** `C# / .NET, Godot`
- **Frontend:** `«отсутствует» / Control-узлы Godot` 
- **База данных:** `«отсутствует»`
- **Инфраструктура / CI/CD:** Git + dotnet/Godot, опционально GitHub Actions
- **Документация:** Markdown / LaTeX / Typst, PlantUML / Mermaid / draw.io

---

## 🚀 Быстрый старт (локальный запуск)

Проект спроектирован для запуска в 2–3 команды с использованием Docker Compose:

```bash
# 1. Склонировать репозиторий
git clone https://github.com/Diplom-coders2027/<ВАШ_РЕПОЗИТОРИЙ>.git
cd <ВАШ_РЕПОЗИТОРИЙ>

# 2. Скопировать конфигурацию переменных окружения
cp .env.example .env

# 3. Запустить проект и сервисы
docker compose up --build
```

> **Примечание:** После запуска приложение будет доступно по адресу `http://localhost:8080`, документация API — по адресу `http://localhost:8080/docs`.

### Альтернативный запуск без Docker

<details>
<summary>Инструкция для локального окружения</summary>

```bash
# Установка зависимостей
make install   # или npm install / poetry install / pip install -r requirements.txt

# Запуск тестов
make test

# Запуск в режиме разработки
make run
```

</details>

---

## 📁 Структура репозитория

```text
 .github/
│   ├── workflows/
│   │   └── check-pr.yml         # Проверка гигиены PR (секреты, .env)
│   ├── ISSUE_TEMPLATE/
│   │   ├── 01_stage.md          # Шаблон сдачи контрольного этапа
│   │   └── 02_question.md       # Шаблон вопроса преподавателю
│   └── PULL_REQUEST_TEMPLATE.md # Шаблон сдачи этапа через PR
├── docs/                        # Пояснительная записка и материалы
│   ├── diagrams/                # Архитектурные диаграммы (Mermaid / draw.io)
│   └── README.md                # Требования к оформлению документации
├── src/                         # Исходный код игры
│   ├── scripts/
│   │   ├── Mapg.cs              # Оркестратор генерации (TileMapLayer)
│   │   ├── GenerateCon.cs       # GenerationContext + IGenerationPass
│   │   └── Passes/
│   │       ├── TerrainPas.cs    # Террейн: вода / песок / трава
│   │       ├── TreesPas.cs      # деревья 
│   │       └── SpawnPass.cs     # Выбор точки спавна игрока
│   ├── scenes/                  # Сцены Godot (.tscn)
│   └── assets/                  # Тайлсеты, текстуры, звуки
├── .editorconfig                # Единые правила форматирования (UTF-8, LF)
├── .gitignore                   # Мусор, .godot/, bin/, obj/
├── CONTRIBUTING.md              # Регламент разработки, Git Flow
├── GUIDELINE.md                 # Пошаговое руководство студента
├── LICENSE                      # Лицензия MIT
├── README.md                    # Этот файл
├── project.godot                # Конфигурация проекта Godot
└── *.csproj                     # C#-проект (генерируется Godot)
```

---

## 📖 Руководство и регламент работы

- **Пошаговое руководство для студента:** [GUIDELINE.md](GUIDELINE.md) — подробный разбор всего цикла работы: создание репозитория, сдача этапов, прохождение ревью, решение типовых проблем с Git.
- **Правила веток и коммитов:** [CONTRIBUTING.md](CONTRIBUTING.md) — краткий регламент именования веток (`stage/`, `fix/`, `docs/`) и сообщений коммитов (`feat:`, `fix:`, `docs:`).
