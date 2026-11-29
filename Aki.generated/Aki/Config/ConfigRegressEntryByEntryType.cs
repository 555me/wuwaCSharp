using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRegressEntryByEntryType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_regressactivity.db";

	private const string FILE = "h.回流活动(新).xlsx";

	private const string TABLE = "RegressEntry";

	private const string COMMAND = "select BinData from `RegressEntry` where EntryType=?";

	private const string KEY_PREFIX = "RegressEntryByEntryType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRegressEntryByEntryType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_regressactivity.db"),
			("文件", "h.回流活动(新).xlsx"),
			("表名", "RegressEntry"),
			("语句", "select BinData from `RegressEntry` where EntryType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_regressactivity.db", "select BinData from `RegressEntry` where EntryType=?");
	}

	public static IReadOnlyList<RegressEntry>? GetConfigList(int p0EntryType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RegressEntry> readOnlyList = (IReadOnlyList<RegressEntry>)ConfigCommon.GetConfig($"{"RegressEntryByEntryType"}#{p0EntryType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("EntryType", (object)p0EntryType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0EntryType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<RegressEntry> list = new List<RegressEntry>();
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
			RegressEntry rootAsRegressEntry = RegressEntry.GetRootAsRegressEntry(new ByteBuffer(array));
			list.Add(rootAsRegressEntry);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RegressEntryByEntryType"}#{p0EntryType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
