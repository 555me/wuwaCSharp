using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleBeHitMapAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_rolebehitmap.db";

	private const string FILE = "j.角色受击状态机.xlsx";

	private const string TABLE = "RoleBeHitMap";

	private const string COMMAND = "select BinData from `RoleBeHitMap`";

	private const string KEY_PREFIX = "RoleBeHitMapAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleBeHitMapAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_rolebehitmap.db"),
			("文件", "j.角色受击状态机.xlsx"),
			("表名", "RoleBeHitMap"),
			("语句", "select BinData from `RoleBeHitMap`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_rolebehitmap.db", "select BinData from `RoleBeHitMap`");
	}

	public static IReadOnlyList<RoleBeHitMap>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleBeHitMap> readOnlyList = (IReadOnlyList<RoleBeHitMap>)ConfigCommon.GetConfig("RoleBeHitMapAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleBeHitMap> list = new List<RoleBeHitMap>();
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
			RoleBeHitMap rootAsRoleBeHitMap = RoleBeHitMap.GetRootAsRoleBeHitMap(new ByteBuffer(array));
			list.Add(rootAsRoleBeHitMap);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleBeHitMapAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
