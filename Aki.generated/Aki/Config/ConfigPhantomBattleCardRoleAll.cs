using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhantomBattleCardRoleAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phantombattle.db";

	private const string FILE = "s.声骸大作战外围.xlsx";

	private const string TABLE = "PhantomBattleCardRole";

	private const string COMMAND = "select BinData from `PhantomBattleCardRole`";

	private const string KEY_PREFIX = "PhantomBattleCardRoleAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhantomBattleCardRoleAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_phantombattle.db"),
			("文件", "s.声骸大作战外围.xlsx"),
			("表名", "PhantomBattleCardRole"),
			("语句", "select BinData from `PhantomBattleCardRole`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phantombattle.db", "select BinData from `PhantomBattleCardRole`");
	}

	public static IReadOnlyList<PhantomBattleCardRole>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhantomBattleCardRole> readOnlyList = (IReadOnlyList<PhantomBattleCardRole>)ConfigCommon.GetConfig("PhantomBattleCardRoleAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhantomBattleCardRole> list = new List<PhantomBattleCardRole>();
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
			PhantomBattleCardRole rootAsPhantomBattleCardRole = PhantomBattleCardRole.GetRootAsPhantomBattleCardRole(new ByteBuffer(array));
			list.Add(rootAsPhantomBattleCardRole);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhantomBattleCardRoleAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
