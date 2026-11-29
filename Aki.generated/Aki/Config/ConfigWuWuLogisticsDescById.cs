using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWuWuLogisticsDescById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_wuwutask.db";

	private const string FILE = "w.呜呜签到.xlsx";

	private const string TABLE = "WuWuLogisticsDesc";

	private const string COMMAND = "select BinData from `WuWuLogisticsDesc` where Id=?";

	private const string KEY_PREFIX = "WuWuLogisticsDescById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWuWuLogisticsDescById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_wuwutask.db"),
			("文件", "w.呜呜签到.xlsx"),
			("表名", "WuWuLogisticsDesc"),
			("语句", "select BinData from `WuWuLogisticsDesc` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_wuwutask.db", "select BinData from `WuWuLogisticsDesc` where Id=?");
	}

	public static WuWuLogisticsDesc? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"WuWuLogisticsDescById"}#{p0Id}");
			if (configBuffer != null)
			{
				return WuWuLogisticsDesc.GetRootAsWuWuLogisticsDesc(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		WuWuLogisticsDesc rootAsWuWuLogisticsDesc = WuWuLogisticsDesc.GetRootAsWuWuLogisticsDesc(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"WuWuLogisticsDescById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsWuWuLogisticsDesc;
	}
}
