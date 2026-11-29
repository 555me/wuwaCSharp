using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCoopRoleLevelAllLevelData : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_cooprolelevel.db";

	private const string FILE = "c.3.2coop活动.xlsx";

	private const string TABLE = "CoopRoleLevel";

	private const string COMMAND = "select BinData from `CoopRoleLevel` where ActivityId=? AND CoopRoleId=?";

	private const string KEY_PREFIX = "CoopRoleLevelAllLevelData";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCoopRoleLevelAllLevelData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_cooprolelevel.db"),
			("文件", "c.3.2coop活动.xlsx"),
			("表名", "CoopRoleLevel"),
			("语句", "select BinData from `CoopRoleLevel` where ActivityId=? AND CoopRoleId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_cooprolelevel.db", "select BinData from `CoopRoleLevel` where ActivityId=? AND CoopRoleId=?");
	}

	public static IReadOnlyList<CoopRoleLevel>? GetConfigList(int p0ActivityId, int p1CoopRoleId, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CoopRoleLevel> readOnlyList = (IReadOnlyList<CoopRoleLevel>)ConfigCommon.GetConfig($"{"CoopRoleLevelAllLevelData"}#{p0ActivityId}#{p1CoopRoleId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		((List<(string, object)>)(object)LogPair).Add(("CoopRoleId", (object)p1CoopRoleId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1CoopRoleId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<CoopRoleLevel> list = new List<CoopRoleLevel>();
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
			CoopRoleLevel rootAsCoopRoleLevel = CoopRoleLevel.GetRootAsCoopRoleLevel(new ByteBuffer(array));
			list.Add(rootAsCoopRoleLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"CoopRoleLevelAllLevelData"}#{p0ActivityId}#{p1CoopRoleId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
