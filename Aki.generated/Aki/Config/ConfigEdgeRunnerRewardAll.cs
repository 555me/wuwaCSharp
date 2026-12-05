using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEdgeRunnerRewardAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_edgerunner.db";

	private const string FILE = "b.边缘行者联动.xlsx";

	private const string TABLE = "EdgeRunnerReward";

	private const string COMMAND = "select BinData from `EdgeRunnerReward`";

	private const string KEY_PREFIX = "EdgeRunnerRewardAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEdgeRunnerRewardAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_edgerunner.db"),
			("文件", "b.边缘行者联动.xlsx"),
			("表名", "EdgeRunnerReward"),
			("语句", "select BinData from `EdgeRunnerReward`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_edgerunner.db", "select BinData from `EdgeRunnerReward`");
	}

	public static IReadOnlyList<EdgeRunnerReward>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EdgeRunnerReward> readOnlyList = (IReadOnlyList<EdgeRunnerReward>)ConfigCommon.GetConfig("EdgeRunnerRewardAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<EdgeRunnerReward> list = new List<EdgeRunnerReward>();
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
			EdgeRunnerReward rootAsEdgeRunnerReward = EdgeRunnerReward.GetRootAsEdgeRunnerReward(new ByteBuffer(array));
			list.Add(rootAsEdgeRunnerReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("EdgeRunnerRewardAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
