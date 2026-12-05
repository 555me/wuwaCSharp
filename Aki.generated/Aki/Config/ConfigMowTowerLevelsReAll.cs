using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMowTowerLevelsReAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mowtower.db";

	private const string FILE = "g.割草爬塔活动.xlsx";

	private const string TABLE = "MowTowerLevelsRe";

	private const string COMMAND = "select BinData from `MowTowerLevelsRe`";

	private const string KEY_PREFIX = "MowTowerLevelsReAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMowTowerLevelsReAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mowtower.db"),
			("文件", "g.割草爬塔活动.xlsx"),
			("表名", "MowTowerLevelsRe"),
			("语句", "select BinData from `MowTowerLevelsRe`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mowtower.db", "select BinData from `MowTowerLevelsRe`");
	}

	public static IReadOnlyList<MowTowerLevelsRe>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MowTowerLevelsRe> readOnlyList = (IReadOnlyList<MowTowerLevelsRe>)ConfigCommon.GetConfig("MowTowerLevelsReAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MowTowerLevelsRe> list = new List<MowTowerLevelsRe>();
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
			MowTowerLevelsRe rootAsMowTowerLevelsRe = MowTowerLevelsRe.GetRootAsMowTowerLevelsRe(new ByteBuffer(array));
			list.Add(rootAsMowTowerLevelsRe);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MowTowerLevelsReAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
