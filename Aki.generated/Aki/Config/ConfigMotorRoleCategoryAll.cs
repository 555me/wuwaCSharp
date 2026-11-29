using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorRoleCategoryAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motorcommon.db";

	private const string FILE = "m.摩托车共乘.xlsx";

	private const string TABLE = "MotorRoleCategory";

	private const string COMMAND = "select BinData from `MotorRoleCategory`";

	private const string KEY_PREFIX = "MotorRoleCategoryAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorRoleCategoryAll()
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
			("语句", "select BinData from `MotorRoleCategory`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motorcommon.db", "select BinData from `MotorRoleCategory`");
	}

	public static IReadOnlyList<MotorRoleCategory>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MotorRoleCategory> readOnlyList = (IReadOnlyList<MotorRoleCategory>)ConfigCommon.GetConfig("MotorRoleCategoryAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MotorRoleCategory> list = new List<MotorRoleCategory>();
		while (ConfigCommon.Step(HandleId, false, (LogList<(string, object)>)(object)LogPair) == 1)
		{
			byte[] array = null;
			bool flag;
			(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
			if (!flag)
			{
				ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
				return null;
			}
			MotorRoleCategory rootAsMotorRoleCategory = MotorRoleCategory.GetRootAsMotorRoleCategory(new ByteBuffer(array));
			list.Add(rootAsMotorRoleCategory);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MotorRoleCategoryAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
