using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleTowerWaveAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roletower.db";

	private const string FILE = "j.角色爬塔_关卡.xlsx";

	private const string TABLE = "RoleTowerWave";

	private const string COMMAND = "select BinData from `RoleTowerWave`";

	private const string KEY_PREFIX = "RoleTowerWaveAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleTowerWaveAll()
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
			("表名", "RoleTowerWave"),
			("语句", "select BinData from `RoleTowerWave`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roletower.db", "select BinData from `RoleTowerWave`");
	}

	public static IReadOnlyList<RoleTowerWave>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleTowerWave> readOnlyList = (IReadOnlyList<RoleTowerWave>)ConfigCommon.GetConfig("RoleTowerWaveAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleTowerWave> list = new List<RoleTowerWave>();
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
			RoleTowerWave rootAsRoleTowerWave = RoleTowerWave.GetRootAsRoleTowerWave(new ByteBuffer(array));
			list.Add(rootAsRoleTowerWave);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleTowerWaveAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
