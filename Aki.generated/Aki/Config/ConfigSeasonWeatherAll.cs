using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSeasonWeatherAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_weather.db";

	private const string FILE = "t.天气系统.xlsx";

	private const string TABLE = "SeasonWeather";

	private const string COMMAND = "select BinData from `SeasonWeather`";

	private const string KEY_PREFIX = "SeasonWeatherAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSeasonWeatherAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_weather.db"),
			("文件", "t.天气系统.xlsx"),
			("表名", "SeasonWeather"),
			("语句", "select BinData from `SeasonWeather`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_weather.db", "select BinData from `SeasonWeather`");
	}

	public static IReadOnlyList<SeasonWeather>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SeasonWeather> readOnlyList = (IReadOnlyList<SeasonWeather>)ConfigCommon.GetConfig("SeasonWeatherAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SeasonWeather> list = new List<SeasonWeather>();
		while (ConfigCommon.Step(HandleId, false, (LogList<(string, object)>)(object)LogPair) == 1)
		{
			byte[] array = null;
			bool flag;
			(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
			if (!flag)
			{
				ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
				return null;
			}
			SeasonWeather rootAsSeasonWeather = SeasonWeather.GetRootAsSeasonWeather(new ByteBuffer(array));
			list.Add(rootAsSeasonWeather);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SeasonWeatherAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
