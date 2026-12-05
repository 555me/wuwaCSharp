using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Input;

public readonly struct EInputAxis : IEquatable<EInputAxis>
{
	public readonly string Name;

	public readonly byte Value;

	public const byte NoneValue = 0;

	public static readonly EInputAxis None = new EInputAxis("None", 0);

	public const byte LookUpValue = 1;

	public static readonly EInputAxis LookUp = new EInputAxis("LookUp", 1);

	public const byte TurnValue = 2;

	public static readonly EInputAxis Turn = new EInputAxis("Turn", 2);

	public const byte MoveForwardValue = 3;

	public static readonly EInputAxis MoveForward = new EInputAxis("MoveForward", 3);

	public const byte MoveRightValue = 4;

	public static readonly EInputAxis MoveRight = new EInputAxis("MoveRight", 4);

	public const byte ZoomValue = 5;

	public static readonly EInputAxis Zoom = new EInputAxis("Zoom", 5);

	public const byte WheelAxisValue = 6;

	public static readonly EInputAxis WheelAxis = new EInputAxis("WheelAxis", 6);

	[StaticVariableRuleIgnore]
	public static IReadOnlyList<EInputAxis> Defines = new List<EInputAxis> { None, LookUp, Turn, MoveForward, MoveRight, Zoom, WheelAxis };

	private EInputAxis(string name, byte inputAxisEnum)
	{
		Name = name;
		Value = inputAxisEnum;
	}

	public override string ToString()
	{
		return Name;
	}

	public bool Equals(EInputAxis other)
	{
		return Name == other.Name;
	}

	public override bool Equals(object? obj)
	{
		if (obj is EInputAxis other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Name?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EInputAxis left, EInputAxis right)
	{
		return left.Value == right.Value;
	}

	public static bool operator !=(EInputAxis left, EInputAxis right)
	{
		return left.Value != right.Value;
	}

	public static implicit operator byte(EInputAxis axis)
	{
		return axis.Value;
	}

	public static explicit operator EInputAxis(byte value)
	{
		return value switch
		{
			0 => None, 
			1 => LookUp, 
			2 => Turn, 
			3 => MoveForward, 
			4 => MoveRight, 
			5 => Zoom, 
			6 => WheelAxis, 
			_ => default, 
		};
	}
}
