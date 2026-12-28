// "Copyright (c) Cyrille NDOUMBE.
// Licenced under GNU General Public Licence, version 3.0"

using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using FluentAssertions.Extensions;
using Xunit;
using Xunit.Categories;

namespace Candoumbe.Types.Calendar.UnitTests;

[UnitTest]
public class RecurrenceTests
{
    public static IEnumerable<object[]> DateOnlyCases =>
    [
        [
            RecurrenceType.Daily, DateOnly.FromDateTime(28.February(2024)), DateOnly.FromDateTime(1.March(2024)),
            new DateOnly[] { DateOnly.FromDateTime(28.February(2024)), DateOnly.FromDateTime(29.February(2024)), DateOnly.FromDateTime(1.March(2024)) }
        ],
        [
            RecurrenceType.Weekly, DateOnly.FromDateTime(1.January(2024)), DateOnly.FromDateTime(20.January(2024)),
            new DateOnly[] { DateOnly.FromDateTime(1.January(2024)), DateOnly.FromDateTime(8.January(2024)), DateOnly.FromDateTime(15.January(2024)) }
        ],
        [
            RecurrenceType.Monthly, DateOnly.FromDateTime(31.January(2024)), DateOnly.FromDateTime(30.April(2024)),
            new DateOnly[] { DateOnly.FromDateTime(31.January(2024)), DateOnly.FromDateTime(29.February(2024)), DateOnly.FromDateTime(31.March(2024)), DateOnly.FromDateTime(30.April(2024)) }
        ],
        [
            RecurrenceType.Yearly, DateOnly.FromDateTime(29.February(2024)), DateOnly.FromDateTime(29.February(2028)),
            new DateOnly[] { DateOnly.FromDateTime(29.February(2024)), DateOnly.FromDateTime(28.February(2025)), DateOnly.FromDateTime(28.February(2026)), DateOnly.FromDateTime(28.February(2027)), DateOnly.FromDateTime(29.February(2028)) }
        ]
    ];

    [Theory]
    [MemberData(nameof(DateOnlyCases))]
    public void DateOnly_occurrences_follow_the_selected_frequency(
        RecurrenceType type, DateOnly start, DateOnly end, DateOnly[] expected)
    {
        // Arrange
        DateOnlyRange range = new(start, end);

        // Act
        IEnumerable<DateOnly> fromRecurrence = Recurrence.GetOccurrences(start, end, type);
        IEnumerable<DateOnly> fromRange = range.GetOccurrences(type);
        IEnumerable<DateOnly> fromBounds = DateOnlyRange.GetOccurrences(start, end, type);

        // Assert
        fromRecurrence.Should().Equal(expected);
        fromRange.Should().Equal(expected);
        fromBounds.Should().Equal(expected);
    }

    public static IEnumerable<object[]> DateTimeCases =>
    [
        [
            RecurrenceType.Hourly, 1.January(2024).At(22, 30), 2.January(2024).At(1, 0),
            new DateTime[] { 1.January(2024).At(22, 30), 1.January(2024).At(23, 30), 2.January(2024).At(0, 30) }
        ],
        [
            RecurrenceType.Daily, 28.February(2024).At(12, 30), 1.March(2024).At(12, 30),
            new DateTime[] { 28.February(2024).At(12, 30), 29.February(2024).At(12, 30), 1.March(2024).At(12, 30) }
        ],
        [
            RecurrenceType.Weekly, 1.January(2024).At(12, 30), 20.January(2024).At(12, 30),
            new DateTime[] { 1.January(2024).At(12, 30), 8.January(2024).At(12, 30), 15.January(2024).At(12, 30) }
        ],
        [
            RecurrenceType.Monthly, 31.January(2024).At(12, 30), 30.April(2024).At(12, 30),
            new DateTime[] { 31.January(2024).At(12, 30), 29.February(2024).At(12, 30), 31.March(2024).At(12, 30), 30.April(2024).At(12, 30) }
        ],
        [
            RecurrenceType.Yearly, 28.February(2024).At(12, 30), 28.February(2026).At(12, 30),
            new DateTime[] { 28.February(2024).At(12, 30), 28.February(2025).At(12, 30), 28.February(2026).At(12, 30) }
        ]
    ];

    [Theory]
    [MemberData(nameof(DateTimeCases))]
    public void DateTime_occurrences_follow_the_selected_frequency(
        RecurrenceType type, DateTime start, DateTime end, DateTime[] expected)
    {
        // Arrange
        DateTimeRange range = new(start, end);

        // Act
        IEnumerable<DateTime> fromRecurrence = Recurrence.GetOccurrences(start, end, type);
        IEnumerable<DateTime> fromRange = range.GetOccurrences(type);
        IEnumerable<DateTime> fromBounds = DateTimeRange.GetOccurrences(start, end, type);

        // Assert
        fromRecurrence.Should().Equal(expected);
        fromRange.Should().Equal(expected);
        fromBounds.Should().Equal(expected);
    }

    [Theory]
    [InlineData(2024, 2028)]
    [InlineData(2096, 2104)]
    public void Yearly_DateTimeRange_occurrences_on_february_29_skip_non_leap_years(int startYear, int endYear)
    {
        // Arrange
        DateTime start = 29.February(startYear).At(12, 30);
        DateTime end = 29.February(endYear).At(12, 30);
        DateTimeRange range = new(start, end);

        // Act
        IEnumerable<DateTime> fromRange = range.GetOccurrences(RecurrenceType.Yearly);
        IEnumerable<DateTime> fromBounds = DateTimeRange.GetOccurrences(start, end, RecurrenceType.Yearly);
        IEnumerable<DateTime> fromRecurrence = Recurrence.GetOccurrences(start, end, RecurrenceType.Yearly);

        // Assert
        fromRange.Should().Equal(start, end);
        fromBounds.Should().Equal(start, end);
        fromRecurrence.Should().Equal(start, end);
    }

    [Fact]
    public void Yearly_DateTimeRange_occurrences_on_february_29_stop_before_the_next_leap_day()
    {
        // Arrange
        DateTime start = 29.February(2024).At(12, 30);
        DateTimeRange range = new(start, 28.February(2028).At(12, 30));

        // Act
        IEnumerable<DateTime> occurrences = range.GetOccurrences(RecurrenceType.Yearly);

        // Assert
        occurrences.Should().Equal(start);
    }

    public static IEnumerable<object[]> LeapDayCases =>
    [
        [
            LeapDayBehavior.February28,
            new DateTime[] { 29.February(2024).At(12, 30), 28.February(2025).At(12, 30), 28.February(2026).At(12, 30), 28.February(2027).At(12, 30), 29.February(2028).At(12, 30) }
        ],
        [
            LeapDayBehavior.March1,
            new DateTime[] { 29.February(2024).At(12, 30), 1.March(2025).At(12, 30), 1.March(2026).At(12, 30), 1.March(2027).At(12, 30), 29.February(2028).At(12, 30) }
        ],
        [
            LeapDayBehavior.NextLeapYear,
            new DateTime[] { 29.February(2024).At(12, 30), 29.February(2028).At(12, 30) }
        ]
    ];

    [Theory]
    [MemberData(nameof(LeapDayCases))]
    public void Yearly_leap_day_occurrences_follow_the_selected_behavior(LeapDayBehavior behavior, DateTime[] expected)
    {
        // Arrange
        DateTime start = 29.February(2024).At(12, 30);
        DateTime end = 29.February(2028).At(12, 30);
        DateTimeRange dateTimeRange = new(start, end);
        DateOnly startDate = DateOnly.FromDateTime(start);
        DateOnly endDate = DateOnly.FromDateTime(end);
        DateOnlyRange dateOnlyRange = new(startDate, endDate);
        DateOnly[] expectedDates = Array.ConvertAll(expected, DateOnly.FromDateTime);

        // Act
        IEnumerable<DateTime> dateTimes = dateTimeRange.GetOccurrences(RecurrenceType.Yearly, behavior);
        IEnumerable<DateTime> dateTimesFromBounds = DateTimeRange.GetOccurrences(start, end, RecurrenceType.Yearly, behavior);
        IEnumerable<DateTime> dateTimesFromRecurrence = Recurrence.GetOccurrences(start, end, RecurrenceType.Yearly, behavior);
        IEnumerable<DateOnly> dates = dateOnlyRange.GetOccurrences(RecurrenceType.Yearly, behavior);
        IEnumerable<DateOnly> datesFromBounds = DateOnlyRange.GetOccurrences(startDate, endDate, RecurrenceType.Yearly, behavior);
        IEnumerable<DateOnly> datesFromRecurrence = Recurrence.GetOccurrences(startDate, endDate, RecurrenceType.Yearly, behavior);

        // Assert
        dateTimes.Should().Equal(expected);
        dateTimesFromBounds.Should().Equal(expected);
        dateTimesFromRecurrence.Should().Equal(expected);
        dates.Should().Equal(expectedDates);
        datesFromBounds.Should().Equal(expectedDates);
        datesFromRecurrence.Should().Equal(expectedDates);
    }

    [Fact]
    public void March_first_occurrence_is_included_only_when_within_the_range()
    {
        // Arrange
        DateTime start = 29.February(2024).At(12, 30);
        DateTime occurrence = 1.March(2025).At(12, 30);
        DateTimeRange beforeOccurrence = new(start, 1.March(2025).At(12, 29));
        DateTimeRange atOccurrence = new(start, occurrence);

        // Act
        IEnumerable<DateTime> before = beforeOccurrence.GetOccurrences(RecurrenceType.Yearly, LeapDayBehavior.March1);
        IEnumerable<DateTime> at = atOccurrence.GetOccurrences(RecurrenceType.Yearly, LeapDayBehavior.March1);

        // Assert
        before.Should().Equal(start);
        at.Should().Equal(start, occurrence);
    }

    [Fact]
    public void Next_leap_year_behavior_skips_century_years_that_are_not_leap_years()
    {
        // Arrange
        DateTime start = 29.February(2096).At(12, 30);
        DateTime end = 29.February(2104).At(12, 30);
        DateTimeRange range = new(start, end);

        // Act
        IEnumerable<DateTime> occurrences = range.GetOccurrences(RecurrenceType.Yearly, LeapDayBehavior.NextLeapYear);

        // Assert
        occurrences.Should().Equal(start, end);
    }

    [Theory]
    [InlineData(LeapDayBehavior.February28)]
    [InlineData(LeapDayBehavior.March1)]
    [InlineData(LeapDayBehavior.NextLeapYear)]
    public void Leap_day_behavior_does_not_change_other_recurrences(LeapDayBehavior behavior)
    {
        // Arrange
        DateTime start = 29.February(2024).At(12, 30);
        DateTime end = 29.April(2024).At(12, 30);
        DateTimeRange range = new(start, end);

        // Act
        IEnumerable<DateTime> occurrences = range.GetOccurrences(RecurrenceType.Monthly, behavior);

        // Assert
        occurrences.Should().Equal(start, 29.March(2024).At(12, 30), end);
    }

    [Theory]
    [InlineData(LeapDayBehavior.February28)]
    [InlineData(LeapDayBehavior.March1)]
    [InlineData(LeapDayBehavior.NextLeapYear)]
    public void Leap_day_behavior_does_not_change_yearly_recurrences_on_other_dates(LeapDayBehavior behavior)
    {
        // Arrange
        DateOnly start = DateOnly.FromDateTime(28.February(2024));
        DateOnly end = DateOnly.FromDateTime(28.February(2026));
        DateOnlyRange range = new(start, end);

        // Act
        IEnumerable<DateOnly> occurrences = range.GetOccurrences(RecurrenceType.Yearly, behavior);

        // Assert
        occurrences.Should().Equal(start, DateOnly.FromDateTime(28.February(2025)), end);
    }

    [Fact]
    public void Invalid_leap_day_behavior_is_rejected_when_enumerated()
    {
        // Arrange
        DateTime start = 29.February(2024);
        DateOnly startDate = DateOnly.FromDateTime(start);
        LeapDayBehavior invalid = (LeapDayBehavior)99;

        // Act
        Action dateTimeAction = () => Recurrence.GetOccurrences(start, start, RecurrenceType.Yearly, invalid).ToArray();
        Action dateOnlyAction = () => Recurrence.GetOccurrences(startDate, startDate, RecurrenceType.Yearly, invalid).ToArray();

        // Assert
        dateTimeAction.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("leapDayBehavior");
        dateOnlyAction.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("leapDayBehavior");
    }

    [Theory]
    [InlineData(RecurrenceType.Daily)]
    [InlineData(RecurrenceType.Weekly)]
    [InlineData(RecurrenceType.Monthly)]
    [InlineData(RecurrenceType.Yearly)]
    public void DateOnly_occurrences_stop_at_the_maximum_date(RecurrenceType type)
    {
        // Arrange
        DateOnly start = DateOnly.MaxValue.AddDays(-1);
        DateOnly[] expected = type == RecurrenceType.Daily ? [start, DateOnly.MaxValue] : [start];

        // Act
        IEnumerable<DateOnly> occurrences = Recurrence.GetOccurrences(start, DateOnly.MaxValue, type);

        // Assert
        occurrences.Should().Equal(expected);
    }

    [Theory]
    [InlineData(RecurrenceType.Hourly)]
    [InlineData(RecurrenceType.Daily)]
    [InlineData(RecurrenceType.Weekly)]
    [InlineData(RecurrenceType.Monthly)]
    [InlineData(RecurrenceType.Yearly)]
    public void DateTime_occurrences_stop_at_the_maximum_value(RecurrenceType type)
    {
        // Arrange
        DateTime start = DateTime.MaxValue.AddMinutes(-30);
        DateTimeRange range = new(start, DateTime.MaxValue);

        // Act
        IEnumerable<DateTime> fromRecurrence = Recurrence.GetOccurrences(start, DateTime.MaxValue, type);
        IEnumerable<DateTime> fromRange = range.GetOccurrences(type);

        // Assert
        fromRecurrence.Should().Equal(start);
        fromRange.Should().Equal(start);
    }

}
