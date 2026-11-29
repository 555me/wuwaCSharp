using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigConsumptiveActivityAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_consumptiveactivity.db";

	private const string FILE = "l.累消活动.xlsx";

	private const string TABLE = "ConsumptiveActivity";

	private const string COMMAND = "select BinData from `ConsumptiveActivity`";

	private const string KEY_PREFIX = "ConsumptiveActivityAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigConsumptiveActivityAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_consumptiveactivity.db"),
			("文件", "l.累消活动.xlsx"),
			("表名", "ConsumptiveActivity"),
			("语句", "select BinData from `ConsumptiveActivity`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_consumptiveactivity.db", "select BinData from `ConsumptiveActivity`");
	}

	public static IReadOnlyList<ConsumptiveActivity>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ConsumptiveActivity> readOnlyList = (IReadOnlyList<ConsumptiveActivity>)ConfigCommon.GetConfig("ConsumptiveActivityAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ConsumptiveActivity> list = new List<ConsumptiveActivity>();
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
			ConsumptiveActivity rootAsConsumptiveActivity = ConsumptiveActivity.GetRootAsConsumptiveActivity(new ByteBuffer(array));
			list.Add(rootAsConsumptiveActivity);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ConsumptiveActivityAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
