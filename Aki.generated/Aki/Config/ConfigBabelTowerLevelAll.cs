using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBabelTowerLevelAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_babeltower.db";

	private const string FILE = "b.巴别塔活动.xlsx";

	private const string TABLE = "BabelTowerLevel";

	private const string COMMAND = "select BinData from `BabelTowerLevel`";

	private const string KEY_PREFIX = "BabelTowerLevelAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBabelTowerLevelAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_babeltower.db"),
			("文件", "b.巴别塔活动.xlsx"),
			("表名", "BabelTowerLevel"),
			("语句", "select BinData from `BabelTowerLevel`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_babeltower.db", "select BinData from `BabelTowerLevel`");
	}

	public static IReadOnlyList<BabelTowerLevel>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BabelTowerLevel> readOnlyList = (IReadOnlyList<BabelTowerLevel>)ConfigCommon.GetConfig("BabelTowerLevelAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<BabelTowerLevel> list = new List<BabelTowerLevel>();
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
			BabelTowerLevel rootAsBabelTowerLevel = BabelTowerLevel.GetRootAsBabelTowerLevel(new ByteBuffer(array));
			list.Add(rootAsBabelTowerLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("BabelTowerLevelAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
