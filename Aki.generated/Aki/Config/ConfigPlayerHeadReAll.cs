using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPlayerHeadReAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_playerhead.db";

	private const string FILE = "w.玩家头像.xlsx";

	private const string TABLE = "PlayerHeadRe";

	private const string COMMAND = "select BinData from `PlayerHeadRe`";

	private const string KEY_PREFIX = "PlayerHeadReAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPlayerHeadReAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_playerhead.db"),
			("文件", "w.玩家头像.xlsx"),
			("表名", "PlayerHeadRe"),
			("语句", "select BinData from `PlayerHeadRe`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_playerhead.db", "select BinData from `PlayerHeadRe`");
	}

	public static IReadOnlyList<PlayerHeadRe>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PlayerHeadRe> readOnlyList = (IReadOnlyList<PlayerHeadRe>)ConfigCommon.GetConfig("PlayerHeadReAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PlayerHeadRe> list = new List<PlayerHeadRe>();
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
			PlayerHeadRe rootAsPlayerHeadRe = PlayerHeadRe.GetRootAsPlayerHeadRe(new ByteBuffer(array));
			list.Add(rootAsPlayerHeadRe);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PlayerHeadReAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
