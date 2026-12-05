using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRefineRecommendByCost : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_visionrecommend.db";

	private const string FILE = "h.幻象推荐.xlsx";

	private const string TABLE = "RefineRecommend";

	private const string COMMAND = "select BinData from `RefineRecommend` where Cost=?";

	private const string KEY_PREFIX = "RefineRecommendByCost";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRefineRecommendByCost()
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
			("语句", "select BinData from `RefineRecommend` where Cost=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_visionrecommend.db", "select BinData from `RefineRecommend` where Cost=?");
	}

	public static IReadOnlyList<RefineRecommend>? GetConfigList(int p0Cost, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RefineRecommend> readOnlyList = (IReadOnlyList<RefineRecommend>)ConfigCommon.GetConfig($"{"RefineRecommendByCost"}#{p0Cost}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Cost", (object)p0Cost));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Cost, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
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
			ConfigCommon.SaveConfig($"{"RefineRecommendByCost"}#{p0Cost}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
