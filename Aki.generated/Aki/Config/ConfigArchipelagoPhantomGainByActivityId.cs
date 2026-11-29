using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigArchipelagoPhantomGainByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_archipelago.db";

	private const string FILE = "q.千岛路书4.0.xlsx";

	private const string TABLE = "ArchipelagoPhantomGain";

	private const string COMMAND = "select BinData from `ArchipelagoPhantomGain` where ActivityId=?";

	private const string KEY_PREFIX = "ArchipelagoPhantomGainByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigArchipelagoPhantomGainByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_archipelago.db"),
			("文件", "q.千岛路书4.0.xlsx"),
			("表名", "ArchipelagoPhantomGain"),
			("语句", "select BinData from `ArchipelagoPhantomGain` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_archipelago.db", "select BinData from `ArchipelagoPhantomGain` where ActivityId=?");
	}

	public static IReadOnlyList<ArchipelagoPhantomGain>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ArchipelagoPhantomGain> readOnlyList = (IReadOnlyList<ArchipelagoPhantomGain>)ConfigCommon.GetConfig($"{"ArchipelagoPhantomGainByActivityId"}#{p0ActivityId}");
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
		List<ArchipelagoPhantomGain> list = new List<ArchipelagoPhantomGain>();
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
			ArchipelagoPhantomGain rootAsArchipelagoPhantomGain = ArchipelagoPhantomGain.GetRootAsArchipelagoPhantomGain(new ByteBuffer(array));
			list.Add(rootAsArchipelagoPhantomGain);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"ArchipelagoPhantomGainByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
