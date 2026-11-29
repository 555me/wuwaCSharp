using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGuessJokerAiConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_guessjokercard.db";

	private const string FILE = "c.猜鬼牌玩法.xlsx";

	private const string TABLE = "GuessJokerAiConfig";

	private const string COMMAND = "select BinData from `GuessJokerAiConfig`";

	private const string KEY_PREFIX = "GuessJokerAiConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGuessJokerAiConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_guessjokercard.db"),
			("文件", "c.猜鬼牌玩法.xlsx"),
			("表名", "GuessJokerAiConfig"),
			("语句", "select BinData from `GuessJokerAiConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_guessjokercard.db", "select BinData from `GuessJokerAiConfig`");
	}

	public static IReadOnlyList<GuessJokerAiConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GuessJokerAiConfig> readOnlyList = (IReadOnlyList<GuessJokerAiConfig>)ConfigCommon.GetConfig("GuessJokerAiConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<GuessJokerAiConfig> list = new List<GuessJokerAiConfig>();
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
			GuessJokerAiConfig rootAsGuessJokerAiConfig = GuessJokerAiConfig.GetRootAsGuessJokerAiConfig(new ByteBuffer(array));
			list.Add(rootAsGuessJokerAiConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("GuessJokerAiConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
