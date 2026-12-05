using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRogueResGridExploreByInstId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_permanentrogue.db";

	private const string FILE = "c.常驻肉鸽.xlsx";

	private const string TABLE = "RogueResGridExplore";

	private const string COMMAND = "select BinData from `RogueResGridExplore` where InstId=?";

	private const string KEY_PREFIX = "RogueResGridExploreByInstId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRogueResGridExploreByInstId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_permanentrogue.db"),
			("文件", "c.常驻肉鸽.xlsx"),
			("表名", "RogueResGridExplore"),
			("语句", "select BinData from `RogueResGridExplore` where InstId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_permanentrogue.db", "select BinData from `RogueResGridExplore` where InstId=?");
	}

	public static RogueResGridExplore? GetConfig(int p0InstId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RogueResGridExploreByInstId"}#{p0InstId}");
			if (configBuffer != null)
			{
				return RogueResGridExplore.GetRootAsRogueResGridExplore(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("InstId", (object)p0InstId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0InstId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RogueResGridExplore rootAsRogueResGridExplore = RogueResGridExplore.GetRootAsRogueResGridExplore(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RogueResGridExploreByInstId"}#{p0InstId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRogueResGridExplore;
	}
}
