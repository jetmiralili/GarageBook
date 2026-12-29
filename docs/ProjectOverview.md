# Project overview

## Purpose

Small garages often keep their work on paper: who brought the car, what must be done, and who has not paid.
GarageBook keeps this in one Windows program. It follows a car from arrival to invoice and delivery.

## Features

| Area | What it does |
|---|---|
| Customers, vehicles, jobs | Add, edit, delete, search |
| Workshop board | Shows every car by status. Cars move with drag and drop |
| Invoices | Created from a finished job, with VAT, and saved as a printable page |
| Dashboard | Open and late jobs, unpaid money, six-month chart |
| Service reminders | Lists cars whose last delivered job is 12 or more months old |
| Reports | Four reports with a date range, a chart and CSV export |
| Settings and backup | Workshop name, VAT, hourly rate, JSON export and import |

## Rules

- A job moves one step at a time: Waiting, In progress, Ready, Delivered.
- A car cannot be delivered before its invoice is issued.
- A job with an invoice is locked. An old invoice never changes when prices or names change.
- The same plate cannot be entered twice, even in another format (`SK-1234-AB` and `sk 1234 ab`).
- A customer with vehicles, or a vehicle with jobs, cannot be deleted.

## System

```mermaid
flowchart LR
    A[GarageBook.App<br>forms and pages] --> B[Services<br>rules and calculations]
    B --> C[Workshop<br>current data]
    C --> D[JsonDataStore<br>data.json and backup]
```

The data is in `%LocalAppData%\GarageBook\data.json`.

## Limits

- One user on one computer.
- One currency (MKD).
- A garage must check the legal invoice rules before real use.
