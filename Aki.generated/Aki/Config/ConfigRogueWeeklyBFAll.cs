using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRogueWeeklyBFAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_weeklyrogue.db";

	private const string FILE = "r.肉鸽周常黑石花奖励.xlsx";

	private const string TABLE = "RogueWeeklyBF";

	private const string COMMAND = "select BinData from `RogueWeeklyBF`";

	private const string KEY_PREFIX = "RogueWeeklyBFAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRogueWeeklyBFAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_weeklyrogue.db"),
			("文件", "r.肉鸽周常黑石花奖励.xlsx"),
			("表名", "RogueWeeklyBF"),
			("语句", "select BinData from `RogueWeeklyBF`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_weeklyrogue.db", "select BinData from `RogueWeeklyBF`");
	}

	public static IReadOnlyList<RogueWeeklyBF>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RogueWeeklyBF> readOnlyList = (IReadOnlyList<RogueWeeklyBF>)ConfigCommon.GetConfig("RogueWeeklyBFAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RogueWeeklyBF> list = new List<RogueWeeklyBF>();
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
			RogueWeeklyBF rootAsRogueWeeklyBF = RogueWeeklyBF.GetRootAsRogueWeeklyBF(new ByteBuffer(array));
			list.Add(rootAsRogueWeeklyBF);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RogueWeeklyBFAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
