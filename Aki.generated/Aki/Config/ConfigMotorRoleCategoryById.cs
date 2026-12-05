using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorRoleCategoryById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motorcommon.db";

	private const string FILE = "m.摩托车共乘.xlsx";

	private const string TABLE = "MotorRoleCategory";

	private const string COMMAND = "select BinData from `MotorRoleCategory` where Id=?";

	private const string KEY_PREFIX = "MotorRoleCategoryById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorRoleCategoryById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_motorcommon.db"),
			("文件", "m.摩托车共乘.xlsx"),
			("表名", "MotorRoleCategory"),
			("语句", "select BinData from `MotorRoleCategory` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motorcommon.db", "select BinData from `MotorRoleCategory` where Id=?");
	}

	public static MotorRoleCategory? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MotorRoleCategoryById"}#{p0Id}");
			if (configBuffer != null)
			{
				return MotorRoleCategory.GetRootAsMotorRoleCategory(configBuffer);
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
		MotorRoleCategory rootAsMotorRoleCategory = MotorRoleCategory.GetRootAsMotorRoleCategory(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MotorRoleCategoryById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMotorRoleCategory;
	}
}
