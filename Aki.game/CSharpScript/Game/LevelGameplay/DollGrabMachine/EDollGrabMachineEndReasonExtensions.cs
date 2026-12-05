using System;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public static class EDollGrabMachineEndReasonExtensions
{
	public static string ToEnumString(this EDollGrabMachineEndReason value)
	{
		return value switch
		{
			EDollGrabMachineEndReason.TimeUp => "TimeUp", 
			EDollGrabMachineEndReason.GetAll => "GetAll", 
			EDollGrabMachineEndReason.Exit => "Exit", 
			EDollGrabMachineEndReason.Exception => "Exception", 
			_ => value.ToString(), 
		};
	}

	public static EDollGrabMachineEndReason FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDollGrabMachineEndReason 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDollGrabMachineEndReason value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDollGrabMachineEndReason.TimeUp;
			return false;
		}
		switch (name)
		{
		case "TimeUp":
			value = EDollGrabMachineEndReason.TimeUp;
			return true;
		case "GetAll":
			value = EDollGrabMachineEndReason.GetAll;
			return true;
		case "Exit":
			value = EDollGrabMachineEndReason.Exit;
			return true;
		case "Exception":
			value = EDollGrabMachineEndReason.Exception;
			return true;
		default:
			value = EDollGrabMachineEndReason.TimeUp;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "TimeUp", "GetAll", "Exit", "Exception" };
	}

	public static EDollGrabMachineEndReason[] GetValues()
	{
		return new EDollGrabMachineEndReason[4]
		{
			EDollGrabMachineEndReason.TimeUp,
			EDollGrabMachineEndReason.GetAll,
			EDollGrabMachineEndReason.Exit,
			EDollGrabMachineEndReason.Exception
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "TimeUp", "GetAll", "Exit", "Exception" };
	}
}
