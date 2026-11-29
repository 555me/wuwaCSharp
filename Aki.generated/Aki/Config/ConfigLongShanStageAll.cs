using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLongShanStageAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_longshanactivity.db";

	private const string FILE = "l.龙山主题活动.xlsx";

	private const string TABLE = "LongShanStage";

	private const string COMMAND = "select BinData from `LongShanStage` where ActivityId=?";

	private const string KEY_PREFIX = "LongShanStageAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLongShanStageAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_longshanactivity.db"),
			("文件", "l.龙山主题活动.xlsx"),
			("表名", "LongShanStage"),
			("语句", "select BinData from `LongShanStage` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_longshanactivity.db", "select BinData from `LongShanStage` where ActivityId=?");
	}

	public static IReadOnlyList<LongShanStage>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<LongShanStage> readOnlyList = (IReadOnlyList<LongShanStage>)ConfigCommon.GetConfig($"{"LongShanStageAll"}#{p0ActivityId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<LongShanStage> list = new List<LongShanStage>();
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
			LongShanStage rootAsLongShanStage = LongShanStage.GetRootAsLongShanStage(new ByteBuffer(array));
			list.Add(rootAsLongShanStage);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"LongShanStageAll"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
