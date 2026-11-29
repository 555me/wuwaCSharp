using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleTowerTokenZoneAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roletower.db";

	private const string FILE = "j.角色爬塔_信物.xlsx";

	private const string TABLE = "RoleTowerTokenZone";

	private const string COMMAND = "select BinData from `RoleTowerTokenZone`";

	private const string KEY_PREFIX = "RoleTowerTokenZoneAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleTowerTokenZoneAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roletower.db"),
			("文件", "j.角色爬塔_信物.xlsx"),
			("表名", "RoleTowerTokenZone"),
			("语句", "select BinData from `RoleTowerTokenZone`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roletower.db", "select BinData from `RoleTowerTokenZone`");
	}

	public static IReadOnlyList<RoleTowerTokenZone>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleTowerTokenZone> readOnlyList = (IReadOnlyList<RoleTowerTokenZone>)ConfigCommon.GetConfig("RoleTowerTokenZoneAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleTowerTokenZone> list = new List<RoleTowerTokenZone>();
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
			RoleTowerTokenZone rootAsRoleTowerTokenZone = RoleTowerTokenZone.GetRootAsRoleTowerTokenZone(new ByteBuffer(array));
			list.Add(rootAsRoleTowerTokenZone);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleTowerTokenZoneAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
