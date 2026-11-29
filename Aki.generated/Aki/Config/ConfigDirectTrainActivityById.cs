using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDirectTrainActivityById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_directtrain.db";

	private const string FILE = "j.剧情直通车活动.xlsx";

	private const string TABLE = "DirectTrainActivity";

	private const string COMMAND = "select BinData from `DirectTrainActivity` where Id=?";

	private const string KEY_PREFIX = "DirectTrainActivityById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDirectTrainActivityById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_directtrain.db"),
			("文件", "j.剧情直通车活动.xlsx"),
			("表名", "DirectTrainActivity"),
			("语句", "select BinData from `DirectTrainActivity` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_directtrain.db", "select BinData from `DirectTrainActivity` where Id=?");
	}

	public static DirectTrainActivity? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"DirectTrainActivityById"}#{p0Id}");
			if (configBuffer != null)
			{
				return DirectTrainActivity.GetRootAsDirectTrainActivity(configBuffer);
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
		DirectTrainActivity rootAsDirectTrainActivity = DirectTrainActivity.GetRootAsDirectTrainActivity(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"DirectTrainActivityById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsDirectTrainActivity;
	}
}
