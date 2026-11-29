using System;

namespace Aki.TDConfigMgr.Component;

public static class EPortalModelExtensions
{
	public static string ToEnumString(this EPortalModel value)
	{
		return value switch
		{
			EPortalModel.A => "A", 
			EPortalModel.B => "B", 
			_ => value.ToString(), 
		};
	}

	public static EPortalModel FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPortalModel 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPortalModel value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPortalModel.A;
			return false;
		}
		if (!(name == "A"))
		{
			if (name == "B")
			{
				value = EPortalModel.B;
				return true;
			}
			value = EPortalModel.A;
			return false;
		}
		value = EPortalModel.A;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "A", "B" };
	}

	public static EPortalModel[] GetValues()
	{
		return new EPortalModel[2]
		{
			EPortalModel.A,
			EPortalModel.B
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "A", "B" };
	}
}
