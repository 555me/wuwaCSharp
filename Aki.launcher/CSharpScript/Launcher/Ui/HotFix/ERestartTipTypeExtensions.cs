using System;

namespace CSharpScript.Launcher.Ui.HotFix;

public static class ERestartTipTypeExtensions
{
	public static string ToEnumString(this ERestartTipType value)
	{
		return value switch
		{
			ERestartTipType.HotFixComplete => "HotFixRestartToCompleteHotFix", 
			ERestartTipType.RepairFilesComplete => "HotFixRestartToRepairFiles", 
			ERestartTipType.HotFixCompleteWin => "HotFixRestartToCompleteHotFixWin", 
			ERestartTipType.RepairFilesCompleteWin => "HotFixRestartToRepairFilesWin", 
			_ => value.ToString(), 
		};
	}

	public static ERestartTipType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERestartTipType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERestartTipType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERestartTipType.HotFixComplete;
			return false;
		}
		switch (name)
		{
		case "HotFixRestartToCompleteHotFix":
			value = ERestartTipType.HotFixComplete;
			return true;
		case "HotFixRestartToRepairFiles":
			value = ERestartTipType.RepairFilesComplete;
			return true;
		case "HotFixRestartToCompleteHotFixWin":
			value = ERestartTipType.HotFixCompleteWin;
			return true;
		case "HotFixRestartToRepairFilesWin":
			value = ERestartTipType.RepairFilesCompleteWin;
			return true;
		default:
			value = ERestartTipType.HotFixComplete;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "HotFixRestartToCompleteHotFix", "HotFixRestartToRepairFiles", "HotFixRestartToCompleteHotFixWin", "HotFixRestartToRepairFilesWin" };
	}

	public static ERestartTipType[] GetValues()
	{
		return new ERestartTipType[4]
		{
			ERestartTipType.HotFixComplete,
			ERestartTipType.RepairFilesComplete,
			ERestartTipType.HotFixCompleteWin,
			ERestartTipType.RepairFilesCompleteWin
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "HotFixComplete", "RepairFilesComplete", "HotFixCompleteWin", "RepairFilesCompleteWin" };
	}
}
