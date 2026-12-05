using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKurotatoWaveAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_kurotato.db";

	private const string FILE = "t.土豆兄弟_关卡.xlsx";

	private const string TABLE = "KurotatoWave";

	private const string COMMAND = "select BinData from `KurotatoWave`";

	private const string KEY_PREFIX = "KurotatoWaveAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKurotatoWaveAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_kurotato.db"),
			("文件", "t.土豆兄弟_关卡.xlsx"),
			("表名", "KurotatoWave"),
			("语句", "select BinData from `KurotatoWave`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_kurotato.db", "select BinData from `KurotatoWave`");
	}

	public static IReadOnlyList<KurotatoWave>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<KurotatoWave> readOnlyList = (IReadOnlyList<KurotatoWave>)ConfigCommon.GetConfig("KurotatoWaveAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<KurotatoWave> list = new List<KurotatoWave>();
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
			KurotatoWave rootAsKurotatoWave = KurotatoWave.GetRootAsKurotatoWave(new ByteBuffer(array));
			list.Add(rootAsKurotatoWave);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("KurotatoWaveAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
