using System;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public static class EDollGrabMachineStateExtensions
{
	public static string ToEnumString(this EDollGrabMachineState value)
	{
		return value switch
		{
			EDollGrabMachineState.InActive => "InActive", 
			EDollGrabMachineState.WaitingCountDown => "WaitingCountDown", 
			EDollGrabMachineState.Active => "Active", 
			_ => value.ToString(), 
		};
	}

	public static EDollGrabMachineState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDollGrabMachineState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDollGrabMachineState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDollGrabMachineState.InActive;
			return false;
		}
		switch (name)
		{
		case "InActive":
			value = EDollGrabMachineState.InActive;
			return true;
		case "WaitingCountDown":
			value = EDollGrabMachineState.WaitingCountDown;
			return true;
		case "Active":
			value = EDollGrabMachineState.Active;
			return true;
		default:
			value = EDollGrabMachineState.InActive;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "InActive", "WaitingCountDown", "Active" };
	}

	public static EDollGrabMachineState[] GetValues()
	{
		return new EDollGrabMachineState[3]
		{
			EDollGrabMachineState.InActive,
			EDollGrabMachineState.WaitingCountDown,
			EDollGrabMachineState.Active
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "InActive", "WaitingCountDown", "Active" };
	}
}
