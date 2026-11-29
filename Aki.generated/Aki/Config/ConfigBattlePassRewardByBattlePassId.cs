using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBattlePassRewardByBattlePassId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_battle_pass.db";

	private const string FILE = "z.战令.xlsx";

	private const string TABLE = "BattlePassReward";

	private const string COMMAND = "select BinData from `BattlePassReward` where BattlePassId=?";

	private const string KEY_PREFIX = "BattlePassRewardByBattlePassId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBattlePassRewardByBattlePassId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_battle_pass.db"),
			("文件", "z.战令.xlsx"),
			("表名", "BattlePassReward"),
			("语句", "select BinData from `BattlePassReward` where BattlePassId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_battle_pass.db", "select BinData from `BattlePassReward` where BattlePassId=?");
	}

	public static IReadOnlyList<BattlePassReward>? GetConfigList(int p0BattlePassId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BattlePassReward> readOnlyList = (IReadOnlyList<BattlePassReward>)ConfigCommon.GetConfig($"{"BattlePassRewardByBattlePassId"}#{p0BattlePassId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BattlePassId", (object)p0BattlePassId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BattlePassId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<BattlePassReward> list = new List<BattlePassReward>();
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
			BattlePassReward rootAsBattlePassReward = BattlePassReward.GetRootAsBattlePassReward(new ByteBuffer(array));
			list.Add(rootAsBattlePassReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"BattlePassRewardByBattlePassId"}#{p0BattlePassId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
