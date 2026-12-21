using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTrialMechaByBindToTrialRole : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mecha.db";

	private const string FILE = "j.机甲试用.xlsx";

	private const string TABLE = "TrialMecha";

	private const string COMMAND = "select BinData from `TrialMecha` where BindToTrialRole=?";

	private const string KEY_PREFIX = "TrialMechaByBindToTrialRole";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTrialMechaByBindToTrialRole()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mecha.db"),
			("文件", "j.机甲试用.xlsx"),
			("表名", "TrialMecha"),
			("语句", "select BinData from `TrialMecha` where BindToTrialRole=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mecha.db", "select BinData from `TrialMecha` where BindToTrialRole=?");
	}

	public static TrialMecha? GetConfig(int p0BindToTrialRole, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"TrialMechaByBindToTrialRole"}#{p0BindToTrialRole}");
			if (configBuffer != null)
			{
				return TrialMecha.GetRootAsTrialMecha(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BindToTrialRole", (object)p0BindToTrialRole));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BindToTrialRole, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		TrialMecha rootAsTrialMecha = TrialMecha.GetRootAsTrialMecha(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"TrialMechaByBindToTrialRole"}#{p0BindToTrialRole}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsTrialMecha;
	}
}
