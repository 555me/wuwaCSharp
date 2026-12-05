using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDirectTrainMainByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_directtrain.db";

	private const string FILE = "j.剧情直通车活动.xlsx";

	private const string TABLE = "DirectTrainMain";

	private const string COMMAND = "select BinData from `DirectTrainMain` where ActivityId=?";

	private const string KEY_PREFIX = "DirectTrainMainByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDirectTrainMainByActivityId()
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
			("表名", "DirectTrainMain"),
			("语句", "select BinData from `DirectTrainMain` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_directtrain.db", "select BinData from `DirectTrainMain` where ActivityId=?");
	}

	public static DirectTrainMain? GetConfig(int p0ActivityId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"DirectTrainMainByActivityId"}#{p0ActivityId}");
			if (configBuffer != null)
			{
				return DirectTrainMain.GetRootAsDirectTrainMain(configBuffer);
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
		DirectTrainMain rootAsDirectTrainMain = DirectTrainMain.GetRootAsDirectTrainMain(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"DirectTrainMainByActivityId"}#{p0ActivityId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsDirectTrainMain;
	}
}
