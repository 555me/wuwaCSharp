using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRogueTokenBySeasonId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_rogue.db";

	private const string FILE = "r.肉鸽.xlsx";

	private const string TABLE = "RogueToken";

	private const string COMMAND = "select BinData from `RogueToken` where SeasonId=?";

	private const string KEY_PREFIX = "RogueTokenBySeasonId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRogueTokenBySeasonId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_rogue.db"),
			("文件", "r.肉鸽.xlsx"),
			("表名", "RogueToken"),
			("语句", "select BinData from `RogueToken` where SeasonId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_rogue.db", "select BinData from `RogueToken` where SeasonId=?");
	}

	public static IReadOnlyList<RogueToken>? GetConfigList(int p0SeasonId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RogueToken> readOnlyList = (IReadOnlyList<RogueToken>)ConfigCommon.GetConfig($"{"RogueTokenBySeasonId"}#{p0SeasonId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SeasonId", (object)p0SeasonId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SeasonId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<RogueToken> list = new List<RogueToken>();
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
			RogueToken rootAsRogueToken = RogueToken.GetRootAsRogueToken(new ByteBuffer(array));
			list.Add(rootAsRogueToken);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"RogueTokenBySeasonId"}#{p0SeasonId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
