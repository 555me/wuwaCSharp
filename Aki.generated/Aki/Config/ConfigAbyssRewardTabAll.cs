using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAbyssRewardTabAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dangoabysssuit.db";

	private const string FILE = "s.深渊爬塔.xlsx";

	private const string TABLE = "AbyssRewardTab";

	private const string COMMAND = "select BinData from `AbyssRewardTab`";

	private const string KEY_PREFIX = "AbyssRewardTabAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAbyssRewardTabAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dangoabysssuit.db"),
			("文件", "s.深渊爬塔.xlsx"),
			("表名", "AbyssRewardTab"),
			("语句", "select BinData from `AbyssRewardTab`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dangoabysssuit.db", "select BinData from `AbyssRewardTab`");
	}

	public static IReadOnlyList<AbyssRewardTab>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AbyssRewardTab> readOnlyList = (IReadOnlyList<AbyssRewardTab>)ConfigCommon.GetConfig("AbyssRewardTabAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AbyssRewardTab> list = new List<AbyssRewardTab>();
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
			AbyssRewardTab rootAsAbyssRewardTab = AbyssRewardTab.GetRootAsAbyssRewardTab(new ByteBuffer(array));
			list.Add(rootAsAbyssRewardTab);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AbyssRewardTabAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
