using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleInfluenceAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roleinfluence.db";

	private const string FILE = "j.角色势力.xlsx";

	private const string TABLE = "RoleInfluence";

	private const string COMMAND = "select BinData from `RoleInfluence`";

	private const string KEY_PREFIX = "RoleInfluenceAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleInfluenceAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roleinfluence.db"),
			("文件", "j.角色势力.xlsx"),
			("表名", "RoleInfluence"),
			("语句", "select BinData from `RoleInfluence`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roleinfluence.db", "select BinData from `RoleInfluence`");
	}

	public static IReadOnlyList<RoleInfluence>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleInfluence> readOnlyList = (IReadOnlyList<RoleInfluence>)ConfigCommon.GetConfig("RoleInfluenceAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleInfluence> list = new List<RoleInfluence>();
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
			RoleInfluence rootAsRoleInfluence = RoleInfluence.GetRootAsRoleInfluence(new ByteBuffer(array));
			list.Add(rootAsRoleInfluence);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleInfluenceAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
