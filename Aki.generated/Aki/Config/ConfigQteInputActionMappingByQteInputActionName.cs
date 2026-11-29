using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQteInputActionMappingByQteInputActionName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_input_settings.db";

	private const string FILE = "s.输入配置.xlsx";

	private const string TABLE = "QteInputActionMapping";

	private const string COMMAND = "select BinData from `QteInputActionMapping` where QteInputActionName=?";

	private const string KEY_PREFIX = "QteInputActionMappingByQteInputActionName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQteInputActionMappingByQteInputActionName()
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
			("表名", "QteInputActionMapping"),
			("语句", "select BinData from `QteInputActionMapping` where QteInputActionName=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_input_settings.db", "select BinData from `QteInputActionMapping` where QteInputActionName=?");
	}

	public static IReadOnlyList<QteInputActionMapping>? GetConfigList(string p0QteInputActionName, bool useCache = true)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<QteInputActionMapping> readOnlyList = (IReadOnlyList<QteInputActionMapping>)ConfigCommon.GetConfig("QteInputActionMappingByQteInputActionName#" + p0QteInputActionName);
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("QteInputActionName", (object)p0QteInputActionName));
		if (!ConfigCommon.BindString(HandleId, 1, p0QteInputActionName, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<QteInputActionMapping> list = new List<QteInputActionMapping>();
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
			QteInputActionMapping rootAsQteInputActionMapping = QteInputActionMapping.GetRootAsQteInputActionMapping(new ByteBuffer(array));
			list.Add(rootAsQteInputActionMapping);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("QteInputActionMappingByQteInputActionName#" + p0QteInputActionName, (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
