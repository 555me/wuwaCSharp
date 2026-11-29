using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFarmGoldScoreAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_farmgold.db";

	private const string FILE = "b.爆金币活动.xlsx";

	private const string TABLE = "FarmGoldScore";

	private const string COMMAND = "select BinData from `FarmGoldScore`";

	private const string KEY_PREFIX = "FarmGoldScoreAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFarmGoldScoreAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_farmgold.db"),
			("文件", "b.爆金币活动.xlsx"),
			("表名", "FarmGoldScore"),
			("语句", "select BinData from `FarmGoldScore`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_farmgold.db", "select BinData from `FarmGoldScore`");
	}

	public static IReadOnlyList<FarmGoldScore>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FarmGoldScore> readOnlyList = (IReadOnlyList<FarmGoldScore>)ConfigCommon.GetConfig("FarmGoldScoreAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FarmGoldScore> list = new List<FarmGoldScore>();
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
			FarmGoldScore rootAsFarmGoldScore = FarmGoldScore.GetRootAsFarmGoldScore(new ByteBuffer(array));
			list.Add(rootAsFarmGoldScore);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FarmGoldScoreAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
