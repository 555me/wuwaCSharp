using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFlagChallengeLevelDiffShowAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_flagchallenge.db";

	private const string FILE = "c.插旗活动局内.xlsx";

	private const string TABLE = "FlagChallengeLevelDiffShow";

	private const string COMMAND = "select BinData from `FlagChallengeLevelDiffShow`";

	private const string KEY_PREFIX = "FlagChallengeLevelDiffShowAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFlagChallengeLevelDiffShowAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_flagchallenge.db"),
			("文件", "c.插旗活动局内.xlsx"),
			("表名", "FlagChallengeLevelDiffShow"),
			("语句", "select BinData from `FlagChallengeLevelDiffShow`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_flagchallenge.db", "select BinData from `FlagChallengeLevelDiffShow`");
	}

	public static IReadOnlyList<FlagChallengeLevelDiffShow>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FlagChallengeLevelDiffShow> readOnlyList = (IReadOnlyList<FlagChallengeLevelDiffShow>)ConfigCommon.GetConfig("FlagChallengeLevelDiffShowAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FlagChallengeLevelDiffShow> list = new List<FlagChallengeLevelDiffShow>();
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
			FlagChallengeLevelDiffShow rootAsFlagChallengeLevelDiffShow = FlagChallengeLevelDiffShow.GetRootAsFlagChallengeLevelDiffShow(new ByteBuffer(array));
			list.Add(rootAsFlagChallengeLevelDiffShow);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FlagChallengeLevelDiffShowAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
