using System;

namespace CSharpScript.Game.Module.PhantomArena;

public readonly struct EPhantomArenaTextId : IEquatable<EPhantomArenaTextId>
{
	private readonly string _Value;

	public static readonly EPhantomArenaTextId TextExp = new EPhantomArenaTextId("PhantomBattle_1152");

	public static readonly EPhantomArenaTextId TextEntranceTitle = new EPhantomArenaTextId("PhantomBattle_1151");

	public static readonly EPhantomArenaTextId TextRewardProgress = new EPhantomArenaTextId("PhantomBattle_1153");

	public static readonly EPhantomArenaTextId TextFirstPassRewardTitle = new EPhantomArenaTextId("PhantomBattle_1154");

	public static readonly EPhantomArenaTextId TextReChallengeRewardTitle = new EPhantomArenaTextId("PhantomBattle_1155");

	public static readonly EPhantomArenaTextId TextChallengeProgressNormal = new EPhantomArenaTextId("PhantomBattle_1159");

	public static readonly EPhantomArenaTextId TextChallengeProgressSelect = new EPhantomArenaTextId("PhantomBattle_1160");

	public static readonly EPhantomArenaTextId TextMysteryNpcName = new EPhantomArenaTextId("PhantomBattle_1164");

	public static readonly EPhantomArenaTextId TextMysteryNpcDesc = new EPhantomArenaTextId("PhantomBattle_1165");

	public static readonly EPhantomArenaTextId TextGuideQuestTip = new EPhantomArenaTextId("PhantomBattle_1182");

	public static readonly EPhantomArenaTextId TextGotoQuest = new EPhantomArenaTextId("PhantomBattle_1183");

	private EPhantomArenaTextId(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EPhantomArenaTextId other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is EPhantomArenaTextId other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EPhantomArenaTextId left, EPhantomArenaTextId right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EPhantomArenaTextId left, EPhantomArenaTextId right)
	{
		return !left.Equals(right);
	}
}
