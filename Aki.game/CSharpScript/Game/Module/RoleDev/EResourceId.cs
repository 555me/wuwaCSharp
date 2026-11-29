using System;

namespace CSharpScript.Game.Module.RoleDev;

public readonly struct EResourceId : IEquatable<EResourceId>
{
	private readonly string _Value;

	public static readonly EResourceId PlanRole = new EResourceId("UiItem_PlanRole");

	public static readonly EResourceId PlanWeapon = new EResourceId("UiItem_PlanWeapon");

	public static readonly EResourceId PlanVision = new EResourceId("UiItem_PlanVision");

	public static readonly EResourceId PlanSkill = new EResourceId("UiItem_PlanRoleSkill");

	private EResourceId(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EResourceId other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EResourceId other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EResourceId left, EResourceId right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EResourceId left, EResourceId right)
	{
		return !left.Equals(right);
	}
}
