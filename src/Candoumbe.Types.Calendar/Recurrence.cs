// "Copyright (c) Cyrille NDOUMBE.
// Licenced under GNU General Public Licence, version 3.0"

using System;
using System.Collections.Generic;

namespace Candoumbe.Types.Calendar;

/// <summary>
/// Correctly-spelled recurrence helpers.
/// </summary>
public static class Recurrence
{
#if NET6_0_OR_GREATER
    /// <summary>
    /// Gets every occurrence between two dates, inclusively.
    /// </summary>
    public static IEnumerable<DateOnly> GetOccurrences(DateOnly start, DateOnly end, RecurrenceType type)
        => GetOccurrences(start, end, type, LeapDayBehavior.February28);

    /// <summary>
    /// Gets occurrences between two dates, with the specified leap-day behavior.
    /// </summary>
    /// <param name="start">The inclusive start date.</param>
    /// <param name="end">The inclusive end date.</param>
    /// <param name="type">The recurrence frequency.</param>
    /// <param name="leapDayBehavior">How yearly recurrences starting on February 29 handle non-leap years.</param>
    /// <returns>The occurrences in the range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The start is after the end or the leap-day behavior is invalid.</exception>
    public static IEnumerable<DateOnly> GetOccurrences(DateOnly start, DateOnly end, RecurrenceType type, LeapDayBehavior leapDayBehavior)
    {
        if (start > end)
        {
            throw new ArgumentOutOfRangeException(nameof(start), "Start cannot be after end.");
        }

        ValidateLeapDayBehavior(leapDayBehavior);

        DateOnly current = start;
        int occurrenceIndex = 1;
        yield return current;
        while (true)
        {
            if (current == end)
            {
                yield break;
            }

            DateOnly next;
            try
            {
                next = type switch
                {
                    RecurrenceType.Daily => start.AddDays(occurrenceIndex),
                    RecurrenceType.Weekly => start.AddDays(occurrenceIndex * 7),
                    RecurrenceType.Monthly => start.AddMonths(occurrenceIndex),
                    RecurrenceType.Yearly => start.AddYears(occurrenceIndex),
                    _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported recurrence type.")
                };
            }
            catch (ArgumentOutOfRangeException)
            {
                yield break;
            }

            bool adjustedLeapDay = type == RecurrenceType.Yearly && start.Month == 2 && start.Day == 29 && next.Day != 29;
            if (adjustedLeapDay && leapDayBehavior == LeapDayBehavior.March1)
            {
                next = next.AddDays(1);
            }

            if (next <= current || next > end)
            {
                yield break;
            }

            if (adjustedLeapDay && leapDayBehavior == LeapDayBehavior.NextLeapYear)
            {
                occurrenceIndex++;
                continue;
            }

            current = next;
            yield return current;
            occurrenceIndex++;
        }
    }

#endif

    /// <summary>
    /// Gets every occurrence between two values, inclusively.
    /// </summary>
    public static IEnumerable<DateTime> GetOccurrences(DateTime start, DateTime end, RecurrenceType type)
        => GetOccurrences(start, end, type, LeapDayBehavior.NextLeapYear);

    /// <summary>
    /// Gets occurrences between two values, with the specified leap-day behavior.
    /// </summary>
    /// <param name="start">The inclusive start value.</param>
    /// <param name="end">The inclusive end value.</param>
    /// <param name="type">The recurrence frequency.</param>
    /// <param name="leapDayBehavior">How yearly recurrences starting on February 29 handle non-leap years.</param>
    /// <returns>The occurrences in the range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The start is after the end or the leap-day behavior is invalid.</exception>
    public static IEnumerable<DateTime> GetOccurrences(DateTime start, DateTime end, RecurrenceType type, LeapDayBehavior leapDayBehavior)
    {
        if (start > end)
        {
            throw new ArgumentOutOfRangeException(nameof(start), "Start cannot be after end.");
        }

        ValidateLeapDayBehavior(leapDayBehavior);

        DateTime current = start;
        int occurrenceIndex = 1;
        yield return current;
        while (true)
        {
            if (current == end)
            {
                yield break;
            }

            DateTime next;
            try
            {
                next = type switch
                {
                    RecurrenceType.Hourly => start.AddHours(occurrenceIndex),
                    RecurrenceType.Daily => start.AddDays(occurrenceIndex),
                    RecurrenceType.Weekly => start.AddDays(occurrenceIndex * 7),
                    RecurrenceType.Monthly => start.AddMonths(occurrenceIndex),
                    RecurrenceType.Yearly => start.AddYears(occurrenceIndex),
                    _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported recurrence type.")
                };
            }
            catch (ArgumentOutOfRangeException)
            {
                yield break;
            }

            bool adjustedLeapDay = type == RecurrenceType.Yearly && start.Month == 2 && start.Day == 29 && next.Day != 29;
            if (adjustedLeapDay && leapDayBehavior == LeapDayBehavior.March1)
            {
                next = next.AddDays(1);
            }

            if (next <= current || next > end)
            {
                yield break;
            }

            if (adjustedLeapDay && leapDayBehavior == LeapDayBehavior.NextLeapYear)
            {
                occurrenceIndex++;
                continue;
            }

            current = next;
            yield return current;
            occurrenceIndex++;
        }
    }

    private static void ValidateLeapDayBehavior(LeapDayBehavior leapDayBehavior)
    {
        if (leapDayBehavior != LeapDayBehavior.February28
            && leapDayBehavior != LeapDayBehavior.March1
            && leapDayBehavior != LeapDayBehavior.NextLeapYear)
        {
            throw new ArgumentOutOfRangeException(nameof(leapDayBehavior), leapDayBehavior, "Unsupported leap-day behavior.");
        }
    }
}
