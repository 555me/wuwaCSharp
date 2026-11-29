using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFurnitureFilterConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_furniture.db";

	private const string FILE = "j.家具DIY玩法.xlsx";

	private const string TABLE = "FurnitureFilterConfig";

	private const string COMMAND = "select BinData from `FurnitureFilterConfig`";

	private const string KEY_PREFIX = "FurnitureFilterConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFurnitureFilterConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_furniture.db"),
			("文件", "j.家具DIY玩法.xlsx"),
			("表名", "FurnitureFilterConfig"),
			("语句", "select BinData from `FurnitureFilterConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_furniture.db", "select BinData from `FurnitureFilterConfig`");
	}

	public static IReadOnlyList<FurnitureFilterConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FurnitureFilterConfig> readOnlyList = (IReadOnlyList<FurnitureFilterConfig>)ConfigCommon.GetConfig("FurnitureFilterConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FurnitureFilterConfig> list = new List<FurnitureFilterConfig>();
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
			FurnitureFilterConfig rootAsFurnitureFilterConfig = FurnitureFilterConfig.GetRootAsFurnitureFilterConfig(new ByteBuffer(array));
			list.Add(rootAsFurnitureFilterConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FurnitureFilterConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
