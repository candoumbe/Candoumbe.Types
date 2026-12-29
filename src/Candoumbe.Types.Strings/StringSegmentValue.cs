using System;

namespace Candoumbe.Types.Strings;

/// <summary>
/// A string or memory segment accepted by the multi-segment <see cref="StringSegmentLinkedList"/> constructor.
/// </summary>
/// <remarks>The original backing storage is retained without copying.</remarks>
public readonly struct StringSegmentValue
{
    private readonly ReadOnlyMemory<char> _value;

    private StringSegmentValue(ReadOnlyMemory<char> value) => _value = value;

    internal ReadOnlyMemory<char> Value => _value;

    /// <summary>Converts a string to a segment.</summary>
    public static implicit operator StringSegmentValue(string value) => new(value.AsMemory());

    /// <summary>Converts memory to a segment.</summary>
    public static implicit operator StringSegmentValue(ReadOnlyMemory<char> value) => new(value);
}
