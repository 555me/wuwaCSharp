using System;

namespace CSharpScript.Game.Module.PhantomArena.Battle;

public readonly struct EPhantomBattleHeadAnim : IEquatable<EPhantomBattleHeadAnim>
{
	private readonly string _Value;

	public static readonly EPhantomBattleHeadAnim FactorMeShow = new EPhantomBattleHeadAnim("LightShowRight");

	public static readonly EPhantomBattleHeadAnim FactorOtherShow = new EPhantomBattleHeadAnim("LightShowLeft");

	public static readonly EPhantomBattleHeadAnim DamageAccumulate = new EPhantomBattleHeadAnim("DamageAccumulate");

	public static readonly EPhantomBattleHeadAnim Damage = new EPhantomBattleHeadAnim("Damage");

	public static readonly EPhantomBattleHeadAnim DamageNPC = new EPhantomBattleHeadAnim("DamageNPC");

	public static readonly EPhantomBattleHeadAnim Kill = new EPhantomBattleHeadAnim("Kill");

	public static readonly EPhantomBattleHeadAnim Hit = new EPhantomBattleHeadAnim("Hit");

	private EPhantomBattleHeadAnim(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EPhantomBattleHeadAnim other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EPhantomBattleHeadAnim other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EPhantomBattleHeadAnim left, EPhantomBattleHeadAnim right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EPhantomBattleHeadAnim left, EPhantomBattleHeadAnim right)
	{
		return !left.Equals(right);
	}
}
