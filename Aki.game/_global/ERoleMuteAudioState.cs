using System;

public readonly struct ERoleMuteAudioState : IEquatable<ERoleMuteAudioState>
{
	private readonly string _value;

	public static readonly ERoleMuteAudioState None = new ERoleMuteAudioState("none");

	public static readonly ERoleMuteAudioState Mute = new ERoleMuteAudioState("mute");

	private ERoleMuteAudioState(string value)
	{
		_value = value;
	}

	public override string ToString()
	{
		return _value;
	}

	public bool Equals(ERoleMuteAudioState other)
	{
		return _value == other._value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is ERoleMuteAudioState other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(ERoleMuteAudioState? left, ERoleMuteAudioState? right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ERoleMuteAudioState? left, ERoleMuteAudioState? right)
	{
		return !left.Equals(right);
	}

	public static implicit operator string(ERoleMuteAudioState state)
	{
		return state.ToString();
	}
}
