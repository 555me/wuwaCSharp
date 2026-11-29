using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSheriffProgressBySheriffAnomalyId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_sheriff.db";

	private const string FILE = "m.明慎台系统.xlsx";

	private const string TABLE = "SheriffProgress";

	private const string COMMAND = "select BinData from `SheriffProgress` where SheriffAnomalyId=?";

	private const string KEY_PREFIX = "SheriffProgressBySheriffAnomalyId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSheriffProgressBySheriffAnomalyId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_sheriff.db"),
			("文件", "m.明慎台系统.xlsx"),
			("表名", "SheriffProgress"),
			("语句", "select BinData from `SheriffProgress` where SheriffAnomalyId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_sheriff.db", "select BinData from `SheriffProgress` where SheriffAnomalyId=?");
	}

	public static IReadOnlyList<SheriffProgress>? GetConfigList(int p0SheriffAnomalyId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SheriffProgress> readOnlyList = (IReadOnlyList<SheriffProgress>)ConfigCommon.GetConfig($"{"SheriffProgressBySheriffAnomalyId"}#{p0SheriffAnomalyId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SheriffAnomalyId", (object)p0SheriffAnomalyId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SheriffAnomalyId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SheriffProgress> list = new List<SheriffProgress>();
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
			SheriffProgress rootAsSheriffProgress = SheriffProgress.GetRootAsSheriffProgress(new ByteBuffer(array));
			list.Add(rootAsSheriffProgress);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SheriffProgressBySheriffAnomalyId"}#{p0SheriffAnomalyId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
