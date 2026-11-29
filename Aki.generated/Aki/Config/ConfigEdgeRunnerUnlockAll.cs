using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEdgeRunnerUnlockAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_edgerunner.db";

	private const string FILE = "b.边缘行者联动.xlsx";

	private const string TABLE = "EdgeRunnerUnlock";

	private const string COMMAND = "select BinData from `EdgeRunnerUnlock`";

	private const string KEY_PREFIX = "EdgeRunnerUnlockAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEdgeRunnerUnlockAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_edgerunner.db"),
			("文件", "b.边缘行者联动.xlsx"),
			("表名", "EdgeRunnerUnlock"),
			("语句", "select BinData from `EdgeRunnerUnlock`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_edgerunner.db", "select BinData from `EdgeRunnerUnlock`");
	}

	public static IReadOnlyList<EdgeRunnerUnlock>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EdgeRunnerUnlock> readOnlyList = (IReadOnlyList<EdgeRunnerUnlock>)ConfigCommon.GetConfig("EdgeRunnerUnlockAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<EdgeRunnerUnlock> list = new List<EdgeRunnerUnlock>();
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
			EdgeRunnerUnlock rootAsEdgeRunnerUnlock = EdgeRunnerUnlock.GetRootAsEdgeRunnerUnlock(new ByteBuffer(array));
			list.Add(rootAsEdgeRunnerUnlock);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("EdgeRunnerUnlockAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
