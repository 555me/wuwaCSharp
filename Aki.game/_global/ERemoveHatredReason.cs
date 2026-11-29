using System;

public readonly struct ERemoveHatredReason : IEquatable<ERemoveHatredReason>
{
	private readonly string _Value;

	public const string MinAreaTimer_Value = "MinAreaTimer";

	public static readonly ERemoveHatredReason MinAreaTimer = new ERemoveHatredReason("MinAreaTimer");

	public const string MaxArea_Value = "MaxArea";

	public static readonly ERemoveHatredReason MaxArea = new ERemoveHatredReason("MaxArea");

	public const string InActive_Value = "InActive";

	public static readonly ERemoveHatredReason InActive = new ERemoveHatredReason("InActive");

	public const string Clear_Value = "Clear";

	public static readonly ERemoveHatredReason Clear = new ERemoveHatredReason("Clear");

	public const string ForceChanged_Value = "ForceChanged";

	public static readonly ERemoveHatredReason ForceChanged = new ERemoveHatredReason("ForceChanged");

	public const string ChangeCamp_Value = "ChangeCamp";

	public static readonly ERemoveHatredReason ChangeCamp = new ERemoveHatredReason("ChangeCamp");

	public const string Dead_Value = "Dead";

	public static readonly ERemoveHatredReason Dead = new ERemoveHatredReason("Dead");

	public const string NotInSameRegion_Value = "NotInSameRegion";

	public static readonly ERemoveHatredReason NotInSameRegion = new ERemoveHatredReason("NotInSameRegion");

	private ERemoveHatredReason(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(ERemoveHatredReason other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ERemoveHatredReason other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ERemoveHatredReason left, ERemoveHatredReason right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ERemoveHatredReason left, ERemoveHatredReason right)
	{
		return !left.Equals(right);
	}
}
