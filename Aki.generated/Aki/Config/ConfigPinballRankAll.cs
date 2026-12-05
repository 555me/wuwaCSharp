using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPinballRankAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_pinballbattle.db";

	private const string FILE = "x.星弹奇游_活动.xlsx";

	private const string TABLE = "PinballRank";

	private const string COMMAND = "select BinData from `PinballRank`";

	private const string KEY_PREFIX = "PinballRankAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPinballRankAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_pinballbattle.db"),
			("文件", "x.星弹奇游_活动.xlsx"),
			("表名", "PinballRank"),
			("语句", "select BinData from `PinballRank`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_pinballbattle.db", "select BinData from `PinballRank`");
	}

	public static IReadOnlyList<PinballRank>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PinballRank> readOnlyList = (IReadOnlyList<PinballRank>)ConfigCommon.GetConfig("PinballRankAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PinballRank> list = new List<PinballRank>();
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
			PinballRank rootAsPinballRank = PinballRank.GetRootAsPinballRank(new ByteBuffer(array));
			list.Add(rootAsPinballRank);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PinballRankAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
