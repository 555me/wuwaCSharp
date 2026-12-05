using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTowerDefencePhantomAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_towerdefense.db";

	private const string FILE = "l.联机塔防活动.xlsx";

	private const string TABLE = "TowerDefencePhantom";

	private const string COMMAND = "select BinData from `TowerDefencePhantom`";

	private const string KEY_PREFIX = "TowerDefencePhantomAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTowerDefencePhantomAll()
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
			("表名", "TowerDefencePhantom"),
			("语句", "select BinData from `TowerDefencePhantom`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_towerdefense.db", "select BinData from `TowerDefencePhantom`");
	}

	public static IReadOnlyList<TowerDefencePhantom>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TowerDefencePhantom> readOnlyList = (IReadOnlyList<TowerDefencePhantom>)ConfigCommon.GetConfig("TowerDefencePhantomAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<TowerDefencePhantom> list = new List<TowerDefencePhantom>();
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
			TowerDefencePhantom rootAsTowerDefencePhantom = TowerDefencePhantom.GetRootAsTowerDefencePhantom(new ByteBuffer(array));
			list.Add(rootAsTowerDefencePhantom);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("TowerDefencePhantomAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
