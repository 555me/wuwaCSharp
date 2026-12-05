using System;

namespace CSharpScript.Game.Module.PhoneMessage;

public static class EAttachmentTypeExtensions
{
	public static string ToEnumString(this EAttachmentType value)
	{
		return value switch
		{
			EAttachmentType.Image => "Image", 
			EAttachmentType.Spine => "Spine", 
			EAttachmentType.Mp4 => "Mp4", 
			_ => value.ToString(), 
		};
	}

	public static EAttachmentType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAttachmentType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAttachmentType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAttachmentType.Image;
			return false;
		}
		switch (name)
		{
		case "Image":
			value = EAttachmentType.Image;
			return true;
		case "Spine":
			value = EAttachmentType.Spine;
			return true;
		case "Mp4":
			value = EAttachmentType.Mp4;
			return true;
		default:
			value = EAttachmentType.Image;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Image", "Spine", "Mp4" };
	}

	public static EAttachmentType[] GetValues()
	{
		return new EAttachmentType[3]
		{
			EAttachmentType.Image,
			EAttachmentType.Spine,
			EAttachmentType.Mp4
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Image", "Spine", "Mp4" };
	}
}
