using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSortRuleByIdAndDataId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_filter_sort.db";

	private const string FILE = "s.筛选排序总表.xlsx";

	private const string TABLE = "SortRule";

	private const string COMMAND = "select BinData from `SortRule` where Id=? AND DataId = ?";

	private const string KEY_PREFIX = "SortRuleByIdAndDataId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSortRuleByIdAndDataId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_filter_sort.db"),
			("文件", "s.筛选排序总表.xlsx"),
			("表名", "SortRule"),
			("语句", "select BinData from `SortRule` where Id=? AND DataId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_filter_sort.db", "select BinData from `SortRule` where Id=? AND DataId = ?");
	}

	public static SortRule? GetConfig(int p0Id, int p1DataId, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"SortRuleByIdAndDataId"}#{p0Id}#{p1DataId}");
			if (configBuffer != null)
			{
				return SortRule.GetRootAsSortRule(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		((List<(string, object)>)(object)LogPair).Add(("DataId", (object)p1DataId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1DataId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		SortRule rootAsSortRule = SortRule.GetRootAsSortRule(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"SortRuleByIdAndDataId"}#{p0Id}#{p1DataId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsSortRule;
	}
}
