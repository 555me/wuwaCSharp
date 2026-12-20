using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMainLineQuestByRegionId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mainlineprogress.db";

	private const string FILE = "z.主线进度系统.xlsx";

	private const string TABLE = "MainLineQuest";

	private const string COMMAND = "select BinData from `MainLineQuest` where RegionId=?";

	private const string KEY_PREFIX = "MainLineQuestByRegionId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMainLineQuestByRegionId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mainlineprogress.db"),
			("文件", "z.主线进度系统.xlsx"),
			("表名", "MainLineQuest"),
			("语句", "select BinData from `MainLineQuest` where RegionId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mainlineprogress.db", "select BinData from `MainLineQuest` where RegionId=?");
	}

	public static IReadOnlyList<MainLineQuest>? GetConfigList(int p0RegionId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MainLineQuest> readOnlyList = (IReadOnlyList<MainLineQuest>)ConfigCommon.GetConfig($"{"MainLineQuestByRegionId"}#{p0RegionId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RegionId", (object)p0RegionId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RegionId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MainLineQuest> list = new List<MainLineQuest>();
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
			MainLineQuest rootAsMainLineQuest = MainLineQuest.GetRootAsMainLineQuest(new ByteBuffer(array));
			list.Add(rootAsMainLineQuest);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MainLineQuestByRegionId"}#{p0RegionId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
