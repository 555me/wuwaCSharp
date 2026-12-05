using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEnrichmentAreaConfigByEnrichmentId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_enrichment.db";

	private const string FILE = "UniverseEditor/Enrichment/富集区_Json_EnrichmentArea.csv";

	private const string TABLE = "EnrichmentAreaConfig";

	private const string COMMAND = "select BinData from `EnrichmentAreaConfig` where EnrichmentId=?";

	private const string KEY_PREFIX = "EnrichmentAreaConfigByEnrichmentId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEnrichmentAreaConfigByEnrichmentId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_enrichment.db"),
			("文件", "UniverseEditor/Enrichment/富集区_Json_EnrichmentArea.csv"),
			("表名", "EnrichmentAreaConfig"),
			("语句", "select BinData from `EnrichmentAreaConfig` where EnrichmentId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_enrichment.db", "select BinData from `EnrichmentAreaConfig` where EnrichmentId=?");
	}

	public static IReadOnlyList<EnrichmentAreaConfig>? GetConfigList(int p0EnrichmentId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EnrichmentAreaConfig> readOnlyList = (IReadOnlyList<EnrichmentAreaConfig>)ConfigCommon.GetConfig($"{"EnrichmentAreaConfigByEnrichmentId"}#{p0EnrichmentId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("EnrichmentId", (object)p0EnrichmentId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0EnrichmentId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<EnrichmentAreaConfig> list = new List<EnrichmentAreaConfig>();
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
			EnrichmentAreaConfig rootAsEnrichmentAreaConfig = EnrichmentAreaConfig.GetRootAsEnrichmentAreaConfig(new ByteBuffer(array));
			list.Add(rootAsEnrichmentAreaConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"EnrichmentAreaConfigByEnrichmentId"}#{p0EnrichmentId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
