using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGuessJokerAIPlotConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_guessjokercard.db";

	private const string FILE = "c.猜鬼牌玩法.xlsx";

	private const string TABLE = "GuessJokerAIPlotConfig";

	private const string COMMAND = "select BinData from `GuessJokerAIPlotConfig`";

	private const string KEY_PREFIX = "GuessJokerAIPlotConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGuessJokerAIPlotConfigAll()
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
			("表名", "GuessJokerAIPlotConfig"),
			("语句", "select BinData from `GuessJokerAIPlotConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_guessjokercard.db", "select BinData from `GuessJokerAIPlotConfig`");
	}

	public static IReadOnlyList<GuessJokerAIPlotConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GuessJokerAIPlotConfig> readOnlyList = (IReadOnlyList<GuessJokerAIPlotConfig>)ConfigCommon.GetConfig("GuessJokerAIPlotConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<GuessJokerAIPlotConfig> list = new List<GuessJokerAIPlotConfig>();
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
			GuessJokerAIPlotConfig rootAsGuessJokerAIPlotConfig = GuessJokerAIPlotConfig.GetRootAsGuessJokerAIPlotConfig(new ByteBuffer(array));
			list.Add(rootAsGuessJokerAIPlotConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("GuessJokerAIPlotConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
