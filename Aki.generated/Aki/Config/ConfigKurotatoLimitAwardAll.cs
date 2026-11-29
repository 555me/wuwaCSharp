using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKurotatoLimitAwardAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_kurotato.db";

	private const string FILE = "t.土豆兄弟_局外.xlsx";

	private const string TABLE = "KurotatoLimitAward";

	private const string COMMAND = "select BinData from `KurotatoLimitAward`";

	private const string KEY_PREFIX = "KurotatoLimitAwardAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKurotatoLimitAwardAll()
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
			("表名", "KurotatoLimitAward"),
			("语句", "select BinData from `KurotatoLimitAward`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_kurotato.db", "select BinData from `KurotatoLimitAward`");
	}

	public static IReadOnlyList<KurotatoLimitAward>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<KurotatoLimitAward> readOnlyList = (IReadOnlyList<KurotatoLimitAward>)ConfigCommon.GetConfig("KurotatoLimitAwardAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<KurotatoLimitAward> list = new List<KurotatoLimitAward>();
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
			KurotatoLimitAward rootAsKurotatoLimitAward = KurotatoLimitAward.GetRootAsKurotatoLimitAward(new ByteBuffer(array));
			list.Add(rootAsKurotatoLimitAward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("KurotatoLimitAwardAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
