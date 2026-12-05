using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRogueWeeklyBuffPoolByRelatedArtifactId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_weeklyrogue.db";

	private const string FILE = "r.肉鸽周常.xlsx";

	private const string TABLE = "RogueWeeklyBuffPool";

	private const string COMMAND = "select BinData from `RogueWeeklyBuffPool` where RelatedArtifactId=?";

	private const string KEY_PREFIX = "RogueWeeklyBuffPoolByRelatedArtifactId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRogueWeeklyBuffPoolByRelatedArtifactId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_weeklyrogue.db"),
			("文件", "r.肉鸽周常.xlsx"),
			("表名", "RogueWeeklyBuffPool"),
			("语句", "select BinData from `RogueWeeklyBuffPool` where RelatedArtifactId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_weeklyrogue.db", "select BinData from `RogueWeeklyBuffPool` where RelatedArtifactId=?");
	}

	public static IReadOnlyList<RogueWeeklyBuffPool>? GetConfigList(int p0RelatedArtifactId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RogueWeeklyBuffPool> readOnlyList = (IReadOnlyList<RogueWeeklyBuffPool>)ConfigCommon.GetConfig($"{"RogueWeeklyBuffPoolByRelatedArtifactId"}#{p0RelatedArtifactId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RelatedArtifactId", (object)p0RelatedArtifactId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RelatedArtifactId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<RogueWeeklyBuffPool> list = new List<RogueWeeklyBuffPool>();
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
			RogueWeeklyBuffPool rootAsRogueWeeklyBuffPool = RogueWeeklyBuffPool.GetRootAsRogueWeeklyBuffPool(new ByteBuffer(array));
			list.Add(rootAsRogueWeeklyBuffPool);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RogueWeeklyBuffPoolByRelatedArtifactId"}#{p0RelatedArtifactId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
