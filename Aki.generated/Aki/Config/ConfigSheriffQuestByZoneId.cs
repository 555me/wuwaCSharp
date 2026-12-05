using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSheriffQuestByZoneId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_sheriff.db";

	private const string FILE = "m.明慎台系统.xlsx";

	private const string TABLE = "SheriffQuest";

	private const string COMMAND = "select BinData from `SheriffQuest` where SheriffZoneId=?";

	private const string KEY_PREFIX = "SheriffQuestByZoneId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSheriffQuestByZoneId()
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
			("表名", "SheriffQuest"),
			("语句", "select BinData from `SheriffQuest` where SheriffZoneId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_sheriff.db", "select BinData from `SheriffQuest` where SheriffZoneId=?");
	}

	public static IReadOnlyList<SheriffQuest>? GetConfigList(int p0SheriffZoneId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SheriffQuest> readOnlyList = (IReadOnlyList<SheriffQuest>)ConfigCommon.GetConfig($"{"SheriffQuestByZoneId"}#{p0SheriffZoneId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SheriffZoneId", (object)p0SheriffZoneId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SheriffZoneId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SheriffQuest> list = new List<SheriffQuest>();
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
			SheriffQuest rootAsSheriffQuest = SheriffQuest.GetRootAsSheriffQuest(new ByteBuffer(array));
			list.Add(rootAsSheriffQuest);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SheriffQuestByZoneId"}#{p0SheriffZoneId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
