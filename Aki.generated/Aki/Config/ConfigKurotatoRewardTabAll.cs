using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKurotatoRewardTabAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_kurotato.db";

	private const string FILE = "t.土豆兄弟_局外.xlsx";

	private const string TABLE = "KurotatoRewardTab";

	private const string COMMAND = "select BinData from `KurotatoRewardTab`";

	private const string KEY_PREFIX = "KurotatoRewardTabAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKurotatoRewardTabAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_kurotato.db"),
			("文件", "t.土豆兄弟_局外.xlsx"),
			("表名", "KurotatoRewardTab"),
			("语句", "select BinData from `KurotatoRewardTab`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_kurotato.db", "select BinData from `KurotatoRewardTab`");
	}

	public static IReadOnlyList<KurotatoRewardTab>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<KurotatoRewardTab> readOnlyList = (IReadOnlyList<KurotatoRewardTab>)ConfigCommon.GetConfig("KurotatoRewardTabAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<KurotatoRewardTab> list = new List<KurotatoRewardTab>();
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
			KurotatoRewardTab rootAsKurotatoRewardTab = KurotatoRewardTab.GetRootAsKurotatoRewardTab(new ByteBuffer(array));
			list.Add(rootAsKurotatoRewardTab);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("KurotatoRewardTabAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
