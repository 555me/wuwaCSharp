using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleTowerFloorByFloorGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roletower.db";

	private const string FILE = "j.角色爬塔_关卡.xlsx";

	private const string TABLE = "RoleTowerFloor";

	private const string COMMAND = "select BinData from `RoleTowerFloor` where FloorGroupId=?";

	private const string KEY_PREFIX = "RoleTowerFloorByFloorGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleTowerFloorByFloorGroupId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roletower.db"),
			("文件", "j.角色爬塔_关卡.xlsx"),
			("表名", "RoleTowerFloor"),
			("语句", "select BinData from `RoleTowerFloor` where FloorGroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roletower.db", "select BinData from `RoleTowerFloor` where FloorGroupId=?");
	}

	public static IReadOnlyList<RoleTowerFloor>? GetConfigList(int p0FloorGroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleTowerFloor> readOnlyList = (IReadOnlyList<RoleTowerFloor>)ConfigCommon.GetConfig($"{"RoleTowerFloorByFloorGroupId"}#{p0FloorGroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("FloorGroupId", (object)p0FloorGroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0FloorGroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<RoleTowerFloor> list = new List<RoleTowerFloor>();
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
			RoleTowerFloor rootAsRoleTowerFloor = RoleTowerFloor.GetRootAsRoleTowerFloor(new ByteBuffer(array));
			list.Add(rootAsRoleTowerFloor);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RoleTowerFloorByFloorGroupId"}#{p0FloorGroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
