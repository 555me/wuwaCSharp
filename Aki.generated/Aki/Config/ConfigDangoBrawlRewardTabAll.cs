using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDangoBrawlRewardTabAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dangobrawl.db";

	private const string FILE = "t.团子乱斗外围.xlsx";

	private const string TABLE = "DangoBrawlRewardTab";

	private const string COMMAND = "select BinData from `DangoBrawlRewardTab`";

	private const string KEY_PREFIX = "DangoBrawlRewardTabAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDangoBrawlRewardTabAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dangobrawl.db"),
			("文件", "t.团子乱斗外围.xlsx"),
			("表名", "DangoBrawlRewardTab"),
			("语句", "select BinData from `DangoBrawlRewardTab`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dangobrawl.db", "select BinData from `DangoBrawlRewardTab`");
	}

	public static IReadOnlyList<DangoBrawlRewardTab>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DangoBrawlRewardTab> readOnlyList = (IReadOnlyList<DangoBrawlRewardTab>)ConfigCommon.GetConfig("DangoBrawlRewardTabAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DangoBrawlRewardTab> list = new List<DangoBrawlRewardTab>();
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
			DangoBrawlRewardTab rootAsDangoBrawlRewardTab = DangoBrawlRewardTab.GetRootAsDangoBrawlRewardTab(new ByteBuffer(array));
			list.Add(rootAsDangoBrawlRewardTab);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DangoBrawlRewardTabAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
