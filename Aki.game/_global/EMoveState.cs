using System;

public readonly struct EMoveState : IEquatable<EMoveState>
{
	public readonly string Value;

	public static readonly EMoveState None;

	public static readonly EMoveState Fly;

	public static readonly EMoveState Fall;

	public static readonly EMoveState Slide;

	public static readonly EMoveState Ski;

	public static readonly EMoveState Hook;

	public const string None_Value = "none";

	public const string Fly_Value = "fly";

	public const string Fall_Value = "fall";

	public const string Slide_Value = "slide";

	public const string Ski_Value = "ski";

	public const string Hook_Value = "hook";

	private EMoveState(string value)
	{
		Value = value;
	}

	static EMoveState()
	{
		None = new EMoveState("none");
		Fly = new EMoveState("fly");
		Fall = new EMoveState("fall");
		Slide = new EMoveState("slide");
		Ski = new EMoveState("ski");
		Hook = new EMoveState("hook");
	}

	public override string ToString()
	{
		return Value;
	}

	public bool Equals(EMoveState other)
	{
		return Value == other.Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EMoveState other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EMoveState left, EMoveState right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EMoveState left, EMoveState right)
	{
		return !left.Equals(right);
	}
}
