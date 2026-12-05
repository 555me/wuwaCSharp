using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNewPlayerSupportActivityV2All : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_newplayersupportactivityv2.db";

	private const string FILE = "x.新玩家助力活动V2.xlsx";

	private const string TABLE = "NewPlayerSupportActivityV2";

	private const string COMMAND = "select BinData from `NewPlayerSupportActivityV2`";

	private const string KEY_PREFIX = "NewPlayerSupportActivityV2All";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNewPlayerSupportActivityV2All()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_newplayersupportactivityv2.db"),
			("文件", "x.新玩家助力活动V2.xlsx"),
			("表名", "NewPlayerSupportActivityV2"),
			("语句", "select BinData from `NewPlayerSupportActivityV2`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_newplayersupportactivityv2.db", "select BinData from `NewPlayerSupportActivityV2`");
	}

	public static IReadOnlyList<NewPlayerSupportActivityV2>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<NewPlayerSupportActivityV2> readOnlyList = (IReadOnlyList<NewPlayerSupportActivityV2>)ConfigCommon.GetConfig("NewPlayerSupportActivityV2All");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<NewPlayerSupportActivityV2> list = new List<NewPlayerSupportActivityV2>();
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
			NewPlayerSupportActivityV2 rootAsNewPlayerSupportActivityV = NewPlayerSupportActivityV2.GetRootAsNewPlayerSupportActivityV2(new ByteBuffer(array));
			list.Add(rootAsNewPlayerSupportActivityV);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("NewPlayerSupportActivityV2All", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
