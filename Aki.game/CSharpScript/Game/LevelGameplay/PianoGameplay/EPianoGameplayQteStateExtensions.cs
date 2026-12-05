using System;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

public static class EPianoGameplayQteStateExtensions
{
	public static string ToEnumString(this EPianoGameplayQteState value)
	{
		return value switch
		{
			EPianoGameplayQteState.Idle => "Idle", 
			EPianoGameplayQteState.ShowKey => "ShowKey", 
			EPianoGameplayQteState.Judge => "Judge", 
			EPianoGameplayQteState.JudgeFail => "JudgeFail", 
			EPianoGameplayQteState.JudgeSuccess => "JudgeSuccess", 
			EPianoGameplayQteState.WaitRecover => "WaitRecover", 
			EPianoGameplayQteState.Recover => "Recover", 
			_ => value.ToString(), 
		};
	}

	public static EPianoGameplayQteState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPianoGameplayQteState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPianoGameplayQteState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPianoGameplayQteState.Idle;
			return false;
		}
		switch (name)
		{
		case "Idle":
			value = EPianoGameplayQteState.Idle;
			return true;
		case "ShowKey":
			value = EPianoGameplayQteState.ShowKey;
			return true;
		case "Judge":
			value = EPianoGameplayQteState.Judge;
			return true;
		case "JudgeFail":
			value = EPianoGameplayQteState.JudgeFail;
			return true;
		case "JudgeSuccess":
			value = EPianoGameplayQteState.JudgeSuccess;
			return true;
		case "WaitRecover":
			value = EPianoGameplayQteState.WaitRecover;
			return true;
		case "Recover":
			value = EPianoGameplayQteState.Recover;
			return true;
		default:
			value = EPianoGameplayQteState.Idle;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[7] { "Idle", "ShowKey", "Judge", "JudgeFail", "JudgeSuccess", "WaitRecover", "Recover" };
	}

	public static EPianoGameplayQteState[] GetValues()
	{
		return new EPianoGameplayQteState[7]
		{
			EPianoGameplayQteState.Idle,
			EPianoGameplayQteState.ShowKey,
			EPianoGameplayQteState.Judge,
			EPianoGameplayQteState.JudgeFail,
			EPianoGameplayQteState.JudgeSuccess,
			EPianoGameplayQteState.WaitRecover,
			EPianoGameplayQteState.Recover
		};
	}

	public static string[] GetNames()
	{
		return new string[7] { "Idle", "ShowKey", "Judge", "JudgeFail", "JudgeSuccess", "WaitRecover", "Recover" };
	}
}
