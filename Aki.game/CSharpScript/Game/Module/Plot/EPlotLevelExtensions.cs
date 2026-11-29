using System;

namespace CSharpScript.Game.Module.Plot;

public static class EPlotLevelExtensions
{
	public static string ToEnumString(this EPlotLevel value)
	{
		return value switch
		{
			EPlotLevel.LevelA => "LevelA", 
			EPlotLevel.LevelB => "LevelB", 
			EPlotLevel.LevelC => "LevelC", 
			EPlotLevel.LevelD => "LevelD", 
			EPlotLevel.LevelE => "LevelE", 
			EPlotLevel.Prompt => "Prompt", 
			EPlotLevel.ControlEntity => "ControlEntity", 
			_ => value.ToString(), 
		};
	}

	public static EPlotLevel FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlotLevel 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlotLevel value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlotLevel.LevelA;
			return false;
		}
		switch (name)
		{
		case "LevelA":
			value = EPlotLevel.LevelA;
			return true;
		case "LevelB":
			value = EPlotLevel.LevelB;
			return true;
		case "LevelC":
			value = EPlotLevel.LevelC;
			return true;
		case "LevelD":
			value = EPlotLevel.LevelD;
			return true;
		case "LevelE":
			value = EPlotLevel.LevelE;
			return true;
		case "Prompt":
			value = EPlotLevel.Prompt;
			return true;
		case "ControlEntity":
			value = EPlotLevel.ControlEntity;
			return true;
		default:
			value = EPlotLevel.LevelA;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[7] { "LevelA", "LevelB", "LevelC", "LevelD", "LevelE", "Prompt", "ControlEntity" };
	}

	public static EPlotLevel[] GetValues()
	{
		return new EPlotLevel[7]
		{
			EPlotLevel.LevelA,
			EPlotLevel.LevelB,
			EPlotLevel.LevelC,
			EPlotLevel.LevelD,
			EPlotLevel.LevelE,
			EPlotLevel.Prompt,
			EPlotLevel.ControlEntity
		};
	}

	public static string[] GetNames()
	{
		return new string[7] { "LevelA", "LevelB", "LevelC", "LevelD", "LevelE", "Prompt", "ControlEntity" };
	}
}
