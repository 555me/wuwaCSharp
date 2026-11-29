using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigResElementLevelGainByTargetType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_permanentrogue.db";

	private const string FILE = "c.常驻肉鸽.xlsx";

	private const string TABLE = "ResElementLevelGain";

	private const string COMMAND = "select BinData from `ResElementLevelGain` where TargetType=?";

	private const string KEY_PREFIX = "ResElementLevelGainByTargetType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigResElementLevelGainByTargetType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_permanentrogue.db"),
			("文件", "c.常驻肉鸽.xlsx"),
			("表名", "ResElementLevelGain"),
			("语句", "select BinData from `ResElementLevelGain` where TargetType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_permanentrogue.db", "select BinData from `ResElementLevelGain` where TargetType=?");
	}

	public static ResElementLevelGain? GetConfig(int p0TargetType, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ResElementLevelGainByTargetType"}#{p0TargetType}");
			if (configBuffer != null)
			{
				return ResElementLevelGain.GetRootAsResElementLevelGain(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TargetType", (object)p0TargetType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TargetType, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ResElementLevelGain rootAsResElementLevelGain = ResElementLevelGain.GetRootAsResElementLevelGain(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ResElementLevelGainByTargetType"}#{p0TargetType}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsResElementLevelGain;
	}
}
