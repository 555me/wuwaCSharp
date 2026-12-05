using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBattleScoreLevelConfByGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_battlescore.db";

	private const string FILE = "z.战斗评分.xlsx";

	private const string TABLE = "BattleScoreLevelConf";

	private const string COMMAND = "select BinData from `BattleScoreLevelConf` where GroupId=?";

	private const string KEY_PREFIX = "BattleScoreLevelConfByGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBattleScoreLevelConfByGroupId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_battlescore.db"),
			("文件", "z.战斗评分.xlsx"),
			("表名", "BattleScoreLevelConf"),
			("语句", "select BinData from `BattleScoreLevelConf` where GroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_battlescore.db", "select BinData from `BattleScoreLevelConf` where GroupId=?");
	}

	public static IReadOnlyList<BattleScoreLevelConf>? GetConfigList(int p0GroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BattleScoreLevelConf> readOnlyList = (IReadOnlyList<BattleScoreLevelConf>)ConfigCommon.GetConfig($"{"BattleScoreLevelConfByGroupId"}#{p0GroupId}");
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
		List<BattleScoreLevelConf> list = new List<BattleScoreLevelConf>();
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
			BattleScoreLevelConf rootAsBattleScoreLevelConf = BattleScoreLevelConf.GetRootAsBattleScoreLevelConf(new ByteBuffer(array));
			list.Add(rootAsBattleScoreLevelConf);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"BattleScoreLevelConfByGroupId"}#{p0GroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
