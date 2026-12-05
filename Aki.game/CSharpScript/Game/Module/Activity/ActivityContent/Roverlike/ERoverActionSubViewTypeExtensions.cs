using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public static class ERoverActionSubViewTypeExtensions
{
	public static string ToEnumString(this ERoverActionSubViewType value)
	{
		return value switch
		{
			ERoverActionSubViewType.None => "None", 
			ERoverActionSubViewType.BlessingSuitPreview => "BlessingSuitPreview", 
			ERoverActionSubViewType.BlessingSuitSelect => "BlessingSuitSelect", 
			ERoverActionSubViewType.SelectBlessing => "SelectBlessing", 
			ERoverActionSubViewType.SelectReinforcement => "SelectReinforcement", 
			ERoverActionSubViewType.SelectEvent => "SelectEvent", 
			ERoverActionSubViewType.BlessingReinforcement => "BlessingReinforcement", 
			_ => value.ToString(), 
		};
	}

	public static ERoverActionSubViewType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERoverActionSubViewType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERoverActionSubViewType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERoverActionSubViewType.None;
			return false;
		}
		switch (name)
		{
		case "None":
			value = ERoverActionSubViewType.None;
			return true;
		case "BlessingSuitPreview":
			value = ERoverActionSubViewType.BlessingSuitPreview;
			return true;
		case "BlessingSuitSelect":
			value = ERoverActionSubViewType.BlessingSuitSelect;
			return true;
		case "SelectBlessing":
			value = ERoverActionSubViewType.SelectBlessing;
			return true;
		case "SelectReinforcement":
			value = ERoverActionSubViewType.SelectReinforcement;
			return true;
		case "SelectEvent":
			value = ERoverActionSubViewType.SelectEvent;
			return true;
		case "BlessingReinforcement":
			value = ERoverActionSubViewType.BlessingReinforcement;
			return true;
		default:
			value = ERoverActionSubViewType.None;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[7] { "None", "BlessingSuitPreview", "BlessingSuitSelect", "SelectBlessing", "SelectReinforcement", "SelectEvent", "BlessingReinforcement" };
	}

	public static ERoverActionSubViewType[] GetValues()
	{
		return new ERoverActionSubViewType[7]
		{
			ERoverActionSubViewType.None,
			ERoverActionSubViewType.BlessingSuitPreview,
			ERoverActionSubViewType.BlessingSuitSelect,
			ERoverActionSubViewType.SelectBlessing,
			ERoverActionSubViewType.SelectReinforcement,
			ERoverActionSubViewType.SelectEvent,
			ERoverActionSubViewType.BlessingReinforcement
		};
	}

	public static string[] GetNames()
	{
		return new string[7] { "None", "BlessingSuitPreview", "BlessingSuitSelect", "SelectBlessing", "SelectReinforcement", "SelectEvent", "BlessingReinforcement" };
	}
}
