using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNewPlayerSupportTaskAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_newplayersupport.db";

	private const string FILE = "x.新玩家助力活动.xlsx";

	private const string TABLE = "NewPlayerSupportTask";

	private const string COMMAND = "select BinData from `NewPlayerSupportTask`";

	private const string KEY_PREFIX = "NewPlayerSupportTaskAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNewPlayerSupportTaskAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_newplayersupport.db"),
			("文件", "x.新玩家助力活动.xlsx"),
			("表名", "NewPlayerSupportTask"),
			("语句", "select BinData from `NewPlayerSupportTask`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_newplayersupport.db", "select BinData from `NewPlayerSupportTask`");
	}

	public static IReadOnlyList<NewPlayerSupportTask>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<NewPlayerSupportTask> readOnlyList = (IReadOnlyList<NewPlayerSupportTask>)ConfigCommon.GetConfig("NewPlayerSupportTaskAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<NewPlayerSupportTask> list = new List<NewPlayerSupportTask>();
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
			NewPlayerSupportTask rootAsNewPlayerSupportTask = NewPlayerSupportTask.GetRootAsNewPlayerSupportTask(new ByteBuffer(array));
			list.Add(rootAsNewPlayerSupportTask);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("NewPlayerSupportTaskAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
