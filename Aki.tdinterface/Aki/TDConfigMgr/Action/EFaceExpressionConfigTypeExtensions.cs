using System;

namespace Aki.TDConfigMgr.Action;

public static class EFaceExpressionConfigTypeExtensions
{
	public static string ToEnumString(this EFaceExpressionConfigType value)
	{
		return value switch
		{
			EFaceExpressionConfigType.Morph => "Morph", 
			EFaceExpressionConfigType.Texture => "Texture", 
			EFaceExpressionConfigType.AnimSequence => "AnimSequence", 
			EFaceExpressionConfigType.TextureMultiSlot => "TextureMultiSlot", 
			_ => value.ToString(), 
		};
	}

	public static EFaceExpressionConfigType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFaceExpressionConfigType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFaceExpressionConfigType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFaceExpressionConfigType.Morph;
			return false;
		}
		switch (name)
		{
		case "Morph":
			value = EFaceExpressionConfigType.Morph;
			return true;
		case "Texture":
			value = EFaceExpressionConfigType.Texture;
			return true;
		case "AnimSequence":
			value = EFaceExpressionConfigType.AnimSequence;
			return true;
		case "TextureMultiSlot":
			value = EFaceExpressionConfigType.TextureMultiSlot;
			return true;
		default:
			value = EFaceExpressionConfigType.Morph;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Morph", "Texture", "AnimSequence", "TextureMultiSlot" };
	}

	public static EFaceExpressionConfigType[] GetValues()
	{
		return new EFaceExpressionConfigType[4]
		{
			EFaceExpressionConfigType.Morph,
			EFaceExpressionConfigType.Texture,
			EFaceExpressionConfigType.AnimSequence,
			EFaceExpressionConfigType.TextureMultiSlot
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Morph", "Texture", "AnimSequence", "TextureMultiSlot" };
	}
}
