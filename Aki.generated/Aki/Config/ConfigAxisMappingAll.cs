using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAxisMappingAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_input_settings.db";

	private const string FILE = "s.输入配置.xlsx";

	private const string TABLE = "AxisMapping";

	private const string COMMAND = "select BinData from `AxisMapping`";

	private const string KEY_PREFIX = "AxisMappingAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAxisMappingAll()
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
			("表名", "AxisMapping"),
			("语句", "select BinData from `AxisMapping`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_input_settings.db", "select BinData from `AxisMapping`");
	}

	public static IReadOnlyList<AxisMapping>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AxisMapping> readOnlyList = (IReadOnlyList<AxisMapping>)ConfigCommon.GetConfig("AxisMappingAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AxisMapping> list = new List<AxisMapping>();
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
			AxisMapping rootAsAxisMapping = AxisMapping.GetRootAsAxisMapping(new ByteBuffer(array));
			list.Add(rootAsAxisMapping);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AxisMappingAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
