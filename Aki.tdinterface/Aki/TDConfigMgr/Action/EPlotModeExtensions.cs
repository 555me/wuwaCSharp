using System;

namespace Aki.TDConfigMgr.Action;

public static class EPlotModeExtensions
{
	public static string ToEnumString(this EPlotMode value)
	{
		return value switch
		{
			EPlotMode.LevelA => "LevelA", 
			EPlotMode.LevelB => "LevelB", 
			EPlotMode.LevelC => "LevelC", 
			EPlotMode.LevelD => "LevelD", 
			EPlotMode.Prompt => "Prompt", 
			EPlotMode.Reigns => "Reigns", 
			EPlotMode.PhoneMessage => "PhoneMessage", 
			EPlotMode.Avg => "Avg", 
			EPlotMode.ControlEntity => "ControlEntity", 
			_ => value.ToString(), 
		};
	}

	public static EPlotMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlotMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlotMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlotMode.LevelA;
			return false;
		}
		switch (name)
		{
		case "LevelA":
			value = EPlotMode.LevelA;
			return true;
		case "LevelB":
			value = EPlotMode.LevelB;
			return true;
		case "LevelC":
			value = EPlotMode.LevelC;
			return true;
		case "LevelD":
			value = EPlotMode.LevelD;
			return true;
		case "Prompt":
			value = EPlotMode.Prompt;
			return true;
		case "Reigns":
			value = EPlotMode.Reigns;
			return true;
		case "PhoneMessage":
			value = EPlotMode.PhoneMessage;
			return true;
		case "Avg":
			value = EPlotMode.Avg;
			return true;
		case "ControlEntity":
			value = EPlotMode.ControlEntity;
			return true;
		default:
			value = EPlotMode.LevelA;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[9] { "LevelA", "LevelB", "LevelC", "LevelD", "Prompt", "Reigns", "PhoneMessage", "Avg", "ControlEntity" };
	}

	public static EPlotMode[] GetValues()
	{
		return new EPlotMode[9]
		{
			EPlotMode.LevelA,
			EPlotMode.LevelB,
			EPlotMode.LevelC,
			EPlotMode.LevelD,
			EPlotMode.Prompt,
			EPlotMode.Reigns,
			EPlotMode.PhoneMessage,
			EPlotMode.Avg,
			EPlotMode.ControlEntity
		};
	}

	public static string[] GetNames()
	{
		return new string[9] { "LevelA", "LevelB", "LevelC", "LevelD", "Prompt", "Reigns", "PhoneMessage", "Avg", "ControlEntity" };
	}
}
