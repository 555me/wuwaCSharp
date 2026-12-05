using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTurntableAwardsByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_turntableactivity.db";

	private const string FILE = "z.转盘活动.xlsx";

	private const string TABLE = "TurntableAwards";

	private const string COMMAND = "select BinData from `TurntableAwards` where ActivityId = ?";

	private const string KEY_PREFIX = "TurntableAwardsByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTurntableAwardsByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_turntableactivity.db"),
			("文件", "z.转盘活动.xlsx"),
			("表名", "TurntableAwards"),
			("语句", "select BinData from `TurntableAwards` where ActivityId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_turntableactivity.db", "select BinData from `TurntableAwards` where ActivityId = ?");
	}

	public static IReadOnlyList<TurntableAwards>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TurntableAwards> readOnlyList = (IReadOnlyList<TurntableAwards>)ConfigCommon.GetConfig($"{"TurntableAwardsByActivityId"}#{p0ActivityId}");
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
		List<TurntableAwards> list = new List<TurntableAwards>();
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
			TurntableAwards rootAsTurntableAwards = TurntableAwards.GetRootAsTurntableAwards(new ByteBuffer(array));
			list.Add(rootAsTurntableAwards);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"TurntableAwardsByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
