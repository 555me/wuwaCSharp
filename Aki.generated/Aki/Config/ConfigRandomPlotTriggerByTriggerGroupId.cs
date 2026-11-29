using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRandomPlotTriggerByTriggerGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_randomplot.db";

	private const string FILE = "x.系统随机剧情.xlsx";

	private const string TABLE = "RandomPlotTrigger";

	private const string COMMAND = "select BinData from `RandomPlotTrigger` where TriggerGroupId=?";

	private const string KEY_PREFIX = "RandomPlotTriggerByTriggerGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRandomPlotTriggerByTriggerGroupId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_randomplot.db"),
			("文件", "x.系统随机剧情.xlsx"),
			("表名", "RandomPlotTrigger"),
			("语句", "select BinData from `RandomPlotTrigger` where TriggerGroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_randomplot.db", "select BinData from `RandomPlotTrigger` where TriggerGroupId=?");
	}

	public static IReadOnlyList<RandomPlotTrigger>? GetConfigList(int p0TriggerGroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RandomPlotTrigger> readOnlyList = (IReadOnlyList<RandomPlotTrigger>)ConfigCommon.GetConfig($"{"RandomPlotTriggerByTriggerGroupId"}#{p0TriggerGroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TriggerGroupId", (object)p0TriggerGroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TriggerGroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<RandomPlotTrigger> list = new List<RandomPlotTrigger>();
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
			RandomPlotTrigger rootAsRandomPlotTrigger = RandomPlotTrigger.GetRootAsRandomPlotTrigger(new ByteBuffer(array));
			list.Add(rootAsRandomPlotTrigger);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RandomPlotTriggerByTriggerGroupId"}#{p0TriggerGroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
