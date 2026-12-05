using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleDevLevelLimitByProjectNum : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roledev.db";

	private const string FILE = "g.共鸣者培养计划.xlsx";

	private const string TABLE = "RoleDevLevelLimit";

	private const string COMMAND = "select BinData from `RoleDevLevelLimit` where ProjectNum=?";

	private const string KEY_PREFIX = "RoleDevLevelLimitByProjectNum";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleDevLevelLimitByProjectNum()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roledev.db"),
			("文件", "g.共鸣者培养计划.xlsx"),
			("表名", "RoleDevLevelLimit"),
			("语句", "select BinData from `RoleDevLevelLimit` where ProjectNum=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roledev.db", "select BinData from `RoleDevLevelLimit` where ProjectNum=?");
	}

	public static RoleDevLevelLimit? GetConfig(int p0ProjectNum, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RoleDevLevelLimitByProjectNum"}#{p0ProjectNum}");
			if (configBuffer != null)
			{
				return RoleDevLevelLimit.GetRootAsRoleDevLevelLimit(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ProjectNum", (object)p0ProjectNum));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ProjectNum, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RoleDevLevelLimit rootAsRoleDevLevelLimit = RoleDevLevelLimit.GetRootAsRoleDevLevelLimit(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RoleDevLevelLimitByProjectNum"}#{p0ProjectNum}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRoleDevLevelLimit;
	}
}
