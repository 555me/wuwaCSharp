using System;

public readonly struct ERacingBetsAudioState : IEquatable<ERacingBetsAudioState>
{
	private readonly string _Value;

	public static readonly ERacingBetsAudioState None = new ERacingBetsAudioState("none");

	public static readonly ERacingBetsAudioState RaceGroupStage = new ERacingBetsAudioState("race_groupstage");

	public static readonly ERacingBetsAudioState RaceFinals = new ERacingBetsAudioState("race_finals");

	public static readonly ERacingBetsAudioState RaceMatchPoint = new ERacingBetsAudioState("race_matchpoint");

	public static readonly ERacingBetsAudioState Complete = new ERacingBetsAudioState("complete");

	private ERacingBetsAudioState(string value)
	{
		_Value = value;
	}

	public override string ToString()
	{
		return _Value;
	}

	public bool Equals(ERacingBetsAudioState other)
	{
		return _Value == other._Value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ERacingBetsAudioState other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ERacingBetsAudioState left, ERacingBetsAudioState right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ERacingBetsAudioState left, ERacingBetsAudioState right)
	{
		return !left.Equals(right);
	}
}
