using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPlotHandBookConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_plothandbook.db";

	private const string FILE = "UniverseEditor/PlotHandBook/剧情图鉴_Json_PlotHandBook.csv";

	private const string TABLE = "PlotHandBookConfig";

	private const string COMMAND = "select BinData from `PlotHandBookConfig`";

	private const string KEY_PREFIX = "PlotHandBookConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPlotHandBookConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_plothandbook.db"),
			("文件", "UniverseEditor/PlotHandBook/剧情图鉴_Json_PlotHandBook.csv"),
			("表名", "PlotHandBookConfig"),
			("语句", "select BinData from `PlotHandBookConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_plothandbook.db", "select BinData from `PlotHandBookConfig`");
	}

	public static IReadOnlyList<PlotHandBookConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PlotHandBookConfig> readOnlyList = (IReadOnlyList<PlotHandBookConfig>)ConfigCommon.GetConfig("PlotHandBookConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PlotHandBookConfig> list = new List<PlotHandBookConfig>();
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
			PlotHandBookConfig rootAsPlotHandBookConfig = PlotHandBookConfig.GetRootAsPlotHandBookConfig(new ByteBuffer(array));
			list.Add(rootAsPlotHandBookConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PlotHandBookConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
