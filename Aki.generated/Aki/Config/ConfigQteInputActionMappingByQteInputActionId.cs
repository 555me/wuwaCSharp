using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQteInputActionMappingByQteInputActionId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_input_settings.db";

	private const string FILE = "s.输入配置.xlsx";

	private const string TABLE = "QteInputActionMapping";

	private const string COMMAND = "select BinData from `QteInputActionMapping` where QteInputActionId=?";

	private const string KEY_PREFIX = "QteInputActionMappingByQteInputActionId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQteInputActionMappingByQteInputActionId()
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
			("语句", "select BinData from `QteInputActionMapping` where QteInputActionId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_input_settings.db", "select BinData from `QteInputActionMapping` where QteInputActionId=?");
	}

	public static QteInputActionMapping? GetConfig(int p0QteInputActionId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"QteInputActionMappingByQteInputActionId"}#{p0QteInputActionId}");
			if (configBuffer != null)
			{
				return QteInputActionMapping.GetRootAsQteInputActionMapping(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("QteInputActionId", (object)p0QteInputActionId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0QteInputActionId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		QteInputActionMapping rootAsQteInputActionMapping = QteInputActionMapping.GetRootAsQteInputActionMapping(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"QteInputActionMappingByQteInputActionId"}#{p0QteInputActionId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsQteInputActionMapping;
	}
}
