using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFarmGoldDifficultyAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_farmgold.db";

	private const string FILE = "b.爆金币活动.xlsx";

	private const string TABLE = "FarmGoldDifficulty";

	private const string COMMAND = "select BinData from `FarmGoldDifficulty`";

	private const string KEY_PREFIX = "FarmGoldDifficultyAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFarmGoldDifficultyAll()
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
			("表名", "FarmGoldDifficulty"),
			("语句", "select BinData from `FarmGoldDifficulty`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_farmgold.db", "select BinData from `FarmGoldDifficulty`");
	}

	public static IReadOnlyList<FarmGoldDifficulty>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FarmGoldDifficulty> readOnlyList = (IReadOnlyList<FarmGoldDifficulty>)ConfigCommon.GetConfig("FarmGoldDifficultyAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FarmGoldDifficulty> list = new List<FarmGoldDifficulty>();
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
			FarmGoldDifficulty rootAsFarmGoldDifficulty = FarmGoldDifficulty.GetRootAsFarmGoldDifficulty(new ByteBuffer(array));
			list.Add(rootAsFarmGoldDifficulty);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FarmGoldDifficultyAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
