using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRefineRecommendAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_visionrecommend.db";

	private const string FILE = "h.幻象推荐.xlsx";

	private const string TABLE = "RefineRecommend";

	private const string COMMAND = "select BinData from `RefineRecommend`";

	private const string KEY_PREFIX = "RefineRecommendAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRefineRecommendAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_visionrecommend.db"),
			("文件", "h.幻象推荐.xlsx"),
			("表名", "RefineRecommend"),
			("语句", "select BinData from `RefineRecommend`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_visionrecommend.db", "select BinData from `RefineRecommend`");
	}

	public static IReadOnlyList<RefineRecommend>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RefineRecommend> readOnlyList = (IReadOnlyList<RefineRecommend>)ConfigCommon.GetConfig("RefineRecommendAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RefineRecommend> list = new List<RefineRecommend>();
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
			RefineRecommend rootAsRefineRecommend = RefineRecommend.GetRootAsRefineRecommend(new ByteBuffer(array));
			list.Add(rootAsRefineRecommend);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RefineRecommendAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
