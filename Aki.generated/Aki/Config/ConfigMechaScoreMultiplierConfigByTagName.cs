using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaScoreMultiplierConfigByTagName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mechascoreconfig.db";

	private const string FILE = "j.机甲赛道计分配置.xlsx";

	private const string TABLE = "MechaScoreMultiplierConfig";

	private const string COMMAND = "select BinData from `MechaScoreMultiplierConfig` where TagName = ?";

	private const string KEY_PREFIX = "MechaScoreMultiplierConfigByTagName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaScoreMultiplierConfigByTagName()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mechascoreconfig.db"),
			("文件", "j.机甲赛道计分配置.xlsx"),
			("表名", "MechaScoreMultiplierConfig"),
			("语句", "select BinData from `MechaScoreMultiplierConfig` where TagName = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mechascoreconfig.db", "select BinData from `MechaScoreMultiplierConfig` where TagName = ?");
	}

	public static MechaScoreMultiplierConfig? GetConfig(string p0TagName, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("MechaScoreMultiplierConfigByTagName#" + p0TagName);
			if (configBuffer != null)
			{
				return MechaScoreMultiplierConfig.GetRootAsMechaScoreMultiplierConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TagName", (object)p0TagName));
		if (!ConfigCommon.BindString(HandleId, 1, p0TagName, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		MechaScoreMultiplierConfig rootAsMechaScoreMultiplierConfig = MechaScoreMultiplierConfig.GetRootAsMechaScoreMultiplierConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("MechaScoreMultiplierConfigByTagName#" + p0TagName, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMechaScoreMultiplierConfig;
	}
}
