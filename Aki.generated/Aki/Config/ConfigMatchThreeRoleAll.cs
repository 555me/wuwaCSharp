using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMatchThreeRoleAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activitymatchthree.db";

	private const string FILE = "s.三消活动.xlsx";

	private const string TABLE = "MatchThreeRole";

	private const string COMMAND = "select BinData from `MatchThreeRole`";

	private const string KEY_PREFIX = "MatchThreeRoleAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMatchThreeRoleAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_activitymatchthree.db"),
			("文件", "s.三消活动.xlsx"),
			("表名", "MatchThreeRole"),
			("语句", "select BinData from `MatchThreeRole`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activitymatchthree.db", "select BinData from `MatchThreeRole`");
	}

	public static IReadOnlyList<MatchThreeRole>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MatchThreeRole> readOnlyList = (IReadOnlyList<MatchThreeRole>)ConfigCommon.GetConfig("MatchThreeRoleAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MatchThreeRole> list = new List<MatchThreeRole>();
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
			MatchThreeRole rootAsMatchThreeRole = MatchThreeRole.GetRootAsMatchThreeRole(new ByteBuffer(array));
			list.Add(rootAsMatchThreeRole);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MatchThreeRoleAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
