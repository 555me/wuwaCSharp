using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleDevCultivateProjectAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roledev.db";

	private const string FILE = "g.共鸣者培养计划.xlsx";

	private const string TABLE = "RoleDevCultivateProject";

	private const string COMMAND = "select BinData from `RoleDevCultivateProject`";

	private const string KEY_PREFIX = "RoleDevCultivateProjectAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleDevCultivateProjectAll()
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
			("表名", "RoleDevCultivateProject"),
			("语句", "select BinData from `RoleDevCultivateProject`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roledev.db", "select BinData from `RoleDevCultivateProject`");
	}

	public static IReadOnlyList<RoleDevCultivateProject>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleDevCultivateProject> readOnlyList = (IReadOnlyList<RoleDevCultivateProject>)ConfigCommon.GetConfig("RoleDevCultivateProjectAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleDevCultivateProject> list = new List<RoleDevCultivateProject>();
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
			RoleDevCultivateProject rootAsRoleDevCultivateProject = RoleDevCultivateProject.GetRootAsRoleDevCultivateProject(new ByteBuffer(array));
			list.Add(rootAsRoleDevCultivateProject);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleDevCultivateProjectAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
