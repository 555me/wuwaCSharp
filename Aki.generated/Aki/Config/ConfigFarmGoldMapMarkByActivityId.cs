using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFarmGoldMapMarkByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_farmgold.db";

	private const string FILE = "b.爆金币活动.xlsx";

	private const string TABLE = "FarmGoldMapMark";

	private const string COMMAND = "select BinData from `FarmGoldMapMark` where ActivityId=?";

	private const string KEY_PREFIX = "FarmGoldMapMarkByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFarmGoldMapMarkByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_farmgold.db"),
			("文件", "b.爆金币活动.xlsx"),
			("表名", "FarmGoldMapMark"),
			("语句", "select BinData from `FarmGoldMapMark` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_farmgold.db", "select BinData from `FarmGoldMapMark` where ActivityId=?");
	}

	public static FarmGoldMapMark? GetConfig(int p0ActivityId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"FarmGoldMapMarkByActivityId"}#{p0ActivityId}");
			if (configBuffer != null)
			{
				return FarmGoldMapMark.GetRootAsFarmGoldMapMark(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		FarmGoldMapMark rootAsFarmGoldMapMark = FarmGoldMapMark.GetRootAsFarmGoldMapMark(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"FarmGoldMapMarkByActivityId"}#{p0ActivityId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFarmGoldMapMark;
	}
}
