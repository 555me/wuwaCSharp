using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTotalTopUpRoleViewConfigByItemId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_totaltopup.db";

	private const string FILE = "l.累充活动.xlsx";

	private const string TABLE = "TotalTopUpRoleViewConfig";

	private const string COMMAND = "select BinData from `TotalTopUpRoleViewConfig` where ItemId=?";

	private const string KEY_PREFIX = "TotalTopUpRoleViewConfigByItemId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTotalTopUpRoleViewConfigByItemId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_totaltopup.db"),
			("文件", "l.累充活动.xlsx"),
			("表名", "TotalTopUpRoleViewConfig"),
			("语句", "select BinData from `TotalTopUpRoleViewConfig` where ItemId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_totaltopup.db", "select BinData from `TotalTopUpRoleViewConfig` where ItemId=?");
	}

	public static TotalTopUpRoleViewConfig? GetConfig(int p0ItemId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"TotalTopUpRoleViewConfigByItemId"}#{p0ItemId}");
			if (configBuffer != null)
			{
				return TotalTopUpRoleViewConfig.GetRootAsTotalTopUpRoleViewConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ItemId", (object)p0ItemId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ItemId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		TotalTopUpRoleViewConfig rootAsTotalTopUpRoleViewConfig = TotalTopUpRoleViewConfig.GetRootAsTotalTopUpRoleViewConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"TotalTopUpRoleViewConfigByItemId"}#{p0ItemId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsTotalTopUpRoleViewConfig;
	}
}
