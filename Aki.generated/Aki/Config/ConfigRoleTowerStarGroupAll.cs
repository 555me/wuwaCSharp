using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleTowerStarGroupAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roletower.db";

	private const string FILE = "j.角色爬塔_局内.xlsx";

	private const string TABLE = "RoleTowerStarGroup";

	private const string COMMAND = "select BinData from `RoleTowerStarGroup`";

	private const string KEY_PREFIX = "RoleTowerStarGroupAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleTowerStarGroupAll()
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
			("表名", "RoleTowerStarGroup"),
			("语句", "select BinData from `RoleTowerStarGroup`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roletower.db", "select BinData from `RoleTowerStarGroup`");
	}

	public static IReadOnlyList<RoleTowerStarGroup>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleTowerStarGroup> readOnlyList = (IReadOnlyList<RoleTowerStarGroup>)ConfigCommon.GetConfig("RoleTowerStarGroupAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleTowerStarGroup> list = new List<RoleTowerStarGroup>();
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
			RoleTowerStarGroup rootAsRoleTowerStarGroup = RoleTowerStarGroup.GetRootAsRoleTowerStarGroup(new ByteBuffer(array));
			list.Add(rootAsRoleTowerStarGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleTowerStarGroupAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
