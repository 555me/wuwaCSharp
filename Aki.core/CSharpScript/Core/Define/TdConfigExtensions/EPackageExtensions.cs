using System;

namespace CSharpScript.Core.Define.TdConfigExtensions;

public static class EPackageExtensions
{
	public static string ToEnumString(this EPackage value)
	{
		return value switch
		{
			EPackage.Message => "M", 
			EPackage.Connect => "C", 
			EPackage.ConnectAck => "CA", 
			_ => value.ToString(), 
		};
	}

	public static EPackage FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPackage 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPackage value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPackage.Message;
			return false;
		}
		switch (name)
		{
		case "M":
			value = EPackage.Message;
			return true;
		case "C":
			value = EPackage.Connect;
			return true;
		case "CA":
			value = EPackage.ConnectAck;
			return true;
		default:
			value = EPackage.Message;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "M", "C", "CA" };
	}

	public static EPackage[] GetValues()
	{
		return new EPackage[3]
		{
			EPackage.Message,
			EPackage.Connect,
			EPackage.ConnectAck
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Message", "Connect", "ConnectAck" };
	}
}
