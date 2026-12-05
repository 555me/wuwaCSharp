using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTowerDefencePhantomLevelByGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_towerdefense.db";

	private const string FILE = "l.联机塔防活动.xlsx";

	private const string TABLE = "TowerDefencePhantomLevel";

	private const string COMMAND = "select BinData from `TowerDefencePhantomLevel` where GroupId = ?";

	private const string KEY_PREFIX = "TowerDefencePhantomLevelByGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTowerDefencePhantomLevelByGroupId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_towerdefense.db"),
			("文件", "l.联机塔防活动.xlsx"),
			("表名", "TowerDefencePhantomLevel"),
			("语句", "select BinData from `TowerDefencePhantomLevel` where GroupId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_towerdefense.db", "select BinData from `TowerDefencePhantomLevel` where GroupId = ?");
	}

	public static IReadOnlyList<TowerDefencePhantomLevel>? GetConfigList(int p0GroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TowerDefencePhantomLevel> readOnlyList = (IReadOnlyList<TowerDefencePhantomLevel>)ConfigCommon.GetConfig($"{"TowerDefencePhantomLevelByGroupId"}#{p0GroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GroupId", (object)p0GroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<TowerDefencePhantomLevel> list = new List<TowerDefencePhantomLevel>();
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
			TowerDefencePhantomLevel rootAsTowerDefencePhantomLevel = TowerDefencePhantomLevel.GetRootAsTowerDefencePhantomLevel(new ByteBuffer(array));
			list.Add(rootAsTowerDefencePhantomLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"TowerDefencePhantomLevelByGroupId"}#{p0GroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
