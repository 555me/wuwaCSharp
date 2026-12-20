using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaSyncRateAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mechasync.db";

	private const string FILE = "j.机甲同步活动.xlsx";

	private const string TABLE = "MechaSyncRate";

	private const string COMMAND = "select BinData from `MechaSyncRate`";

	private const string KEY_PREFIX = "MechaSyncRateAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaSyncRateAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mechasync.db"),
			("文件", "j.机甲同步活动.xlsx"),
			("表名", "MechaSyncRate"),
			("语句", "select BinData from `MechaSyncRate`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mechasync.db", "select BinData from `MechaSyncRate`");
	}

	public static IReadOnlyList<MechaSyncRate>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MechaSyncRate> readOnlyList = (IReadOnlyList<MechaSyncRate>)ConfigCommon.GetConfig("MechaSyncRateAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MechaSyncRate> list = new List<MechaSyncRate>();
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
			MechaSyncRate rootAsMechaSyncRate = MechaSyncRate.GetRootAsMechaSyncRate(new ByteBuffer(array));
			list.Add(rootAsMechaSyncRate);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MechaSyncRateAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
