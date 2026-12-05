using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRealmBetweenConfigByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_realmbetween.db";

	private const string FILE = "q.千岛路书3.5.xlsx";

	private const string TABLE = "RealmBetweenConfig";

	private const string COMMAND = "select BinData from `RealmBetweenConfig` where ActivityId=?";

	private const string KEY_PREFIX = "RealmBetweenConfigByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRealmBetweenConfigByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_realmbetween.db"),
			("文件", "q.千岛路书3.5.xlsx"),
			("表名", "RealmBetweenConfig"),
			("语句", "select BinData from `RealmBetweenConfig` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_realmbetween.db", "select BinData from `RealmBetweenConfig` where ActivityId=?");
	}

	public static RealmBetweenConfig? GetConfig(int p0ActivityId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RealmBetweenConfigByActivityId"}#{p0ActivityId}");
			if (configBuffer != null)
			{
				return RealmBetweenConfig.GetRootAsRealmBetweenConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		RealmBetweenConfig rootAsRealmBetweenConfig = RealmBetweenConfig.GetRootAsRealmBetweenConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RealmBetweenConfigByActivityId"}#{p0ActivityId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRealmBetweenConfig;
	}
}
