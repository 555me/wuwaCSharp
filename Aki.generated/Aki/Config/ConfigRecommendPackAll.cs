using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRecommendPackAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_download.db";

	private const string FILE = "b.包体管理.xlsx";

	private const string TABLE = "RecommendPack";

	private const string COMMAND = "select BinData from `RecommendPack`";

	private const string KEY_PREFIX = "RecommendPackAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRecommendPackAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_download.db"),
			("文件", "b.包体管理.xlsx"),
			("表名", "RecommendPack"),
			("语句", "select BinData from `RecommendPack`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_download.db", "select BinData from `RecommendPack`");
	}

	public static IReadOnlyList<RecommendPack>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RecommendPack> readOnlyList = (IReadOnlyList<RecommendPack>)ConfigCommon.GetConfig("RecommendPackAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RecommendPack> list = new List<RecommendPack>();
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
			RecommendPack rootAsRecommendPack = RecommendPack.GetRootAsRecommendPack(new ByteBuffer(array));
			list.Add(rootAsRecommendPack);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RecommendPackAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
