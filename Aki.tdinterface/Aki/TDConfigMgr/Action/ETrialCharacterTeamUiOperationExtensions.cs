using System;

namespace Aki.TDConfigMgr.Action;

public static class ETrialCharacterTeamUiOperationExtensions
{
	public static string ToEnumString(this ETrialCharacterTeamUiOperation value)
	{
		return value switch
		{
			ETrialCharacterTeamUiOperation.Switch => "Switch", 
			ETrialCharacterTeamUiOperation.Restore => "Restore", 
			_ => value.ToString(), 
		};
	}

	public static ETrialCharacterTeamUiOperation FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETrialCharacterTeamUiOperation 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETrialCharacterTeamUiOperation value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETrialCharacterTeamUiOperation.Switch;
			return false;
		}
		if (!(name == "Switch"))
		{
			if (name == "Restore")
			{
				value = ETrialCharacterTeamUiOperation.Restore;
				return true;
			}
			value = ETrialCharacterTeamUiOperation.Switch;
			return false;
		}
		value = ETrialCharacterTeamUiOperation.Switch;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Switch", "Restore" };
	}

	public static ETrialCharacterTeamUiOperation[] GetValues()
	{
		return new ETrialCharacterTeamUiOperation[2]
		{
			ETrialCharacterTeamUiOperation.Switch,
			ETrialCharacterTeamUiOperation.Restore
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Switch", "Restore" };
	}
}
