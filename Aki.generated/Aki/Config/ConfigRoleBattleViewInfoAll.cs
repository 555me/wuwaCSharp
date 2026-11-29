using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleBattleViewInfoAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_role_battle_view.db";

	private const string FILE = "j.角色战斗界面布局.xlsx";

	private const string TABLE = "RoleBattleViewInfo";

	private const string COMMAND = "select BinData from `RoleBattleViewInfo`";

	private const string KEY_PREFIX = "RoleBattleViewInfoAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleBattleViewInfoAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_role_battle_view.db"),
			("文件", "j.角色战斗界面布局.xlsx"),
			("表名", "RoleBattleViewInfo"),
			("语句", "select BinData from `RoleBattleViewInfo`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_role_battle_view.db", "select BinData from `RoleBattleViewInfo`");
	}

	public static IReadOnlyList<RoleBattleViewInfo>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleBattleViewInfo> readOnlyList = (IReadOnlyList<RoleBattleViewInfo>)ConfigCommon.GetConfig("RoleBattleViewInfoAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleBattleViewInfo> list = new List<RoleBattleViewInfo>();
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
			RoleBattleViewInfo rootAsRoleBattleViewInfo = RoleBattleViewInfo.GetRootAsRoleBattleViewInfo(new ByteBuffer(array));
			list.Add(rootAsRoleBattleViewInfo);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleBattleViewInfoAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
