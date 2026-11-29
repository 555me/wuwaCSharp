using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEdgeRunnerTrialByCyberPunkActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_edgerunner.db";

	private const string FILE = "b.边缘行者联动.xlsx";

	private const string TABLE = "EdgeRunnerTrial";

	private const string COMMAND = "select BinData from `EdgeRunnerTrial` where CyberPunkActivityId=?";

	private const string KEY_PREFIX = "EdgeRunnerTrialByCyberPunkActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEdgeRunnerTrialByCyberPunkActivityId()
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
			("表名", "EdgeRunnerTrial"),
			("语句", "select BinData from `EdgeRunnerTrial` where CyberPunkActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_edgerunner.db", "select BinData from `EdgeRunnerTrial` where CyberPunkActivityId=?");
	}

	public static IReadOnlyList<EdgeRunnerTrial>? GetConfigList(int p0CyberPunkActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EdgeRunnerTrial> readOnlyList = (IReadOnlyList<EdgeRunnerTrial>)ConfigCommon.GetConfig($"{"EdgeRunnerTrialByCyberPunkActivityId"}#{p0CyberPunkActivityId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CyberPunkActivityId", (object)p0CyberPunkActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0CyberPunkActivityId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<EdgeRunnerTrial> list = new List<EdgeRunnerTrial>();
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
			EdgeRunnerTrial rootAsEdgeRunnerTrial = EdgeRunnerTrial.GetRootAsEdgeRunnerTrial(new ByteBuffer(array));
			list.Add(rootAsEdgeRunnerTrial);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"EdgeRunnerTrialByCyberPunkActivityId"}#{p0CyberPunkActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
