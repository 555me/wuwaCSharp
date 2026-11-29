using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTrapDefenseMonsterGroupConfigById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_trapdefensemonstergroupconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/t.塔防怪物组配置/*.csv*";

	private const string TABLE = "TrapDefenseMonsterGroupConfig";

	private const string COMMAND = "select BinData from `TrapDefenseMonsterGroupConfig` where Id=?";

	private const string KEY_PREFIX = "TrapDefenseMonsterGroupConfigById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTrapDefenseMonsterGroupConfigById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_trapdefensemonstergroupconfig.db"),
			("文件", "k.可视化编辑/c.Csv/t.塔防怪物组配置/*.csv*"),
			("表名", "TrapDefenseMonsterGroupConfig"),
			("语句", "select BinData from `TrapDefenseMonsterGroupConfig` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_trapdefensemonstergroupconfig.db", "select BinData from `TrapDefenseMonsterGroupConfig` where Id=?");
	}

	public static TrapDefenseMonsterGroupConfig? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"TrapDefenseMonsterGroupConfigById"}#{p0Id}");
			if (configBuffer != null)
			{
				return TrapDefenseMonsterGroupConfig.GetRootAsTrapDefenseMonsterGroupConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		TrapDefenseMonsterGroupConfig rootAsTrapDefenseMonsterGroupConfig = TrapDefenseMonsterGroupConfig.GetRootAsTrapDefenseMonsterGroupConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"TrapDefenseMonsterGroupConfigById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsTrapDefenseMonsterGroupConfig;
	}
}
