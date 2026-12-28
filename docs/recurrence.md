# Recurrence

Recurrence support returns all occurrences within a date or date-time range.

The start and end bounds are inclusive.

## API

```csharp
DateOnlyRange range = new(
    new DateOnly(2024, 1, 1),
    new DateOnly(2024, 1, 22));

IEnumerable<DateOnly> occurrences =
    range.GetOccurrences(RecurrenceType.Weekly);
```

The same feature is available for `DateTimeRange`:

```csharp
DateTimeRange range = new(
    new DateTime(2024, 1, 1, 10, 0, 0),
    new DateTime(2024, 1, 1, 13, 0, 0));

IEnumerable<DateTime> occurrences =
    range.GetOccurrences(RecurrenceType.Hourly);
```

The following recurrence types are available:

- `Hourly`: every hour, for `DateTimeRange`
- `Daily`: every day
- `Weekly`: every seven days
- `Monthly`: every month, calculated from the initial date
- `Yearly`: every year, calculated from the initial date

If the start bound is later than the end bound, the method throws an
`ArgumentOutOfRangeException`.

## Generating occurrences

```mermaid
flowchart TD
    Start[Start] --> Bound{Start <= End ?}
    Bound -->|No| Error[ArgumentOutOfRangeException]
    Bound -->|Yes| Emit[Emit Start]
    Emit --> Reached{Start == End?}
    Reached -->|Yes| Done[Done]
    Reached -->|No| Frequency{Recurrence type}
    Frequency -->|Hourly| Hour[Start + N hours]
    Frequency -->|Daily| Day[Start + N days]
    Frequency -->|Weekly| Week[Start + N x 7 days]
    Frequency -->|Monthly| Month[Start + N months]
    Frequency -->|Yearly| Year[Start + N years, subject to leap-day rules]
    Hour --> InRange{Occurrence within range?}
    Day --> InRange
    Week --> InRange
    Month --> InRange
    Year --> InRange
    InRange -->|Yes| EmitNext[Emit occurrence]
    EmitNext --> Reached
    InRange -->|No| Done
```

## Daily recurrence

```mermaid
timeline
    title Daily recurrence
    2024-01-01 : First occurrence
    2024-01-02 : +1 day
    2024-01-03 : +1 day
    2024-01-04 : +1 day
```

## Weekly recurrence

```mermaid
timeline
    title Weekly recurrence
    2024-01-01 : First occurrence
    2024-01-08 : +7 days
    2024-01-15 : +7 days
    2024-01-22 : +7 days
```

## Monthly recurrence

```mermaid
timeline
    title Monthly recurrence
    2024-01-31 : First occurrence
    2024-02-29 : +1 month
    2024-03-31 : +2 months
    2024-04-30 : +3 months
```

Monthly occurrences are calculated from the initial date.
`DateOnly.AddMonths` adjusts the day to the last day of the month when the target
month is shorter.

## Yearly recurrence

For yearly recurrences starting on February 29, `LeapDayBehavior` determines
the occurrence in non-leap years:

- `February28`: use February 28.
- `March1`: use March 1.
- `NextLeapYear`: skip to the next February 29.

All three options return to February 29 in a leap year. They do not affect
other start dates or frequencies.

```mermaid
flowchart LR
    Start["2024-02-29"] -->|February28| Previous["2025-02-28"]
    Start -->|March1| Next["2025-03-01"]
    Start -->|NextLeapYear| Leap["2028-02-29"]
```

Select the behavior when generating occurrences:

```csharp
DateTimeRange range = new(
    new DateTime(2024, 2, 29, 12, 30, 0),
    new DateTime(2028, 2, 29, 12, 30, 0));

IEnumerable<DateTime> occurrences =
    range.GetOccurrences(RecurrenceType.Yearly, LeapDayBehavior.March1);
```

The same option is available for `DateOnlyRange`, the static range methods,
and `Recurrence.GetOccurrences`. Without an explicit option, `DateOnly`
recurrences default to `February28` and `DateTime` recurrences default to
`NextLeapYear`.

## API names

Use the correctly spelled `Recurrence` API:

- `RecurrenceType`
- `Recurrence.GetOccurrences(...)`
