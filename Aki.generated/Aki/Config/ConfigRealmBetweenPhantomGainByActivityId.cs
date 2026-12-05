using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRealmBetweenPhantomGainByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_realmbetween.db";

	private const string FILE = "q.千岛路书3.5.xlsx";

	private const string TABLE = "RealmBetweenPhantomGain";

	private const string COMMAND = "select BinData from `RealmBetweenPhantomGain` where ActivityId=?";

	private const string KEY_PREFIX = "RealmBetweenPhantomGainByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRealmBetweenPhantomGainByActivityId()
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
			("表名", "RealmBetweenPhantomGain"),
			("语句", "select BinData from `RealmBetweenPhantomGain` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_realmbetween.db", "select BinData from `RealmBetweenPhantomGain` where ActivityId=?");
	}

	public static IReadOnlyList<RealmBetweenPhantomGain>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RealmBetweenPhantomGain> readOnlyList = (IReadOnlyList<RealmBetweenPhantomGain>)ConfigCommon.GetConfig($"{"RealmBetweenPhantomGainByActivityId"}#{p0ActivityId}");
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
		List<RealmBetweenPhantomGain> list = new List<RealmBetweenPhantomGain>();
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
			RealmBetweenPhantomGain rootAsRealmBetweenPhantomGain = RealmBetweenPhantomGain.GetRootAsRealmBetweenPhantomGain(new ByteBuffer(array));
			list.Add(rootAsRealmBetweenPhantomGain);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RealmBetweenPhantomGainByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
