// "Copyright (c) Cyrille NDOUMBE.
// Licenced under GNU General Public Licence, version 3.0"

using System;
using System.Collections.Generic;
using Bogus;
using Candoumbe.Types.Calendar.UnitTests.Helpers;
using FluentAssertions;
using FluentAssertions.Extensions;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Xunit;
using Xunit.Abstractions;
using Xunit.Categories;

namespace Candoumbe.Types.Calendar.UnitTests;
[UnitTest]
public class DateOnlyRangeTests(ITestOutputHelper outputHelper)
{
    private static readonly Faker s_faker = new();

    [Fact]
    public void GetOccurrences_should_include_inclusive_bounds_for_weekly_recurrence()
    {
        // Arrange
        DateOnlyRange range = new(new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 22));

        // Act
        IEnumerable<DateOnly> occurrences = range.GetOccurrences(RecurrenceType.Weekly);

        // Assert
        occurrences.Should()
                   .Equal(
                       new DateOnly(2024, 1, 1),
                       new DateOnly(2024, 1, 8),
                       new DateOnly(2024, 1, 15),
                       new DateOnly(2024, 1, 22));
    }

    [Fact]
    public void GetOccurrences_should_support_monthly_recurrence()
    {
        // Arrange
        DateOnlyRange range = new(new DateOnly(2024, 1, 31), new DateOnly(2024, 4, 30));

        // Act
        IEnumerable<DateOnly> occurrences = range.GetOccurrences(RecurrenceType.Monthly);

        // Assert
        occurrences.Should()
                   .Equal(
                       new DateOnly(2024, 1, 31),
                       new DateOnly(2024, 2, 29),
                       new DateOnly(2024, 3, 31),
                       new DateOnly(2024, 4, 30));
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_start_gt_end_Constructor_should_feed_Properties_accordingly(DateOnly start)
    {
        // Arrange
        DateOnly end = start.AddDays(1);

        // Act
        Action action = () => _ = new DateOnlyRange(start: end, end: start);

        // Assert
        action.Should().Throw<ArgumentOutOfRangeException>("start cannot be greater than end")
                       .Where(ex => !string.IsNullOrWhiteSpace(ex.Message))
                       .Where(ex => !string.IsNullOrWhiteSpace(ex.ParamName));
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_start_and_end_Constructor_should_feed_Properties_accordingly(DateOnly start)
    {
        // Arrange
        DateOnly end = s_faker.Date.FutureDateOnly(refDate: start);

        // Act
        DateOnlyRange range = new(start, end);

        // Assert
        range.Start.Should().Be(start);
        range.End.Should().Be(end);
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_two_non_empty_DateOnlyRange_that_are_equals_Overlaps_should_return_true(DateOnly reference)
    {
        // Arrange
        DateOnly end = reference;
        DateOnly start = s_faker.Date.RecentDateOnly(refDate: reference);

        DateOnlyRange first = new(start, end);
        DateOnlyRange other = new(start, end);

        // Act
        bool overlaps = first.Overlaps(other);

        // Assert
        overlaps.Should()
                .BeTrue("Two DateOnly ranges that are equal overlaps");
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public Property Given_two_DateOnlyRange_instances_Overlaps_should_be_symmetric(DateOnlyRange left, DateOnlyRange right)
    {
        outputHelper.WriteLine($"{nameof(left)}: {left}");
        outputHelper.WriteLine($"{nameof(right)}: {right}");

        return (left.Overlaps(right) == right.Overlaps(left)).ToProperty();
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_two_non_empty_DateOnlyRange_instances_when_first_ends_where_other_starts_Abuts_should_return_true(NonNull<DateOnlyRange> nonNullLeft, NonNull<DateOnlyRange> nonNullRight)
    {
        // Arrange
        DateOnlyRange left = nonNullLeft.Item;
        DateOnlyRange right = nonNullRight.Item;

        // Act
        bool isContiguous = left.IsContiguousWith(right);

        // Assert
        isContiguous.Should()
                    .Be(left.Start == right.End || right.Start == left.End);
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public Property Given_two_DateOnlyRange_instances_IsContiguous_should_be_symmetric(DateOnlyRange left, DateOnlyRange right)
    {
        outputHelper.WriteLine($"{nameof(left)}: {left}");
        outputHelper.WriteLine($"{nameof(right)}: {right}");

        return (left.IsContiguousWith(right) == right.IsContiguousWith(left)).ToProperty();
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_DateOnlyRange_instance_When_Start_eq_End_IsEmpty_should_be_True(DateOnly reference)
    {
        // Arrange
        DateOnlyRange current = new(reference, reference);

        // Act
        bool isEmpty = current.IsEmpty();

        // Assert
        isEmpty.Should()
               .BeTrue();
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_DateOnly_value_UpTo_should_build_a_DateOnlyRange_up_to_that_value(DateOnly reference)
    {
        // Act
        DateOnlyRange range = DateOnlyRange.UpTo(reference);

        // Assert
        range.Start.Should()
                   .Be(DateOnly.MinValue);
        range.End.Should()
                 .Be(reference);
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_DateOnly_value_DownTo_should_build_a_DateOnlyRange_down_to_that_value(DateOnly reference)
    {
        // Act
        DateOnlyRange range = DateOnlyRange.DownTo(reference);

        // Assert
        range.Start.Should()
                   .Be(reference);
        range.End.Should()
                 .Be(DateOnly.MaxValue);
    }

    public static IEnumerable<object[]> OverlapsCases
    {
        get
        {
            /* 
             * first: |---------------|
             * other:         |---------------| 
             */
            yield return
            [
                new DateOnlyRange(DateOnly.FromDateTime(1.April(1832)), DateOnly.FromDateTime(5.April(1945))),
                new DateOnlyRange(DateOnly.FromDateTime(3.April(1888)), DateOnly.FromDateTime(5.April(1950))),
                true
            ];

            /* 
             * first: |---------------|
             * other:                     |---------------| 
             */
            yield return
            [
                new DateOnlyRange(DateOnly.FromDateTime(1.April(1832)), DateOnly.FromDateTime(5.April(1945))),
                new DateOnlyRange(DateOnly.FromDateTime(3.July(1970)), DateOnly.FromDateTime(5.April(1980))),
                false
            ];

            /* 
             * first: |---------------|
             * other:                 |---------------| 
             */
            yield return
            [
                new DateOnlyRange(DateOnly.FromDateTime(1.April(1832)), DateOnly.FromDateTime(5.April(1945))),
                new DateOnlyRange(DateOnly.FromDateTime(5.April(1945)), DateOnly.FromDateTime(5.April(1950))),
                false
            ];

            /* 
             * first:         |--------|
             * other:      |---------------| 
             */
            yield return
            [
                new DateOnlyRange(DateOnly.FromDateTime(1.April(1832)), DateOnly.FromDateTime(5.April(1945))),
                new DateOnlyRange(DateOnly.FromDateTime(14.July(1789)), DateOnly.FromDateTime(5.April(1950))),
                true
            ];

            /* 
             * first:         |--------|
             * other is null :
             */
            yield return
            [
                new DateOnlyRange(DateOnly.FromDateTime(1.April(1832)), DateOnly.FromDateTime(5.April(1945))),
                null,
                false
            ];
        }
    }

    [Theory]
    [MemberData(nameof(OverlapsCases))]
    public void Given_two_instances_Overlaps_should_behave_as_expected(DateOnlyRange left, DateOnlyRange right, bool expected)
    {
        // Act
        bool actual = left.Overlaps(right);

        // Assert
        actual.Should().Be(expected);
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public Property Overlaps_should_be_symmetric(DateOnlyRange left, DateOnlyRange right)
        => (left.Overlaps(right) == right.Overlaps(left)).ToProperty();

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_AllTime_when_testing_overlap_with_any_other_DateOnlyRange_Overlaps_should_be_true(DateOnlyRange other)
    {
        // Act
        bool actual = DateOnlyRange.Infinite.Overlaps(other);

        // Assert
        actual.Should()
              .BeTrue($"{nameof(DateOnlyRange.Infinite)} range overlaps every other {nameof(DateOnlyRange)}s");
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public Property Given_a_range_When_testing_against_a_DateOnly_that_is_between_lower_and_upper_bound_Then_Overlaps_should_return_true(NonNull<DateOnlyRange> rangeGenerator)
    {
        // Arrange
        DateOnlyRange range = rangeGenerator.Item;
        DateOnly value = s_faker.Date.BetweenDateOnly(range.Start, range.Start);

        // Assert
        return range.Overlaps(value).ToProperty();
    }

    public static TheoryData<DateOnlyRange, DateOnlyRange, DateOnlyRange> MergeCases
    {
        get
        {
            return new TheoryData<DateOnlyRange, DateOnlyRange, DateOnlyRange>()
            {
                /*
                 * current   : |---------------|
                 * other     :         |---------------|
                 * expected  : |-----------------------|
                 */

                {
                    new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(6.January(1990))),
                    new DateOnlyRange(DateOnly.FromDateTime(4.January(1990)), DateOnly.FromDateTime(8.January(1990))),
                    new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(8.January(1990)))
                },
                /*
                 * current   :         |---------------|
                 * other     : |---------------|
                 * expected  : |-----------------------|
                 */
                {
                    new DateOnlyRange(DateOnly.FromDateTime(4.January(1990)), DateOnly.FromDateTime(8.January(1990))),
                    new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(6.January(1990))),
                    new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(8.January(1990)))
                },
                /*
                 * current   :                 |---------------|
                 * other     : |---------------|
                 * expected  : |-------------------------------|
                 */

                {
                    new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(6.January(1990))),
                    new DateOnlyRange(DateOnly.FromDateTime(6.January(1990)), DateOnly.FromDateTime(8.January(1990))),
                    new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(8.January(1990)))
                },
                /*
                 * current     : |---------------|
                 * other       :                 |---------------|
                 * expected    : |-------------------------------|
                 */
                {
                    new DateOnlyRange(DateOnly.FromDateTime(6.January(1990)), DateOnly.FromDateTime(8.January(1990))),
                    new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(6.January(1990))),
                    new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(8.January(1990)))
                },
                /*
                 * current     : |---------------------|
                 * other       :         |---------|
                 * expected    : |---------------------|
                 */
                {
                    new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(6.January(1990))),
                    new DateOnlyRange(DateOnly.FromDateTime(3.January(1990)), DateOnly.FromDateTime(5.January(1990))),
                    new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(6.January(1990)))
                },
                /*
                 * current     : ---------------------
                 * other       :         |---------|
                 * expected    : ---------------------
                 */
                {
                    DateOnlyRange.Infinite,
                    new DateOnlyRange(DateOnly.FromDateTime(3.January(1990)), DateOnly.FromDateTime(5.January(1990))),
                    DateOnlyRange.Infinite
                }
            };
        }
    }

    [Theory]
    [MemberData(nameof(MergeCases))]
    public void Given_two_instances_Merge_should_behave_as_expected(DateOnlyRange current, DateOnlyRange other, DateOnlyRange expected)
    {
        // Act
        DateOnlyRange actual = current.Merge(other);
        outputHelper.WriteLine($"Result: {actual}");

        // Assert
        actual.Should().Be(expected);
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_non_empty_TimeOnlyRange_When_merging_with_empty_range_Merge_should_returns_the_non_empty_range(DateOnlyRange range, DateOnly date)
    {
        // Arrange
        DateOnlyRange empty = new(date, date);

        // Act
        DateOnlyRange union = range.Merge(empty);

        // Assert
        union.Should().Be(range);
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_non_empty_TimeOnlyRange_When_merging_with_an_other_TimeOnlyRange_that_does_not_overlaps_nor_is_contiguous_Merge_should_throw_InvalidOperationException(DateOnly date)
    {
        // Arrange
        DateOnlyRange left = new(date.AddDays(1), s_faker.Date.FutureDateOnly(refDate: date.AddDays(2)));
        DateOnlyRange right = new(s_faker.Date.RecentDateOnly(refDate: date.AddDays(-2)), date.AddDays(-1));

        outputHelper.WriteLine($"{nameof(left)} : {left}");
        outputHelper.WriteLine($"{nameof(right)} : {right}");

        // Act
        Action callingUnionWhenLeftAndRightDontOverlapsAndAreNotContiguous = () => left.Merge(right);

        // Assert
        callingUnionWhenLeftAndRightDontOverlapsAndAreNotContiguous.Should()
                                                                   .Throw<InvalidOperationException>()
                                                                   .Which.Message.Should()
                                                                   .NotBeNullOrWhiteSpace();
    }

    public static IEnumerable<object[]> IntersectCases
    {
        get
        {
            /*
             * current  :     |
             * other    :  |
             * expected :  |
             */
            yield return
            [
                DateOnlyRange.Empty,
                DateOnlyRange.Empty,
                DateOnlyRange.Empty
            ];

            /*
             * current   :  |-----------|
             * other     :          |------------|
             * expected  :          |---|
             */
            yield return
            [
                new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(6.January(1990))),
                new DateOnlyRange(DateOnly.FromDateTime(4.January(1990)), DateOnly.FromDateTime(8.February(1990))),
                new DateOnlyRange(DateOnly.FromDateTime(4.January(1990)), DateOnly.FromDateTime(6.January(1990)))
            ];

            /*
             * current   :          |------------|
             * other     :  |-----------|
             * expected  :          |---|
             */
            yield return
            [
                new DateOnlyRange(DateOnly.FromDateTime(3.January(1990)), DateOnly.FromDateTime(5.January(1990))),
                new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(4.January(1990))),
                new DateOnlyRange(DateOnly.FromDateTime(3.January(1990)), DateOnly.FromDateTime(4.January(1990)))
            ];

            /*
             * current   :  |-----------|
             * other     :      |-----|
             * expected  :      |-----|
             */
            yield return
            [
                new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(6.January(1990))),
                new DateOnlyRange(DateOnly.FromDateTime(3.January(1990)), DateOnly.FromDateTime(5.January(1990))),
                new DateOnlyRange(DateOnly.FromDateTime(3.January(1990)), DateOnly.FromDateTime(5.January(1990)))
            ];

            /*
             * current   :  |----|
             * other     :          |------------|
             * expected  :  |
             */
            yield return
            [
                new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(6.January(1990))),
                new DateOnlyRange(DateOnly.FromDateTime(18.February(1990)), DateOnly.FromDateTime(25.July(1990))),
                DateOnlyRange.Empty
            ];

            /*
             * current   :  |----|
             * other     :  ----------------------
             * expected  :  |----|
             */
            yield return
            [
                new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(6.January(1990))),
                DateOnlyRange.Infinite,
                new DateOnlyRange(DateOnly.FromDateTime(1.January(1990)), DateOnly.FromDateTime(6.January(1990)))
            ];
        }
    }

    [Theory]
    [MemberData(nameof(IntersectCases))]
    public void Given_two_instances_Intersect_should_return_the_intersection(DateOnlyRange current, DateOnlyRange other, DateOnlyRange expected)
    {
        // Act
        DateOnlyRange intersection = current.Intersect(other);

        // Assert
        intersection.Should()
                    .NotBeNull().And
                    .Be(expected);
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public Property Intersect_should_be_symmetric(DateOnlyRange left, DateOnlyRange right)
        => (left.Intersect(right) == right.Intersect(left)).ToProperty();

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Empty_should_be_the_neutral_element_of_DateOnlyRange(DateOnlyRange range)
    {
        // Act
        DateOnlyRange result = range.Merge(DateOnlyRange.Empty);

        // Assert
        result.Should()
              .Be(range);
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_DateOnlyRange_is_empty_When_value_is_empty_and_matches_Overlaps_should_returns_true(DateOnly date)
    {
        // Arrange
        DateOnlyRange empty = DateOnlyRange.Empty;

        // Act
        bool actual = empty.Overlaps(date);

        // Assert
        actual.Should().Be(empty.Start == date);
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_DateOnlyRange_is_infinite_When_value_anything_Then_Overlaps_should_returns_true(DateOnly date)
    {
        // Act
        bool actual = DateOnlyRange.Infinite.Overlaps(date);

        // Assert
        actual.Should().BeTrue($"The {nameof(DateOnlyRange.Infinite)} 7678333contains all {nameof(DateOnly)} values");
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_DateOnlyRange_is_not_empty_and_not_infinite_When_value_is_between_Start_and_End_Then_Contains_should_returns_true(DateOnly date)
    {
        // Arrange
        DateOnly start = s_faker.PickRandom(s_faker.Date.RecentDateOnly(refDate: date),
                                          s_faker.Date.PastDateOnly(refDate: date));

        DateOnly end = s_faker.PickRandom(s_faker.Date.SoonDateOnly(refDate: date),
                                        s_faker.Date.FutureDateOnly(refDate: date));

        DateOnlyRange dateRange = (start == end) switch
        {
            true => new DateOnlyRange(start.AddDays(-1), end.AddDays(1)),
            _ => new DateOnlyRange(start, end)
        };

        // Act
        bool actual = dateRange.Overlaps(date);

        // Assert
        actual.Should().BeTrue($"{dateRange} contains {date} value");
    }

    [Fact]
    public void Given_DateOnlyRange_is_not_empty_and_not_infinite_When_value_is_not_between_Start_and_End_Then_Contains_should_returns_false()
    {
        // Arrange
        DateOnly start = DateOnly.FromDateTime(12.July(2012));
        DateOnly end = DateOnly.FromDateTime(16.July(2012));

        DateOnlyRange dateRange = new(start, end);

        DateOnly value = s_faker.PickRandom(s_faker.Date.RecentDateOnly(refDate: start.AddDays(-1)),
                                          s_faker.Date.PastDateOnly(refDate: start.AddDays(-1)),
                                          s_faker.Date.SoonDateOnly(refDate: end.AddDays(1)),
                                          s_faker.Date.FutureDateOnly(refDate: end.AddDays(1)));

        // Act
        bool actual = dateRange.Overlaps(value);

        // Assert
        actual.Should().BeFalse($"{dateRange} does not contains {value} value");
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_current_instance_is_not_null_When_comparing_to_null_Then_result_should_be_negative(NonNull<DateOnlyRange> rangeGenerator)
    {
        // Arrange
        DateOnlyRange range = rangeGenerator.Item;

        // Act
        int actual = range.CompareTo(null);

        // Assert
        actual.Should().Be(-1);
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_current_instance_is_not_null_When_comparing_to_itself_Then_result_should_be_zero(NonNull<DateOnlyRange> rangeGenerator)
    {
        // Arrange
        DateOnlyRange range = rangeGenerator.Item;

        // Act
        int actual = range.CompareTo(range);

        // Assert
        actual.Should().Be(0);
    }

    [Property(Arbitrary = [typeof(ValueGenerators)])]
    public void Given_two_ranges_non_null_left_and_right_When_left_is_before_right_Then_Compare_should_return_minus_one()
    {
        // Arrange
        DateOnly reference = s_faker.Date.FutureDateOnly();
        DateOnlyRange left = new(s_faker.Date.PastDateOnly(refDate: reference), s_faker.Date.FutureDateOnly(refDate: reference));

        DateOnly rightStart = s_faker.Date.FutureDateOnly(refDate: reference);
        DateOnlyRange right = new(rightStart, s_faker.Date.FutureDateOnly(refDate: rightStart));

        outputHelper.WriteLine($"left is {left}");
        outputHelper.WriteLine($"right is {right}");

        // Act
        int actual = left.CompareTo(right);

        // Assert
        actual.Should().Be(-1, $"{nameof(left)} starts before {nameof(right)}");
    }
}