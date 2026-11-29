using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWuWuLogisticsDescByGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_wuwutask.db";

	private const string FILE = "w.呜呜签到.xlsx";

	private const string TABLE = "WuWuLogisticsDesc";

	private const string COMMAND = "select BinData from `WuWuLogisticsDesc` where GroupId=?";

	private const string KEY_PREFIX = "WuWuLogisticsDescByGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWuWuLogisticsDescByGroupId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_wuwutask.db"),
			("文件", "w.呜呜签到.xlsx"),
			("表名", "WuWuLogisticsDesc"),
			("语句", "select BinData from `WuWuLogisticsDesc` where GroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_wuwutask.db", "select BinData from `WuWuLogisticsDesc` where GroupId=?");
	}

	public static IReadOnlyList<WuWuLogisticsDesc>? GetConfigList(int p0GroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<WuWuLogisticsDesc> readOnlyList = (IReadOnlyList<WuWuLogisticsDesc>)ConfigCommon.GetConfig($"{"WuWuLogisticsDescByGroupId"}#{p0GroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GroupId", (object)p0GroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<WuWuLogisticsDesc> list = new List<WuWuLogisticsDesc>();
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
			WuWuLogisticsDesc rootAsWuWuLogisticsDesc = WuWuLogisticsDesc.GetRootAsWuWuLogisticsDesc(new ByteBuffer(array));
			list.Add(rootAsWuWuLogisticsDesc);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"WuWuLogisticsDescByGroupId"}#{p0GroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
