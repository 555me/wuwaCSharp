using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAdvertisingTabStoryAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_advertisingpage.db";

	private const string FILE = "x.下一版本核心内容展示.xlsx";

	private const string TABLE = "AdvertisingTabStory";

	private const string COMMAND = "select BinData from `AdvertisingTabStory`";

	private const string KEY_PREFIX = "AdvertisingTabStoryAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAdvertisingTabStoryAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_advertisingpage.db"),
			("文件", "x.下一版本核心内容展示.xlsx"),
			("表名", "AdvertisingTabStory"),
			("语句", "select BinData from `AdvertisingTabStory`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_advertisingpage.db", "select BinData from `AdvertisingTabStory`");
	}

	public static IReadOnlyList<AdvertisingTabStory>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AdvertisingTabStory> readOnlyList = (IReadOnlyList<AdvertisingTabStory>)ConfigCommon.GetConfig("AdvertisingTabStoryAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AdvertisingTabStory> list = new List<AdvertisingTabStory>();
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
			AdvertisingTabStory rootAsAdvertisingTabStory = AdvertisingTabStory.GetRootAsAdvertisingTabStory(new ByteBuffer(array));
			list.Add(rootAsAdvertisingTabStory);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AdvertisingTabStoryAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
