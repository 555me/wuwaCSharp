using System;

public readonly struct ENpcBlackBoardKeys : IEquatable<ENpcBlackBoardKeys>
{
	public readonly string Value;

	public const string ActiveAction_Value = "ActiveAction";

	public static readonly ENpcBlackBoardKeys ActiveAction = new ENpcBlackBoardKeys("ActiveAction");

	public const string TargetMontageName_Value = "TargetMontageName";

	public static readonly ENpcBlackBoardKeys TargetMontageName = new ENpcBlackBoardKeys("TargetMontageName");

	public const string MonsterCount_Value = "MonsterCount";

	public static readonly ENpcBlackBoardKeys MonsterCount = new ENpcBlackBoardKeys("MonsterCount");

	public const string NearerPlayerId_Value = "NearerPlayerId";

	public static readonly ENpcBlackBoardKeys NearerPlayerId = new ENpcBlackBoardKeys("NearerPlayerId");

	public const string NeutralCount_Value = "NeutralCount";

	public static readonly ENpcBlackBoardKeys NeutralCount = new ENpcBlackBoardKeys("NeutralCount");

	private ENpcBlackBoardKeys(string value)
	{
		Value = value;
	}

	public override string ToString()
	{
		return Value;
	}

	public bool Equals(ENpcBlackBoardKeys other)
	{
		return Value == other.Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ENpcBlackBoardKeys other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ENpcBlackBoardKeys left, ENpcBlackBoardKeys right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ENpcBlackBoardKeys left, ENpcBlackBoardKeys right)
	{
		return !left.Equals(right);
	}
}
