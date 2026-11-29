using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDualSenseLightBarAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_input_settings.db";

	private const string FILE = "s.输入配置.xlsx";

	private const string TABLE = "DualSenseLightBar";

	private const string COMMAND = "select BinData from `DualSenseLightBar`";

	private const string KEY_PREFIX = "DualSenseLightBarAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDualSenseLightBarAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_input_settings.db"),
			("文件", "s.输入配置.xlsx"),
			("表名", "DualSenseLightBar"),
			("语句", "select BinData from `DualSenseLightBar`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_input_settings.db", "select BinData from `DualSenseLightBar`");
	}

	public static IReadOnlyList<DualSenseLightBar>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DualSenseLightBar> readOnlyList = (IReadOnlyList<DualSenseLightBar>)ConfigCommon.GetConfig("DualSenseLightBarAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DualSenseLightBar> list = new List<DualSenseLightBar>();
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
			DualSenseLightBar rootAsDualSenseLightBar = DualSenseLightBar.GetRootAsDualSenseLightBar(new ByteBuffer(array));
			list.Add(rootAsDualSenseLightBar);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DualSenseLightBarAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
