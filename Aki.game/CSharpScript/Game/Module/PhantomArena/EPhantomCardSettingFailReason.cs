using System;

namespace CSharpScript.Game.Module.PhantomArena;

public readonly struct EPhantomCardSettingFailReason : IEquatable<EPhantomCardSettingFailReason>
{
	private readonly string _Value;

	public static readonly EPhantomCardSettingFailReason None = new EPhantomCardSettingFailReason("");

	public static readonly EPhantomCardSettingFailReason CardLock = new EPhantomCardSettingFailReason("");

	public static readonly EPhantomCardSettingFailReason CantDragToRecycle = new EPhantomCardSettingFailReason("PhantomBattle_1047");

	public static readonly EPhantomCardSettingFailReason SettingLimit = new EPhantomCardSettingFailReason("PhantomBattle_1048");

	public static readonly EPhantomCardSettingFailReason EvolveNumLimit = new EPhantomCardSettingFailReason("PhantomBattle_1049");

	public static readonly EPhantomCardSettingFailReason EvolveOneCostLimit = new EPhantomCardSettingFailReason("PhantomBattle_1050");

	public static readonly EPhantomCardSettingFailReason NotEnoughCost = new EPhantomCardSettingFailReason("PhantomBattle_1051");

	public static readonly EPhantomCardSettingFailReason EvolveThreeCostLimit = new EPhantomCardSettingFailReason("PhantomBattle_1062");

	public static readonly EPhantomCardSettingFailReason NotHasActiveSkill = new EPhantomCardSettingFailReason("PhantomBattle_1064");

	public static readonly EPhantomCardSettingFailReason FourCostCantEvolve = new EPhantomCardSettingFailReason("PhantomBattle_1126");

	public static readonly EPhantomCardSettingFailReason FourCostCantBeEvolved = new EPhantomCardSettingFailReason("PhantomBattle_1127");

	public static readonly EPhantomCardSettingFailReason OneCostCantEvolveOther = new EPhantomCardSettingFailReason("PhantomBattle_1130");

	public static readonly EPhantomCardSettingFailReason ThreeCostCantEvolveOther = new EPhantomCardSettingFailReason("PhantomBattle_1128");

	public static readonly EPhantomCardSettingFailReason CantDragMonsterToFunctional = new EPhantomCardSettingFailReason("PhantomBattle_1065");

	public static readonly EPhantomCardSettingFailReason CantDragMonsterByThreeCost = new EPhantomCardSettingFailReason("PhantomBattle_1066");

	public static readonly EPhantomCardSettingFailReason ExistCard = new EPhantomCardSettingFailReason("");

	public static readonly EPhantomCardSettingFailReason FieldCantDragToMonster = new EPhantomCardSettingFailReason("PhantomBattle_1134");

	public static readonly EPhantomCardSettingFailReason FieldCantDragToRecycle = new EPhantomCardSettingFailReason("PhantomBattle_1135");

	public static readonly EPhantomCardSettingFailReason ToolCantDragToFunctional = new EPhantomCardSettingFailReason("PhantomBattle_1180");

	public static readonly EPhantomCardSettingFailReason ToolCantEvolve = new EPhantomCardSettingFailReason("PhantomBattle_1181");

	public static readonly EPhantomCardSettingFailReason WaitBattleSlotIndex = new EPhantomCardSettingFailReason("");

	private EPhantomCardSettingFailReason(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EPhantomCardSettingFailReason other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is EPhantomCardSettingFailReason other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EPhantomCardSettingFailReason left, EPhantomCardSettingFailReason right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EPhantomCardSettingFailReason left, EPhantomCardSettingFailReason right)
	{
		return !left.Equals(right);
	}
}
