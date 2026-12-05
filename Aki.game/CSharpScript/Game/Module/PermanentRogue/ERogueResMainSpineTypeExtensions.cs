using System;

namespace CSharpScript.Game.Module.PermanentRogue;

public static class ERogueResMainSpineTypeExtensions
{
	public static string ToEnumString(this ERogueResMainSpineType value)
	{
		return value switch
		{
			ERogueResMainSpineType.Female => "Female", 
			ERogueResMainSpineType.Male => "Male", 
			_ => value.ToString(), 
		};
	}

	public static ERogueResMainSpineType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERogueResMainSpineType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERogueResMainSpineType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERogueResMainSpineType.Female;
			return false;
		}
		if (!(name == "Female"))
		{
			if (name == "Male")
			{
				value = ERogueResMainSpineType.Male;
				return true;
			}
			value = ERogueResMainSpineType.Female;
			return false;
		}
		value = ERogueResMainSpineType.Female;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Female", "Male" };
	}

	public static ERogueResMainSpineType[] GetValues()
	{
		return new ERogueResMainSpineType[2]
		{
			ERogueResMainSpineType.Female,
			ERogueResMainSpineType.Male
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Female", "Male" };
	}
}
