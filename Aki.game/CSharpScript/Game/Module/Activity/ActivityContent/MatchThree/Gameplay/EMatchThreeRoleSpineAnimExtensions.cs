using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public static class EMatchThreeRoleSpineAnimExtensions
{
	public static string ToEnumString(this EMatchThreeRoleSpineAnim value)
	{
		return value switch
		{
			EMatchThreeRoleSpineAnim.Idle => "idle", 
			EMatchThreeRoleSpineAnim.Start => "start", 
			EMatchThreeRoleSpineAnim.Skill1 => "skill1", 
			EMatchThreeRoleSpineAnim.Skill2 => "skill2", 
			_ => value.ToString(), 
		};
	}

	public static EMatchThreeRoleSpineAnim FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMatchThreeRoleSpineAnim 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMatchThreeRoleSpineAnim value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMatchThreeRoleSpineAnim.Idle;
			return false;
		}
		switch (name)
		{
		case "idle":
			value = EMatchThreeRoleSpineAnim.Idle;
			return true;
		case "start":
			value = EMatchThreeRoleSpineAnim.Start;
			return true;
		case "skill1":
			value = EMatchThreeRoleSpineAnim.Skill1;
			return true;
		case "skill2":
			value = EMatchThreeRoleSpineAnim.Skill2;
			return true;
		default:
			value = EMatchThreeRoleSpineAnim.Idle;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "idle", "start", "skill1", "skill2" };
	}

	public static EMatchThreeRoleSpineAnim[] GetValues()
	{
		return new EMatchThreeRoleSpineAnim[4]
		{
			EMatchThreeRoleSpineAnim.Idle,
			EMatchThreeRoleSpineAnim.Start,
			EMatchThreeRoleSpineAnim.Skill1,
			EMatchThreeRoleSpineAnim.Skill2
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Idle", "Start", "Skill1", "Skill2" };
	}
}
