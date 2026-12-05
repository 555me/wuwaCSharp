using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleTowerEchoLevelAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roletower.db";

	private const string FILE = "j.角色爬塔_局内.xlsx";

	private const string TABLE = "RoleTowerEchoLevel";

	private const string COMMAND = "select BinData from `RoleTowerEchoLevel`";

	private const string KEY_PREFIX = "RoleTowerEchoLevelAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleTowerEchoLevelAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roletower.db"),
			("文件", "j.角色爬塔_局内.xlsx"),
			("表名", "RoleTowerEchoLevel"),
			("语句", "select BinData from `RoleTowerEchoLevel`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roletower.db", "select BinData from `RoleTowerEchoLevel`");
	}

	public static IReadOnlyList<RoleTowerEchoLevel>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleTowerEchoLevel> readOnlyList = (IReadOnlyList<RoleTowerEchoLevel>)ConfigCommon.GetConfig("RoleTowerEchoLevelAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleTowerEchoLevel> list = new List<RoleTowerEchoLevel>();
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
			RoleTowerEchoLevel rootAsRoleTowerEchoLevel = RoleTowerEchoLevel.GetRootAsRoleTowerEchoLevel(new ByteBuffer(array));
			list.Add(rootAsRoleTowerEchoLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleTowerEchoLevelAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
