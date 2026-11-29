using System;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public static class EPsActivityEndActivityOutcomeExtensions
{
	public static string ToEnumString(this EPsActivityEndActivityOutcome value)
	{
		return value switch
		{
			EPsActivityEndActivityOutcome.Completed => "completed", 
			EPsActivityEndActivityOutcome.Failed => "failed", 
			EPsActivityEndActivityOutcome.Abandoned => "abandoned", 
			_ => value.ToString(), 
		};
	}

	public static EPsActivityEndActivityOutcome FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPsActivityEndActivityOutcome 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPsActivityEndActivityOutcome value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPsActivityEndActivityOutcome.Completed;
			return false;
		}
		switch (name)
		{
		case "completed":
			value = EPsActivityEndActivityOutcome.Completed;
			return true;
		case "failed":
			value = EPsActivityEndActivityOutcome.Failed;
			return true;
		case "abandoned":
			value = EPsActivityEndActivityOutcome.Abandoned;
			return true;
		default:
			value = EPsActivityEndActivityOutcome.Completed;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "completed", "failed", "abandoned" };
	}

	public static EPsActivityEndActivityOutcome[] GetValues()
	{
		return new EPsActivityEndActivityOutcome[3]
		{
			EPsActivityEndActivityOutcome.Completed,
			EPsActivityEndActivityOutcome.Failed,
			EPsActivityEndActivityOutcome.Abandoned
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Completed", "Failed", "Abandoned" };
	}
}
