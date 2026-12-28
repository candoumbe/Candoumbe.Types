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
    {
        if (start > end)
        {
            throw new ArgumentOutOfRangeException(nameof(start), "Start cannot be after end.");
        }

        DateOnly current = start;
        int occurrenceIndex = 1;
        while (true)
        {
            yield return current;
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

            if (next <= current || next > end)
            {
                yield break;
            }

            current = next;
            occurrenceIndex++;
        }
    }

#endif

    /// <summary>
    /// Gets every occurrence between two values, inclusively.
    /// </summary>
    public static IEnumerable<DateTime> GetOccurrences(DateTime start, DateTime end, RecurrenceType type)
    {
        if (start > end)
        {
            throw new ArgumentOutOfRangeException(nameof(start), "Start cannot be after end.");
        }

        DateTime current = start;
        int occurrenceIndex = 1;
        while (true)
        {
            yield return current;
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

            if (next <= current || next > end)
            {
                yield break;
            }

            current = next;
            occurrenceIndex++;
        }
    }

}
