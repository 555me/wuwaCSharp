using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNpcGroupPerformConfigByRoleIdAndNpcPerformMark : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_npcgroupperformconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/n.NPC组合表演配置/*.csv*";

	private const string TABLE = "NpcGroupPerformConfig";

	private const string COMMAND = "select BinData from `NpcGroupPerformConfig` where PerformMark=? And RoleId=? And NpcType=?";

	private const string KEY_PREFIX = "NpcGroupPerformConfigByRoleIdAndNpcPerformMark";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNpcGroupPerformConfigByRoleIdAndNpcPerformMark()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_npcgroupperformconfig.db"),
			("文件", "k.可视化编辑/c.Csv/n.NPC组合表演配置/*.csv*"),
			("表名", "NpcGroupPerformConfig"),
			("语句", "select BinData from `NpcGroupPerformConfig` where PerformMark=? And RoleId=? And NpcType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_npcgroupperformconfig.db", "select BinData from `NpcGroupPerformConfig` where PerformMark=? And RoleId=? And NpcType=?");
	}

	public static IReadOnlyList<NpcGroupPerformConfig>? GetConfigList(string p0PerformMark, int p1RoleId, string p2NpcType, bool useCache = true)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<NpcGroupPerformConfig> readOnlyList = (IReadOnlyList<NpcGroupPerformConfig>)ConfigCommon.GetConfig($"{"NpcGroupPerformConfigByRoleIdAndNpcPerformMark"}#{p0PerformMark}#{p1RoleId}#{p2NpcType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PerformMark", (object)p0PerformMark));
		((List<(string, object)>)(object)LogPair).Add(("RoleId", (object)p1RoleId));
		((List<(string, object)>)(object)LogPair).Add(("NpcType", (object)p2NpcType));
		if (!ConfigCommon.BindString(HandleId, 1, p0PerformMark, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1RoleId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindString(HandleId, 3, p2NpcType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<NpcGroupPerformConfig> list = new List<NpcGroupPerformConfig>();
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
			NpcGroupPerformConfig rootAsNpcGroupPerformConfig = NpcGroupPerformConfig.GetRootAsNpcGroupPerformConfig(new ByteBuffer(array));
			list.Add(rootAsNpcGroupPerformConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"NpcGroupPerformConfigByRoleIdAndNpcPerformMark"}#{p0PerformMark}#{p1RoleId}#{p2NpcType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
