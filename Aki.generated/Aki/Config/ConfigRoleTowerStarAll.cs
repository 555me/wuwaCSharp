using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleTowerStarAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roletower.db";

	private const string FILE = "j.角色爬塔_局内.xlsx";

	private const string TABLE = "RoleTowerStar";

	private const string COMMAND = "select BinData from `RoleTowerStar`";

	private const string KEY_PREFIX = "RoleTowerStarAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleTowerStarAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roletower.db"),
			("文件", "j.角色爬塔_局内.xlsx"),
			("表名", "RoleTowerStar"),
			("语句", "select BinData from `RoleTowerStar`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roletower.db", "select BinData from `RoleTowerStar`");
	}

	public static IReadOnlyList<RoleTowerStar>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleTowerStar> readOnlyList = (IReadOnlyList<RoleTowerStar>)ConfigCommon.GetConfig("RoleTowerStarAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleTowerStar> list = new List<RoleTowerStar>();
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
			RoleTowerStar rootAsRoleTowerStar = RoleTowerStar.GetRootAsRoleTowerStar(new ByteBuffer(array));
			list.Add(rootAsRoleTowerStar);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleTowerStarAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
