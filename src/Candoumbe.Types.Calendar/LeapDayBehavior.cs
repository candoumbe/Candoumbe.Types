// "Copyright (c) Cyrille NDOUMBE.
// Licenced under GNU General Public Licence, version 3.0"

namespace Candoumbe.Types.Calendar;

/// <summary>
/// Determines how a yearly recurrence starting on February 29 handles non-leap years.
/// </summary>
public enum LeapDayBehavior
{
    /// <summary>Use February 28 in non-leap years.</summary>
    February28,

    /// <summary>Use March 1 in non-leap years.</summary>
    March1,

    /// <summary>Skip non-leap years.</summary>
    NextLeapYear
}
