using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleTowerRewardByTabId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roletower.db";

	private const string FILE = "j.角色爬塔_局外.xlsx";

	private const string TABLE = "RoleTowerReward";

	private const string COMMAND = "select BinData from `RoleTowerReward` where TabId=?";

	private const string KEY_PREFIX = "RoleTowerRewardByTabId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleTowerRewardByTabId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roletower.db"),
			("文件", "j.角色爬塔_局外.xlsx"),
			("表名", "RoleTowerReward"),
			("语句", "select BinData from `RoleTowerReward` where TabId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roletower.db", "select BinData from `RoleTowerReward` where TabId=?");
	}

	public static IReadOnlyList<RoleTowerReward>? GetConfigList(int p0TabId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleTowerReward> readOnlyList = (IReadOnlyList<RoleTowerReward>)ConfigCommon.GetConfig($"{"RoleTowerRewardByTabId"}#{p0TabId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TabId", (object)p0TabId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TabId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<RoleTowerReward> list = new List<RoleTowerReward>();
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
			RoleTowerReward rootAsRoleTowerReward = RoleTowerReward.GetRootAsRoleTowerReward(new ByteBuffer(array));
			list.Add(rootAsRoleTowerReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RoleTowerRewardByTabId"}#{p0TabId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
