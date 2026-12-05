using System;

public readonly struct EMapTravelAnim : IEquatable<EMapTravelAnim>
{
	private readonly string _Value;

	public static readonly EMapTravelAnim AniOpen = new EMapTravelAnim("AniOpen");

	public static readonly EMapTravelAnim AniClose = new EMapTravelAnim("AniClose");

	private EMapTravelAnim(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EMapTravelAnim other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EMapTravelAnim other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EMapTravelAnim left, EMapTravelAnim right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EMapTravelAnim left, EMapTravelAnim right)
	{
		return !left.Equals(right);
	}
}
