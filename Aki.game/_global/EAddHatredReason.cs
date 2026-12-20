using System;

public readonly struct EAddHatredReason : IEquatable<EAddHatredReason>
{
	private readonly string _Value;

	public const string None_Value = "None";

	public static readonly EAddHatredReason None = new EAddHatredReason("None");

	public const string Damage_Value = "Damage";

	public static readonly EAddHatredReason Damage = new EAddHatredReason("Damage");

	public const string Taunt_Value = "Taunt";

	public static readonly EAddHatredReason Taunt = new EAddHatredReason("Taunt");

	public const string Area_Value = "Area";

	public static readonly EAddHatredReason Area = new EAddHatredReason("Area");

	public const string ChangeRole_Value = "ChangeRole";

	public static readonly EAddHatredReason ChangeRole = new EAddHatredReason("ChangeRole");

	public const string VisionMorphBegin_Value = "VisionMorphBegin";

	public static readonly EAddHatredReason VisionMorphBegin = new EAddHatredReason("VisionMorphBegin");

	public const string VisionMorphEnd_Value = "VisionMorphEnd";

	public static readonly EAddHatredReason VisionMorphEnd = new EAddHatredReason("VisionMorphEnd");

	public const string Blueprint_Value = "Blueprint";

	public static readonly EAddHatredReason Blueprint = new EAddHatredReason("Blueprint");

	public const string Shared_Value = "Shared";

	public static readonly EAddHatredReason Shared = new EAddHatredReason("Shared");

	public const string SyncFromPlayer_Value = "SyncFromPlayer";

	public static readonly EAddHatredReason SyncFromPlayer = new EAddHatredReason("SyncFromPlayer");

	private EAddHatredReason(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EAddHatredReason other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is EAddHatredReason other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EAddHatredReason left, EAddHatredReason right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EAddHatredReason left, EAddHatredReason right)
	{
		return !left.Equals(right);
	}
}
