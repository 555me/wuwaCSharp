using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMowTowerRewardReAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mowtower.db";

	private const string FILE = "g.割草爬塔活动.xlsx";

	private const string TABLE = "MowTowerRewardRe";

	private const string COMMAND = "select BinData from `MowTowerRewardRe`";

	private const string KEY_PREFIX = "MowTowerRewardReAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMowTowerRewardReAll()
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
			("表名", "MowTowerRewardRe"),
			("语句", "select BinData from `MowTowerRewardRe`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mowtower.db", "select BinData from `MowTowerRewardRe`");
	}

	public static IReadOnlyList<MowTowerRewardRe>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MowTowerRewardRe> readOnlyList = (IReadOnlyList<MowTowerRewardRe>)ConfigCommon.GetConfig("MowTowerRewardReAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MowTowerRewardRe> list = new List<MowTowerRewardRe>();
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
			MowTowerRewardRe rootAsMowTowerRewardRe = MowTowerRewardRe.GetRootAsMowTowerRewardRe(new ByteBuffer(array));
			list.Add(rootAsMowTowerRewardRe);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MowTowerRewardReAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
