using System;

public readonly struct EGuideFocusTextDir : IEquatable<EGuideFocusTextDir>
{
	private readonly string _value;

	public static readonly EGuideFocusTextDir Left = new EGuideFocusTextDir("L");

	public static readonly EGuideFocusTextDir Right = new EGuideFocusTextDir("R");

	public static readonly EGuideFocusTextDir Up = new EGuideFocusTextDir("U");

	public static readonly EGuideFocusTextDir Down = new EGuideFocusTextDir("D");

	public static readonly EGuideFocusTextDir CenterTop = new EGuideFocusTextDir("CT");

	public static readonly EGuideFocusTextDir Float = new EGuideFocusTextDir("FL");

	private EGuideFocusTextDir(string value)
	{
		_value = value;
	}

	public override string ToString()
	{
		return _value;
	}

	public bool Equals(EGuideFocusTextDir other)
	{
		return _value == other._value;
	}

	public static implicit operator string(EGuideFocusTextDir name)
	{
		return name._value;
	}

	public static explicit operator EGuideFocusTextDir(string value)
	{
		return new EGuideFocusTextDir(value);
	}
}
