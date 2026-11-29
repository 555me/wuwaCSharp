using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhantomManagePlanV2ByFetterId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phantommanageplan.db";

	private const string FILE = "s.声骸管理方案.xlsx";

	private const string TABLE = "PhantomManagePlanV2";

	private const string COMMAND = "select BinData from `PhantomManagePlanV2` where FetterId=?";

	private const string KEY_PREFIX = "PhantomManagePlanV2ByFetterId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhantomManagePlanV2ByFetterId()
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
			("表名", "PhantomManagePlanV2"),
			("语句", "select BinData from `PhantomManagePlanV2` where FetterId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phantommanageplan.db", "select BinData from `PhantomManagePlanV2` where FetterId=?");
	}

	public static IReadOnlyList<PhantomManagePlanV2>? GetConfigList(int p0FetterId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhantomManagePlanV2> readOnlyList = (IReadOnlyList<PhantomManagePlanV2>)ConfigCommon.GetConfig($"{"PhantomManagePlanV2ByFetterId"}#{p0FetterId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("FetterId", (object)p0FetterId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0FetterId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<PhantomManagePlanV2> list = new List<PhantomManagePlanV2>();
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
			PhantomManagePlanV2 rootAsPhantomManagePlanV = PhantomManagePlanV2.GetRootAsPhantomManagePlanV2(new ByteBuffer(array));
			list.Add(rootAsPhantomManagePlanV);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"PhantomManagePlanV2ByFetterId"}#{p0FetterId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
