Проект LAP — модульное WPF‑приложение (.NET 8) для демонстрации производственных процессов. Код разделён на независимые модули, которые можно включать/исключать через конфигурацию. Поддерживаются два языка: русский и английский.

Особенность архитектуры: использование UI Binding-а для передачи контролов и окон в родительский ViewModel и последующего использования ContentControl в родительском View.

Основные проекты
- `LAP` — основной WPF‑хост, загрузка модулей, главное окно, конфигурация (`LAP/appsettings.json`).
- `LAP.Production` — модуль Производство (процессы и таймер обновления).
- `LAP.Warehouse` — модуль Склад (две вкладки: производство и закупки).
- `LAP.Reporting` — модуль Отчётность (секции и метрики).
- `LAP.Resources` — общие ресурсы и тестовые данные (`TestData/*`), вспомогательный класс `TestData`.
- `LAP.Contracts` — контракты и общие интерфейсы/утилиты.
- `LAP.Builder` — утилита LightBuilder для сборки “урезанной” поставки по включённым модулям.

Два солюшена
- `LAP.sln` — основной солюшен для разработки и запуска приложения.
- `LightBuilder.sln` — солюшен с утилитой LightBuilder. Она читает `EnabledModules` из `LAP/appsettings.json` и создаёт отдельную папку билда только с включёнными модулями.

Конфигурация модулей
- Файл: `LAP/appsettings.json`
- Ключ: `EnabledModules` — список строк с именами модулей (например, `Production`, `Warehouse`, `Reporting`, `Contracts`, `Resources`).
- Приложение использует этот список для инициализации доступных разделов интерфейса.

LightBuilder (фильтрация вывода по модулям)
- Соберите `LightBuilder.sln`, затем запустите `LAP.Builder` после обычной сборки приложения (`LAP.sln`).
- LightBuilder ищет `appsettings.json` рядом с бинарями приложения (в каталоге `bin/LAP/net8.0-windows`).
- Итог: создаётся папка `bin/LAP/net8.0-windows-selected`, куда копируются артефакты, после чего из неё удаляются все `LAP.*.dll/.pdb/.deps.json`, не входящие в `EnabledModules`.
- Исходная папка `net8.0-windows` не изменяется.

Тестовые данные
- При первом запуске SQLite-база `TestData/TestData.db` создаётся автоматически и заполняется начальными данными из класса `TestDataSeed`. При следующих запусках существующая база используется без повторного заполнения.
- Производство: `ProcessData.json`.
- Склад: `WarehouseProduction.json`, `WarehouseProcurement.json`.
- Отчётность: `ReportSections.json`.
- Тексты в тестовых данных — на русском, отображаются без переключения локализации.

Сборка и запуск
- Обычный запуск: откройте `LAP.sln`, соберите, запустите проект `LAP`.
- Урезанный вывод: соберите `LAP.sln`, затем `LightBuilder.sln` и запустите `LAP.Builder`. Используйте содержимое `bin/LAP/net8.0-windows-selected` для поставки только с включёнными модулями.

Лицензия
- MIT License.

ENGLISH

LAP is a modular WPF (.NET 8) application showcasing production. The codebase is split into independent modules that can be toggled via configuration. Two languages are supported: Russian and English.

Architecture feature: using UI binding to pass controls and windows into the parent ViewModel, followed by using a ContentControl in the parent View to render them.

Projects
- `LAP` – main WPF host, module loading, main window, configuration (`LAP/appsettings.json`).
- `LAP.Production` – Production module (processes with a refresh timer).
- `LAP.Warehouse` – Warehouse module (two tabs: production and procurement).
- `LAP.Reporting` – Reporting module (sections and metrics).
- `LAP.Resources` – shared resources and test data (`TestData/*`), `TestData` helper.
- `LAP.Contracts` – shared contracts, interfaces, and utilities.
- `LAP.Builder` – LightBuilder utility to produce a trimmed output with only enabled modules.

Two solutions
- `LAP.sln` – main solution for development and running the app.
- `LightBuilder.sln` – solution containing LightBuilder. It reads `EnabledModules` from `LAP/appsettings.json` and creates a separate build folder with only enabled modules.

Module configuration
- File: `LAP/appsettings.json`
- Key: `EnabledModules` – array of module names (e.g., `Production`, `Warehouse`, `Reporting`, `Contracts`, `Resources`).
- The app uses this list to initialize visible sections of the UI.

LightBuilder (module‑filtered output)
- Build `LAP.sln` first, then build/run `LightBuilder.sln` (`LAP.Builder`).
- LightBuilder looks for `appsettings.json` next to the app binaries (in `bin/LAP/net8.0-windows`).
- Result: `bin/LAP/net8.0-windows-selected` is created; artifacts are copied there and all `LAP.*.dll/.pdb/.deps.json` not listed in `EnabledModules` are removed.
- The original `net8.0-windows` folder remains untouched.

Test data
- On first launch, `TestData/TestData.db` is created and seeded from `TestDataSeed`; subsequent launches reuse the existing database without reseeding.
- Production: `ProcessData.json`.
- Warehouse: `WarehouseProduction.json`, `WarehouseProcurement.json`.
- Reporting: `ReportSections.json`.
- Texts in test data are in Russian and are displayed as‑is (no localization switch).

Build & Run
- Regular run: open `LAP.sln`, build, start `LAP` project.
- Trimmed output: build `LAP.sln`, then `LightBuilder.sln`, run `LAP.Builder`, and use the content of `bin/LAP/net8.0-windows-selected` for distribution with only enabled modules.

License
- MIT License.
