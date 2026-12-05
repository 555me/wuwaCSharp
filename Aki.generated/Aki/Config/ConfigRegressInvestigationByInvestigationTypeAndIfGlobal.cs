using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRegressInvestigationByInvestigationTypeAndIfGlobal : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_regressactivity.db";

	private const string FILE = "h.回流活动(新).xlsx";

	private const string TABLE = "RegressInvestigation";

	private const string COMMAND = "select BinData from `RegressInvestigation` where InvestigationType=? And IfGlobal=?";

	private const string KEY_PREFIX = "RegressInvestigationByInvestigationTypeAndIfGlobal";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRegressInvestigationByInvestigationTypeAndIfGlobal()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_regressactivity.db"),
			("文件", "h.回流活动(新).xlsx"),
			("表名", "RegressInvestigation"),
			("语句", "select BinData from `RegressInvestigation` where InvestigationType=? And IfGlobal=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_regressactivity.db", "select BinData from `RegressInvestigation` where InvestigationType=? And IfGlobal=?");
	}

	public static RegressInvestigation? GetConfig(int p0InvestigationType, bool p1IfGlobal, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RegressInvestigationByInvestigationTypeAndIfGlobal"}#{p0InvestigationType}#{p1IfGlobal}");
			if (configBuffer != null)
			{
				return RegressInvestigation.GetRootAsRegressInvestigation(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("InvestigationType", (object)p0InvestigationType));
		((List<(string, object)>)(object)LogPair).Add(("IfGlobal", (object)p1IfGlobal));
		if (!ConfigCommon.BindInt(HandleId, 1, p0InvestigationType, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindBool(HandleId, 2, p1IfGlobal, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RegressInvestigation rootAsRegressInvestigation = RegressInvestigation.GetRootAsRegressInvestigation(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RegressInvestigationByInvestigationTypeAndIfGlobal"}#{p0InvestigationType}#{p1IfGlobal}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRegressInvestigation;
	}
}
