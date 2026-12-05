using System;

namespace Aki.TDConfigMgr.Component;

public static class EGroupAiFormationBasisExtensions
{
	public static string ToEnumString(this EGroupAiFormationBasis value)
	{
		return value switch
		{
			EGroupAiFormationBasis.Spline => "Spline", 
			EGroupAiFormationBasis.Default => "Default", 
			_ => value.ToString(), 
		};
	}

	public static EGroupAiFormationBasis FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGroupAiFormationBasis 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGroupAiFormationBasis value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGroupAiFormationBasis.Spline;
			return false;
		}
		if (!(name == "Spline"))
		{
			if (name == "Default")
			{
				value = EGroupAiFormationBasis.Default;
				return true;
			}
			value = EGroupAiFormationBasis.Spline;
			return false;
		}
		value = EGroupAiFormationBasis.Spline;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Spline", "Default" };
	}

	public static EGroupAiFormationBasis[] GetValues()
	{
		return new EGroupAiFormationBasis[2]
		{
			EGroupAiFormationBasis.Spline,
			EGroupAiFormationBasis.Default
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Spline", "Default" };
	}
}
