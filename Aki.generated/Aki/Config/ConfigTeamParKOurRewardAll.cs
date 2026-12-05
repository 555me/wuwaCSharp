using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTeamParKOurRewardAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_teamparkour.db";

	private const string FILE = "l.联机跑酷活动.xlsx";

	private const string TABLE = "TeamParKOurReward";

	private const string COMMAND = "select BinData from `TeamParKOurReward`";

	private const string KEY_PREFIX = "TeamParKOurRewardAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTeamParKOurRewardAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_teamparkour.db"),
			("文件", "l.联机跑酷活动.xlsx"),
			("表名", "TeamParKOurReward"),
			("语句", "select BinData from `TeamParKOurReward`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_teamparkour.db", "select BinData from `TeamParKOurReward`");
	}

	public static IReadOnlyList<TeamParKOurReward>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TeamParKOurReward> readOnlyList = (IReadOnlyList<TeamParKOurReward>)ConfigCommon.GetConfig("TeamParKOurRewardAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<TeamParKOurReward> list = new List<TeamParKOurReward>();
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
			TeamParKOurReward rootAsTeamParKOurReward = TeamParKOurReward.GetRootAsTeamParKOurReward(new ByteBuffer(array));
			list.Add(rootAsTeamParKOurReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("TeamParKOurRewardAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
