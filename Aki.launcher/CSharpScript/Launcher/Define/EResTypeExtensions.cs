using System;

namespace CSharpScript.Launcher.Define;

public static class EResTypeExtensions
{
	public static string ToEnumString(this EResType value)
	{
		return value switch
		{
			EResType.Launcher => "Launcher", 
			EResType.Resource => "Resource", 
			EResType.Shader => "Shader", 
			EResType.Lang => "Lang", 
			EResType.Video => "Video", 
			EResType.Optional => "Option", 
			_ => value.ToString(), 
		};
	}

	public static EResType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EResType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EResType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EResType.Launcher;
			return false;
		}
		switch (name)
		{
		case "Launcher":
			value = EResType.Launcher;
			return true;
		case "Resource":
			value = EResType.Resource;
			return true;
		case "Shader":
			value = EResType.Shader;
			return true;
		case "Lang":
			value = EResType.Lang;
			return true;
		case "Video":
			value = EResType.Video;
			return true;
		case "Option":
			value = EResType.Optional;
			return true;
		default:
			value = EResType.Launcher;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "Launcher", "Resource", "Shader", "Lang", "Video", "Option" };
	}

	public static EResType[] GetValues()
	{
		return new EResType[6]
		{
			EResType.Launcher,
			EResType.Resource,
			EResType.Shader,
			EResType.Lang,
			EResType.Video,
			EResType.Optional
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "Launcher", "Resource", "Shader", "Lang", "Video", "Optional" };
	}
}
