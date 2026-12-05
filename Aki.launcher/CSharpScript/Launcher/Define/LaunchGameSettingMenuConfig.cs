using System;
using UnrealEngine;

namespace CSharpScript.Launcher.Define;

public class LaunchGameSettingMenuConfig
{
	private const string TableName = "MenuConfig";

	private const string LanguageTableName = "LanguageDefine";

	private const string TableFile = "s.设置系统.xlsx";

	public int FunctionId { get; private set; }

	public int OptionsDefault { get; private set; }

	public float SliderDefault { get; private set; }

	private LaunchGameSettingMenuConfig(int functionId, int optionsDefault, float sliderDefault)
	{
		FunctionId = functionId;
		OptionsDefault = optionsDefault;
		SliderDefault = sliderDefault;
	}

	public static string GetTableName()
	{
		return "MenuConfig";
	}

	public static string GetLanguageTableName()
	{
		return "LanguageDefine";
	}

	public static string GetTableFile()
	{
		return "s.设置系统.xlsx";
	}

	public static LaunchGameSettingMenuConfig Parse(UKuroSqliteResultSet rs)
	{
		int functionId = 0;
		if (!rs.GetInt("FunctionId", ref functionId))
		{
			LauncherLog.Instance.Warn("[GameSettings]解析MenuConfig失败-找不到FunctionId", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		int optionsDefault = 0;
		if (!rs.GetInt("OptionsDefault", ref optionsDefault))
		{
			LauncherLog.Instance.Warn("[GameSettings]解析MenuConfig失败-找不到OptionsDefault", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		float sliderDefault = 0f;
		if (!rs.GetFloat("SliderDefault", ref sliderDefault))
		{
			LauncherLog.Instance.Warn("[GameSettings]解析MenuConfig失败-找不到SliderDefault", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return new LaunchGameSettingMenuConfig(functionId, optionsDefault, sliderDefault);
	}

	public float GetDefaultValue()
	{
		if (SliderDefault == 0f)
		{
			return OptionsDefault;
		}
		return SliderDefault;
	}
}
