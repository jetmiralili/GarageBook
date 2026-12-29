# Code explanation

## Structure

| Folder | Content |
|---|---|
| `src/GarageBook.Core/Models` | Customer, Vehicle, RepairJob, JobPart, Invoice |
| `src/GarageBook.Core/Services` | Rules, search, reports, CSV and invoice page |
| `src/GarageBook.Core/Storage` | Reading and writing the JSON file |
| `src/GarageBook.App/Pages` | One UserControl for each menu item |
| `src/GarageBook.App/Dialogs` | Add and edit windows |
| `src/GarageBook.App/Helpers`, `Controls` | Tables, messages, colors, chart |
| `tests/GarageBook.Tests` | 21 tests for the rules and the storage |

`GarageBook.Core` does not know Windows Forms. The rules can be tested without opening a window.

## What happens when the user clicks Save

1. `CustomerForm.btnSave_Click` reads the inputs into a `Customer` object.
2. `CustomerService.SaveAsync` checks the fields. If something is wrong, it throws `RuleException`.
3. `Workshop.ChangeAsync` makes a copy of the data, changes the copy and saves it.
4. Only after a good save does the copy become the current data. A failed save changes nothing.
5. `Workshop` raises the `Changed` event. `MainForm` catches it and refreshes the open page.

## Storage

`JsonDataStore.SaveAsync` writes to `data.json.tmp`, then swaps it with `data.json`.
The previous version stays as `data.json.bak`.
If `data.json` is damaged, the program keeps a copy of it, loads the backup and tells the user.

`WorkshopJson.CheckContent` checks every file, imports included: missing parts, repeated IDs, and records that point to nothing.

## Events used

| Event | Where | Purpose |
|---|---|---|
| `Load`, `FormClosing` | `MainForm` | Load data, wait for an unfinished save |
| `Click` | `MainForm.NavButton_Click` | One handler for all nine menu buttons (`sender`) |
| `TextChanged`, `SelectedIndexChanged`, `CheckedChanged` | List pages | Filter while the user types |
| `SelectionChanged` | `InvoicesPage` | Show the lines of the selected invoice |
| `CellFormatting` | `JobsPage` | Late jobs in red |
| `MouseMove`, `DragEnter`, `DragDrop`, `DrawItem` | `BoardPage` | Cards and drag and drop |
| `Changed` | `Workshop` (our own event) | Refresh the page after a save |

## OOP

- **Encapsulation:** `RepairJob.CanMoveTo` and `IsOverdue` keep the job's rules inside the job. `Workshop.Data` can be replaced only by `Workshop`.
- **Interfaces:** the program uses `IDataStore`. The real one writes JSON, and the tests use one in memory. `IPage` lets `MainForm` refresh any page.
- **Inheritance:** `BarChart` extends `Control` and overrides `OnPaint`. `SortableList<T>` extends `BindingList<T>`.
- **Generics:** `GridHelper.Show<T>` works for every table.

## Async

File work uses `async` and `await`, so the window does not freeze. `SemaphoreSlim` in `Workshop` lets only one save run at a time.
