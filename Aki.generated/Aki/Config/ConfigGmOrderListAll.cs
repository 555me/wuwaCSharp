using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGmOrderListAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_gm.db";

	private const string FILE = "g.GM.xlsx";

	private const string TABLE = "GmOrderList";

	private const string COMMAND = "select BinData from `GmOrderList`";

	private const string KEY_PREFIX = "GmOrderListAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGmOrderListAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_gm.db"),
			("文件", "g.GM.xlsx"),
			("表名", "GmOrderList"),
			("语句", "select BinData from `GmOrderList`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_gm.db", "select BinData from `GmOrderList`");
	}

	public static IReadOnlyList<GmOrderList>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GmOrderList> readOnlyList = (IReadOnlyList<GmOrderList>)ConfigCommon.GetConfig("GmOrderListAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<GmOrderList> list = new List<GmOrderList>();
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
			GmOrderList rootAsGmOrderList = GmOrderList.GetRootAsGmOrderList(new ByteBuffer(array));
			list.Add(rootAsGmOrderList);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("GmOrderListAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
