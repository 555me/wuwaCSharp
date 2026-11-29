using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCircumScoreRewardAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_circumfluence.db";

	private const string FILE = "h.回流活动.xlsx";

	private const string TABLE = "CircumScoreReward";

	private const string COMMAND = "select BinData from `CircumScoreReward`";

	private const string KEY_PREFIX = "CircumScoreRewardAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCircumScoreRewardAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_circumfluence.db"),
			("文件", "h.回流活动.xlsx"),
			("表名", "CircumScoreReward"),
			("语句", "select BinData from `CircumScoreReward`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_circumfluence.db", "select BinData from `CircumScoreReward`");
	}

	public static IReadOnlyList<CircumScoreReward>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CircumScoreReward> readOnlyList = (IReadOnlyList<CircumScoreReward>)ConfigCommon.GetConfig("CircumScoreRewardAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<CircumScoreReward> list = new List<CircumScoreReward>();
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
			CircumScoreReward rootAsCircumScoreReward = CircumScoreReward.GetRootAsCircumScoreReward(new ByteBuffer(array));
			list.Add(rootAsCircumScoreReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("CircumScoreRewardAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
