using System;

public readonly struct ETextKey : IEquatable<ETextKey>
{
	private readonly string _Value;

	public static readonly ETextKey VisionIdentifyLock = new ETextKey("VisionIdentifyLock");

	public static readonly ETextKey VisionRefineNotOpen = new ETextKey("Text_PhantomRefineNotOpen_Text");

	public static readonly ETextKey VisionRefineConditionUnfit = new ETextKey("Text_PhantomRefineConditionUnfit_Text");

	private ETextKey(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(ETextKey other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is ETextKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ETextKey left, ETextKey right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ETextKey left, ETextKey right)
	{
		return !left.Equals(right);
	}
}
