using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPreheatSignReAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_preheat.db";

	private const string FILE = "y.预热签到活动.xlsx";

	private const string TABLE = "PreheatSignRe";

	private const string COMMAND = "select BinData from `PreheatSignRe`";

	private const string KEY_PREFIX = "PreheatSignReAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPreheatSignReAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_preheat.db"),
			("文件", "y.预热签到活动.xlsx"),
			("表名", "PreheatSignRe"),
			("语句", "select BinData from `PreheatSignRe`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_preheat.db", "select BinData from `PreheatSignRe`");
	}

	public static IReadOnlyList<PreheatSignRe>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PreheatSignRe> readOnlyList = (IReadOnlyList<PreheatSignRe>)ConfigCommon.GetConfig("PreheatSignReAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PreheatSignRe> list = new List<PreheatSignRe>();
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
			PreheatSignRe rootAsPreheatSignRe = PreheatSignRe.GetRootAsPreheatSignRe(new ByteBuffer(array));
			list.Add(rootAsPreheatSignRe);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PreheatSignReAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
