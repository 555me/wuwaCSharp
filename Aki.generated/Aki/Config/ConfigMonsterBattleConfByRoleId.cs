using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMonsterBattleConfByRoleId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_monster_info.db";

	private const string FILE = "g.怪物战斗配置.xlsx";

	private const string TABLE = "MonsterBattleConf";

	private const string COMMAND = "select BinData from `MonsterBattleConf` where RoleMappingId=?";

	private const string KEY_PREFIX = "MonsterBattleConfByRoleId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMonsterBattleConfByRoleId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_monster_info.db"),
			("文件", "g.怪物战斗配置.xlsx"),
			("表名", "MonsterBattleConf"),
			("语句", "select BinData from `MonsterBattleConf` where RoleMappingId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_monster_info.db", "select BinData from `MonsterBattleConf` where RoleMappingId=?");
	}

	public static MonsterBattleConf? GetConfig(int p0RoleMappingId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MonsterBattleConfByRoleId"}#{p0RoleMappingId}");
			if (configBuffer != null)
			{
				return MonsterBattleConf.GetRootAsMonsterBattleConf(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleMappingId", (object)p0RoleMappingId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleMappingId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		MonsterBattleConf rootAsMonsterBattleConf = MonsterBattleConf.GetRootAsMonsterBattleConf(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MonsterBattleConfByRoleId"}#{p0RoleMappingId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMonsterBattleConf;
	}
}
