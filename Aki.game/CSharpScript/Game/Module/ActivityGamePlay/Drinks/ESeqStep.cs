using System;

namespace CSharpScript.Game.Module.ActivityGamePlay.Drinks;

public readonly struct ESeqStep : IEquatable<ESeqStep>
{
	private readonly string _Value;

	public static readonly ESeqStep Begin = new ESeqStep("A");

	public static readonly ESeqStep DrinksStart = new ESeqStep("B");

	public static readonly ESeqStep DrinkQTE1End = new ESeqStep("C");

	public static readonly ESeqStep DrinkQTE2End = new ESeqStep("D");

	public static readonly ESeqStep DrinkQTE3End = new ESeqStep("E");

	public static readonly ESeqStep BatchingEnd = new ESeqStep("F");

	public static readonly ESeqStep ShakeEnd = new ESeqStep("G");

	public static readonly ESeqStep ShowEnd = new ESeqStep("H");

	private ESeqStep(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(ESeqStep other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ESeqStep other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ESeqStep left, ESeqStep right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ESeqStep left, ESeqStep right)
	{
		return !left.Equals(right);
	}

	public static implicit operator string(ESeqStep step)
	{
		return step._Value;
	}
}
