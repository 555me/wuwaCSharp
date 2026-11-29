using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhantomManagePlanConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phantommanageplan.db";

	private const string FILE = "s.声骸管理方案.xlsx";

	private const string TABLE = "PhantomManagePlanConfig";

	private const string COMMAND = "select BinData from `PhantomManagePlanConfig`";

	private const string KEY_PREFIX = "PhantomManagePlanConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhantomManagePlanConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_phantommanageplan.db"),
			("文件", "s.声骸管理方案.xlsx"),
			("表名", "PhantomManagePlanConfig"),
			("语句", "select BinData from `PhantomManagePlanConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phantommanageplan.db", "select BinData from `PhantomManagePlanConfig`");
	}

	public static IReadOnlyList<PhantomManagePlanConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhantomManagePlanConfig> readOnlyList = (IReadOnlyList<PhantomManagePlanConfig>)ConfigCommon.GetConfig("PhantomManagePlanConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhantomManagePlanConfig> list = new List<PhantomManagePlanConfig>();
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
			PhantomManagePlanConfig rootAsPhantomManagePlanConfig = PhantomManagePlanConfig.GetRootAsPhantomManagePlanConfig(new ByteBuffer(array));
			list.Add(rootAsPhantomManagePlanConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhantomManagePlanConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
