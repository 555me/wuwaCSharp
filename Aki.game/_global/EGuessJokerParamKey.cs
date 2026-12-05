using System;

public readonly struct EGuessJokerParamKey : IEquatable<EGuessJokerParamKey>
{
	private readonly string _Value;

	public static readonly EGuessJokerParamKey GuessJokerCardMoveTime = new EGuessJokerParamKey("GuessJokerMoveCardTime");

	public static readonly EGuessJokerParamKey GuessJokerCardUpTime = new EGuessJokerParamKey("GuessJokerUpCardTime");

	public static readonly EGuessJokerParamKey GuessJokerCardRemoveTime = new EGuessJokerParamKey("GuessJokerRemoveCardTime");

	public static readonly EGuessJokerParamKey GuessJokerAiSkillConsiderTime = new EGuessJokerParamKey("GuessJokerAiSkillConsiderTime");

	public static readonly EGuessJokerParamKey GuessJokerPlayerSkillConsiderTime = new EGuessJokerParamKey("GuessJokerPlayerSkillConsiderTime");

	public static readonly EGuessJokerParamKey GuessJokerNpcDrawCardWaitTime = new EGuessJokerParamKey("GuessJokerNpcDrawCardTime");

	public static readonly EGuessJokerParamKey GuessJokerCheckCardTime = new EGuessJokerParamKey("GuessJokerCheckCardTime");

	public static readonly EGuessJokerParamKey GuessJokerCheckItemMoveTime = new EGuessJokerParamKey("GuessJokerCheckItemMoveTime");

	public static readonly EGuessJokerParamKey GuessJokerCheckItemStayTime = new EGuessJokerParamKey("GuessJokerCheckItemStayTime");

	public static readonly EGuessJokerParamKey GuessJokerMaxPerformTime = new EGuessJokerParamKey("GuessJokerMaxPerformTime");

	public static readonly EGuessJokerParamKey GuessJokerFloatTipTime = new EGuessJokerParamKey("GuessJokerFloatTipTime");

	public static readonly EGuessJokerParamKey GuessJokerLuhesiDrawCardWaitTime = new EGuessJokerParamKey("GuessJokerLuhesiDrawCardWaitTime");

	public static readonly EGuessJokerParamKey GuessJokerBeChooseAiCardCount = new EGuessJokerParamKey("GuessJokerBeChooseAiCardCount");

	public static readonly EGuessJokerParamKey GuessJokerBeDrawAiCardCount = new EGuessJokerParamKey("GuessJokerBeDrawAiCardCount");

	public static readonly EGuessJokerParamKey GuessJokerBeDrawPlayerCardCount = new EGuessJokerParamKey("GuessJokerBeDrawPlayerCardCount");

	public static readonly EGuessJokerParamKey GuessJokerDrawAiCardCount = new EGuessJokerParamKey("GuessJokerDrawAiCardCount");

	private EGuessJokerParamKey(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(EGuessJokerParamKey other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is EGuessJokerParamKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EGuessJokerParamKey left, EGuessJokerParamKey right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EGuessJokerParamKey left, EGuessJokerParamKey right)
	{
		return !left.Equals(right);
	}
}
