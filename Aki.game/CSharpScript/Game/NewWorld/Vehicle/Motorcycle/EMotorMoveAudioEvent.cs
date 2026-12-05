using System;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public readonly struct EMotorMoveAudioEvent : IEquatable<EMotorMoveAudioEvent>
{
	public readonly string Value;

	public static readonly EMotorMoveAudioEvent WheelRoll;

	public static readonly EMotorMoveAudioEvent NitroAcceleration;

	public static readonly EMotorMoveAudioEvent MotorEngine;

	public static readonly EMotorMoveAudioEvent DriftingState;

	public static readonly EMotorMoveAudioEvent BrakingTurn;

	public static readonly EMotorMoveAudioEvent Glide;

	public static readonly EMotorMoveAudioEvent GlideSprint;

	public const string WheelRoll_Value = "play_sfx_motor_wheel";

	public const string NitroAcceleration_Value = "play_sfx_motor_nos";

	public const string MotorEngine_Value = "play_sfx_motor_engine";

	public const string DriftingState_Value = "play_sfx_motor_drift";

	public const string BrakingTurn_Value = "play_sfx_motor_burnout";

	public const string Glide_Value = "play_sfx_motor_gliding_loop";

	public const string GlideSprint_Value = "play_sfx_motor_gliding_nos_loop";

	private EMotorMoveAudioEvent(string value)
	{
		Value = value;
	}

	static EMotorMoveAudioEvent()
	{
		WheelRoll = new EMotorMoveAudioEvent("play_sfx_motor_wheel");
		NitroAcceleration = new EMotorMoveAudioEvent("play_sfx_motor_nos");
		MotorEngine = new EMotorMoveAudioEvent("play_sfx_motor_engine");
		DriftingState = new EMotorMoveAudioEvent("play_sfx_motor_drift");
		BrakingTurn = new EMotorMoveAudioEvent("play_sfx_motor_burnout");
		Glide = new EMotorMoveAudioEvent("play_sfx_motor_gliding_loop");
		GlideSprint = new EMotorMoveAudioEvent("play_sfx_motor_gliding_nos_loop");
	}

	public override string ToString()
	{
		return Value;
	}

	public bool Equals(EMotorMoveAudioEvent other)
	{
		return Value == other.Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is EMotorMoveAudioEvent other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EMotorMoveAudioEvent left, EMotorMoveAudioEvent right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EMotorMoveAudioEvent left, EMotorMoveAudioEvent right)
	{
		return !left.Equals(right);
	}
}
