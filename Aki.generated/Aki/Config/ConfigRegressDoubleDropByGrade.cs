using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRegressDoubleDropByGrade : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_regressactivity.db";

	private const string FILE = "h.回流活动(新).xlsx";

	private const string TABLE = "RegressDoubleDrop";

	private const string COMMAND = "select BinData from `RegressDoubleDrop` where Grade=?";

	private const string KEY_PREFIX = "RegressDoubleDropByGrade";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRegressDoubleDropByGrade()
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
			("表名", "RegressDoubleDrop"),
			("语句", "select BinData from `RegressDoubleDrop` where Grade=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_regressactivity.db", "select BinData from `RegressDoubleDrop` where Grade=?");
	}

	public static RegressDoubleDrop? GetConfig(int p0Grade, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RegressDoubleDropByGrade"}#{p0Grade}");
			if (configBuffer != null)
			{
				return RegressDoubleDrop.GetRootAsRegressDoubleDrop(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Grade", (object)p0Grade));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Grade, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RegressDoubleDrop rootAsRegressDoubleDrop = RegressDoubleDrop.GetRootAsRegressDoubleDrop(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RegressDoubleDropByGrade"}#{p0Grade}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRegressDoubleDrop;
	}
}
