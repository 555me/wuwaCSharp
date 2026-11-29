using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSettleFlagAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_teamparkour.db";

	private const string FILE = "l.联机跑酷活动.xlsx";

	private const string TABLE = "SettleFlag";

	private const string COMMAND = "select BinData from `SettleFlag`";

	private const string KEY_PREFIX = "SettleFlagAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSettleFlagAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_teamparkour.db"),
			("文件", "l.联机跑酷活动.xlsx"),
			("表名", "SettleFlag"),
			("语句", "select BinData from `SettleFlag`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_teamparkour.db", "select BinData from `SettleFlag`");
	}

	public static IReadOnlyList<SettleFlag>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SettleFlag> readOnlyList = (IReadOnlyList<SettleFlag>)ConfigCommon.GetConfig("SettleFlagAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SettleFlag> list = new List<SettleFlag>();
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
			SettleFlag rootAsSettleFlag = SettleFlag.GetRootAsSettleFlag(new ByteBuffer(array));
			list.Add(rootAsSettleFlag);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SettleFlagAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
