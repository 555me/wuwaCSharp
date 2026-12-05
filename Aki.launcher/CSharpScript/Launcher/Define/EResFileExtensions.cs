using System;

namespace CSharpScript.Launcher.Define;

public static class EResFileExtensions
{
	public static string ToEnumString(this EResFile value)
	{
		return value switch
		{
			EResFile.PAK => ".pak", 
			EResFile.SIG => ".sig", 
			EResFile.UTOC => ".utoc", 
			EResFile.UCAS => ".ucas", 
			_ => value.ToString(), 
		};
	}

	public static EResFile FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EResFile 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EResFile value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EResFile.PAK;
			return false;
		}
		switch (name)
		{
		case ".pak":
			value = EResFile.PAK;
			return true;
		case ".sig":
			value = EResFile.SIG;
			return true;
		case ".utoc":
			value = EResFile.UTOC;
			return true;
		case ".ucas":
			value = EResFile.UCAS;
			return true;
		default:
			value = EResFile.PAK;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { ".pak", ".sig", ".utoc", ".ucas" };
	}

	public static EResFile[] GetValues()
	{
		return new EResFile[4]
		{
			EResFile.PAK,
			EResFile.SIG,
			EResFile.UTOC,
			EResFile.UCAS
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "PAK", "SIG", "UTOC", "UCAS" };
	}
}
