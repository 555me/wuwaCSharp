using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLivenessAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_daily_activity.db";

	private const string FILE = "h.活跃度.xlsx";

	private const string TABLE = "Liveness";

	private const string COMMAND = "select BinData from `Liveness`";

	private const string KEY_PREFIX = "LivenessAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLivenessAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_daily_activity.db"),
			("文件", "h.活跃度.xlsx"),
			("表名", "Liveness"),
			("语句", "select BinData from `Liveness`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_daily_activity.db", "select BinData from `Liveness`");
	}

	public static IReadOnlyList<Liveness>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Liveness> readOnlyList = (IReadOnlyList<Liveness>)ConfigCommon.GetConfig("LivenessAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<Liveness> list = new List<Liveness>();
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
			Liveness rootAsLiveness = Liveness.GetRootAsLiveness(new ByteBuffer(array));
			list.Add(rootAsLiveness);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("LivenessAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
