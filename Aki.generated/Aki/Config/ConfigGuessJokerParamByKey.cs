using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGuessJokerParamByKey : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_guessjokercard.db";

	private const string FILE = "c.猜鬼牌玩法.xlsx";

	private const string TABLE = "GuessJokerParam";

	private const string COMMAND = "select BinData from `GuessJokerParam` where Key=?";

	private const string KEY_PREFIX = "GuessJokerParamByKey";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGuessJokerParamByKey()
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
			("表名", "GuessJokerParam"),
			("语句", "select BinData from `GuessJokerParam` where Key=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_guessjokercard.db", "select BinData from `GuessJokerParam` where Key=?");
	}

	public static GuessJokerParam? GetConfig(string p0Key, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("GuessJokerParamByKey#" + p0Key);
			if (configBuffer != null)
			{
				return GuessJokerParam.GetRootAsGuessJokerParam(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Key", (object)p0Key));
		if (!ConfigCommon.BindString(HandleId, 1, p0Key, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		GuessJokerParam rootAsGuessJokerParam = GuessJokerParam.GetRootAsGuessJokerParam(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("GuessJokerParamByKey#" + p0Key, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGuessJokerParam;
	}
}
