using System;

public readonly struct EAudioMoveState : IEquatable<EAudioMoveState>
{
	public readonly string Value;

	public static readonly EAudioMoveState None;

	public static readonly EAudioMoveState Fly;

	public static readonly EAudioMoveState Fall;

	public static readonly EAudioMoveState Slide;

	public static readonly EAudioMoveState Ski;

	public static readonly EAudioMoveState Hook;

	public const string None_Value = "none";

	public const string Fly_Value = "fly";

	public const string Fall_Value = "fall";

	public const string Slide_Value = "slide";

	public const string Ski_Value = "ski";

	public const string Hook_Value = "hook";

	private EAudioMoveState(string value)
	{
		Value = value;
	}

	static EAudioMoveState()
	{
		None = new EAudioMoveState("none");
		Fly = new EAudioMoveState("fly");
		Fall = new EAudioMoveState("fall");
		Slide = new EAudioMoveState("slide");
		Ski = new EAudioMoveState("ski");
		Hook = new EAudioMoveState("hook");
	}

	public override string ToString()
	{
		return Value;
	}

	public bool Equals(EAudioMoveState other)
	{
		return Value == other.Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EAudioMoveState other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EAudioMoveState left, EAudioMoveState right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EAudioMoveState left, EAudioMoveState right)
	{
		return !left.Equals(right);
	}
}
