using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCircumEntryByEntryType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_circumfluence.db";

	private const string FILE = "h.回流活动.xlsx";

	private const string TABLE = "CircumEntry";

	private const string COMMAND = "select BinData from `CircumEntry` where EntryType=?";

	private const string KEY_PREFIX = "CircumEntryByEntryType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCircumEntryByEntryType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_circumfluence.db"),
			("文件", "h.回流活动.xlsx"),
			("表名", "CircumEntry"),
			("语句", "select BinData from `CircumEntry` where EntryType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_circumfluence.db", "select BinData from `CircumEntry` where EntryType=?");
	}

	public static IReadOnlyList<CircumEntry>? GetConfigList(int p0EntryType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CircumEntry> readOnlyList = (IReadOnlyList<CircumEntry>)ConfigCommon.GetConfig($"{"CircumEntryByEntryType"}#{p0EntryType}");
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
		List<CircumEntry> list = new List<CircumEntry>();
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
			CircumEntry rootAsCircumEntry = CircumEntry.GetRootAsCircumEntry(new ByteBuffer(array));
			list.Add(rootAsCircumEntry);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"CircumEntryByEntryType"}#{p0EntryType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
