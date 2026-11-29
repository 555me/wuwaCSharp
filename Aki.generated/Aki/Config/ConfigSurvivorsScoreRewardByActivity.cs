using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSurvivorsScoreRewardByActivity : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_survivors.db";

	private const string FILE = "x.幸存者_活动.xlsx";

	private const string TABLE = "SurvivorsScoreReward";

	private const string COMMAND = "select BinData from `SurvivorsScoreReward` where Activity=?";

	private const string KEY_PREFIX = "SurvivorsScoreRewardByActivity";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSurvivorsScoreRewardByActivity()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_survivors.db"),
			("文件", "x.幸存者_活动.xlsx"),
			("表名", "SurvivorsScoreReward"),
			("语句", "select BinData from `SurvivorsScoreReward` where Activity=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_survivors.db", "select BinData from `SurvivorsScoreReward` where Activity=?");
	}

	public static IReadOnlyList<SurvivorsScoreReward>? GetConfigList(int p0Activity, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SurvivorsScoreReward> readOnlyList = (IReadOnlyList<SurvivorsScoreReward>)ConfigCommon.GetConfig($"{"SurvivorsScoreRewardByActivity"}#{p0Activity}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Activity", (object)p0Activity));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Activity, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SurvivorsScoreReward> list = new List<SurvivorsScoreReward>();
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
			SurvivorsScoreReward rootAsSurvivorsScoreReward = SurvivorsScoreReward.GetRootAsSurvivorsScoreReward(new ByteBuffer(array));
			list.Add(rootAsSurvivorsScoreReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SurvivorsScoreRewardByActivity"}#{p0Activity}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
