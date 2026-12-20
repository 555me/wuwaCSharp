using System;

public static class ERichTextTypeExtensions
{
	public static string ToEnumString(this ERichTextType value)
	{
		return value switch
		{
			ERichTextType.PlayerName => "PlayerName", 
			ERichTextType.SexChooseName => "TA", 
			ERichTextType.SexShowName => "SexShowName", 
			ERichTextType.InputType => "Ipt", 
			ERichTextType.SingularAndPlural => "Sap", 
			ERichTextType.Var => "Var", 
			ERichTextType.Fix => "Fix", 
			_ => value.ToString(), 
		};
	}

	public static ERichTextType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERichTextType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERichTextType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERichTextType.PlayerName;
			return false;
		}
		switch (name)
		{
		case "PlayerName":
			value = ERichTextType.PlayerName;
			return true;
		case "TA":
			value = ERichTextType.SexChooseName;
			return true;
		case "SexShowName":
			value = ERichTextType.SexShowName;
			return true;
		case "Ipt":
			value = ERichTextType.InputType;
			return true;
		case "Sap":
			value = ERichTextType.SingularAndPlural;
			return true;
		case "Var":
			value = ERichTextType.Var;
			return true;
		case "Fix":
			value = ERichTextType.Fix;
			return true;
		default:
			value = ERichTextType.PlayerName;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[7] { "PlayerName", "TA", "SexShowName", "Ipt", "Sap", "Var", "Fix" };
	}

	public static ERichTextType[] GetValues()
	{
		return new ERichTextType[7]
		{
			ERichTextType.PlayerName,
			ERichTextType.SexChooseName,
			ERichTextType.SexShowName,
			ERichTextType.InputType,
			ERichTextType.SingularAndPlural,
			ERichTextType.Var,
			ERichTextType.Fix
		};
	}

	public static string[] GetNames()
	{
		return new string[7] { "PlayerName", "SexChooseName", "SexShowName", "InputType", "SingularAndPlural", "Var", "Fix" };
	}
}
