using System;

namespace Aki.TDConfigMgr.Action;

public static class ECenterTextShowAnimExtensions
{
	public static string ToEnumString(this ECenterTextShowAnim value)
	{
		return value switch
		{
			ECenterTextShowAnim.ShowAll => "ShowAll", 
			ECenterTextShowAnim.FadeOut => "FadeOut", 
			ECenterTextShowAnim.TypeWriter => "TypeWriter", 
			_ => value.ToString(), 
		};
	}

	public static ECenterTextShowAnim FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECenterTextShowAnim 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECenterTextShowAnim value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECenterTextShowAnim.ShowAll;
			return false;
		}
		switch (name)
		{
		case "ShowAll":
			value = ECenterTextShowAnim.ShowAll;
			return true;
		case "FadeOut":
			value = ECenterTextShowAnim.FadeOut;
			return true;
		case "TypeWriter":
			value = ECenterTextShowAnim.TypeWriter;
			return true;
		default:
			value = ECenterTextShowAnim.ShowAll;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "ShowAll", "FadeOut", "TypeWriter" };
	}

	public static ECenterTextShowAnim[] GetValues()
	{
		return new ECenterTextShowAnim[3]
		{
			ECenterTextShowAnim.ShowAll,
			ECenterTextShowAnim.FadeOut,
			ECenterTextShowAnim.TypeWriter
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "ShowAll", "FadeOut", "TypeWriter" };
	}
}
