using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFarmGoldActivityAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_farmgold.db";

	private const string FILE = "b.爆金币活动.xlsx";

	private const string TABLE = "FarmGoldActivity";

	private const string COMMAND = "select BinData from `FarmGoldActivity`";

	private const string KEY_PREFIX = "FarmGoldActivityAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFarmGoldActivityAll()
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
			("表名", "FarmGoldActivity"),
			("语句", "select BinData from `FarmGoldActivity`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_farmgold.db", "select BinData from `FarmGoldActivity`");
	}

	public static IReadOnlyList<FarmGoldActivity>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FarmGoldActivity> readOnlyList = (IReadOnlyList<FarmGoldActivity>)ConfigCommon.GetConfig("FarmGoldActivityAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FarmGoldActivity> list = new List<FarmGoldActivity>();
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
			FarmGoldActivity rootAsFarmGoldActivity = FarmGoldActivity.GetRootAsFarmGoldActivity(new ByteBuffer(array));
			list.Add(rootAsFarmGoldActivity);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FarmGoldActivityAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
