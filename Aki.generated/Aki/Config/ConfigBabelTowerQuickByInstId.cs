using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBabelTowerQuickByInstId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_babeltower.db";

	private const string FILE = "b.巴别塔活动.xlsx";

	private const string TABLE = "BabelTowerQuick";

	private const string COMMAND = "select BinData from `BabelTowerQuick` where InstId=?";

	private const string KEY_PREFIX = "BabelTowerQuickByInstId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBabelTowerQuickByInstId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_babeltower.db"),
			("文件", "b.巴别塔活动.xlsx"),
			("表名", "BabelTowerQuick"),
			("语句", "select BinData from `BabelTowerQuick` where InstId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_babeltower.db", "select BinData from `BabelTowerQuick` where InstId=?");
	}

	public static IReadOnlyList<BabelTowerQuick>? GetConfigList(int p0InstId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BabelTowerQuick> readOnlyList = (IReadOnlyList<BabelTowerQuick>)ConfigCommon.GetConfig($"{"BabelTowerQuickByInstId"}#{p0InstId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("InstId", (object)p0InstId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0InstId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<BabelTowerQuick> list = new List<BabelTowerQuick>();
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
			BabelTowerQuick rootAsBabelTowerQuick = BabelTowerQuick.GetRootAsBabelTowerQuick(new ByteBuffer(array));
			list.Add(rootAsBabelTowerQuick);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"BabelTowerQuickByInstId"}#{p0InstId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
