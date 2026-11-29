using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRolePropertyGrowthByLevelAndBreachLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_property.db";

	private const string FILE = "s.属性.xlsx";

	private const string TABLE = "RolePropertyGrowth";

	private const string COMMAND = "select BinData from `RolePropertyGrowth` where Level = ? AND BreachLevel = ?";

	private const string KEY_PREFIX = "RolePropertyGrowthByLevelAndBreachLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRolePropertyGrowthByLevelAndBreachLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_property.db"),
			("文件", "s.属性.xlsx"),
			("表名", "RolePropertyGrowth"),
			("语句", "select BinData from `RolePropertyGrowth` where Level = ? AND BreachLevel = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_property.db", "select BinData from `RolePropertyGrowth` where Level = ? AND BreachLevel = ?");
	}

	public static RolePropertyGrowth? GetConfig(int p0Level, int p1BreachLevel, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RolePropertyGrowthByLevelAndBreachLevel"}#{p0Level}#{p1BreachLevel}");
			if (configBuffer != null)
			{
				return RolePropertyGrowth.GetRootAsRolePropertyGrowth(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p0Level));
		((List<(string, object)>)(object)LogPair).Add(("BreachLevel", (object)p1BreachLevel));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Level, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1BreachLevel, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RolePropertyGrowth rootAsRolePropertyGrowth = RolePropertyGrowth.GetRootAsRolePropertyGrowth(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RolePropertyGrowthByLevelAndBreachLevel"}#{p0Level}#{p1BreachLevel}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRolePropertyGrowth;
	}
}
