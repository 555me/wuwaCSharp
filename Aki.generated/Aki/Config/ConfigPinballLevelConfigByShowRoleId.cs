using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPinballLevelConfigByShowRoleId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_pinballbattle.db";

	private const string FILE = "x.星弹奇游_关卡.xlsx";

	private const string TABLE = "PinballLevelConfig";

	private const string COMMAND = "select BinData from `PinballLevelConfig` where ShowRoleId=?";

	private const string KEY_PREFIX = "PinballLevelConfigByShowRoleId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPinballLevelConfigByShowRoleId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_pinballbattle.db"),
			("文件", "x.星弹奇游_关卡.xlsx"),
			("表名", "PinballLevelConfig"),
			("语句", "select BinData from `PinballLevelConfig` where ShowRoleId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_pinballbattle.db", "select BinData from `PinballLevelConfig` where ShowRoleId=?");
	}

	public static PinballLevelConfig? GetConfig(int p0ShowRoleId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"PinballLevelConfigByShowRoleId"}#{p0ShowRoleId}");
			if (configBuffer != null)
			{
				return PinballLevelConfig.GetRootAsPinballLevelConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ShowRoleId", (object)p0ShowRoleId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ShowRoleId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PinballLevelConfig rootAsPinballLevelConfig = PinballLevelConfig.GetRootAsPinballLevelConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"PinballLevelConfigByShowRoleId"}#{p0ShowRoleId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPinballLevelConfig;
	}
}
