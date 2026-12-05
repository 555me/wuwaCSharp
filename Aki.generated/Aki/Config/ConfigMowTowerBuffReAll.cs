using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMowTowerBuffReAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mowtower.db";

	private const string FILE = "g.割草爬塔活动.xlsx";

	private const string TABLE = "MowTowerBuffRe";

	private const string COMMAND = "select BinData from `MowTowerBuffRe`";

	private const string KEY_PREFIX = "MowTowerBuffReAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMowTowerBuffReAll()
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
			("表名", "MowTowerBuffRe"),
			("语句", "select BinData from `MowTowerBuffRe`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mowtower.db", "select BinData from `MowTowerBuffRe`");
	}

	public static IReadOnlyList<MowTowerBuffRe>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MowTowerBuffRe> readOnlyList = (IReadOnlyList<MowTowerBuffRe>)ConfigCommon.GetConfig("MowTowerBuffReAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MowTowerBuffRe> list = new List<MowTowerBuffRe>();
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
			MowTowerBuffRe rootAsMowTowerBuffRe = MowTowerBuffRe.GetRootAsMowTowerBuffRe(new ByteBuffer(array));
			list.Add(rootAsMowTowerBuffRe);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MowTowerBuffReAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
