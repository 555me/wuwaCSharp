using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAbnormalDamageConfigByLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_abnormaldamage.db";

	private const string FILE = "y.异常伤害.xlsx";

	private const string TABLE = "AbnormalDamageConfig";

	private const string COMMAND = "select BinData from `AbnormalDamageConfig` where Level=?";

	private const string KEY_PREFIX = "AbnormalDamageConfigByLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAbnormalDamageConfigByLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_abnormaldamage.db"),
			("文件", "y.异常伤害.xlsx"),
			("表名", "AbnormalDamageConfig"),
			("语句", "select BinData from `AbnormalDamageConfig` where Level=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_abnormaldamage.db", "select BinData from `AbnormalDamageConfig` where Level=?");
	}

	public static AbnormalDamageConfig? GetConfig(int p0Level, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"AbnormalDamageConfigByLevel"}#{p0Level}");
			if (configBuffer != null)
			{
				return AbnormalDamageConfig.GetRootAsAbnormalDamageConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p0Level));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Level, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		AbnormalDamageConfig rootAsAbnormalDamageConfig = AbnormalDamageConfig.GetRootAsAbnormalDamageConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"AbnormalDamageConfigByLevel"}#{p0Level}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsAbnormalDamageConfig;
	}
}
