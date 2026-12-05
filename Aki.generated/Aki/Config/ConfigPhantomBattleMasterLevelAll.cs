using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhantomBattleMasterLevelAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phantombattle.db";

	private const string FILE = "s.声骸大作战外围.xlsx";

	private const string TABLE = "PhantomBattleMasterLevel";

	private const string COMMAND = "select BinData from `PhantomBattleMasterLevel`";

	private const string KEY_PREFIX = "PhantomBattleMasterLevelAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhantomBattleMasterLevelAll()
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
			("表名", "PhantomBattleMasterLevel"),
			("语句", "select BinData from `PhantomBattleMasterLevel`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phantombattle.db", "select BinData from `PhantomBattleMasterLevel`");
	}

	public static IReadOnlyList<PhantomBattleMasterLevel>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhantomBattleMasterLevel> readOnlyList = (IReadOnlyList<PhantomBattleMasterLevel>)ConfigCommon.GetConfig("PhantomBattleMasterLevelAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhantomBattleMasterLevel> list = new List<PhantomBattleMasterLevel>();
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
			PhantomBattleMasterLevel rootAsPhantomBattleMasterLevel = PhantomBattleMasterLevel.GetRootAsPhantomBattleMasterLevel(new ByteBuffer(array));
			list.Add(rootAsPhantomBattleMasterLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhantomBattleMasterLevelAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
