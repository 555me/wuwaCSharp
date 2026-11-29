using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRecallEntityByRecallAndInstanceId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questrecall.db";

	private const string FILE = "r.任务回顾.xlsx";

	private const string TABLE = "RecallEntity";

	private const string COMMAND = "select BinData from `RecallEntity` where RecallId=? AND InstanceId=?";

	private const string KEY_PREFIX = "RecallEntityByRecallAndInstanceId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRecallEntityByRecallAndInstanceId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_questrecall.db"),
			("文件", "r.任务回顾.xlsx"),
			("表名", "RecallEntity"),
			("语句", "select BinData from `RecallEntity` where RecallId=? AND InstanceId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questrecall.db", "select BinData from `RecallEntity` where RecallId=? AND InstanceId=?");
	}

	public static RecallEntity? GetConfig(int p0RecallId, int p1InstanceId, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RecallEntityByRecallAndInstanceId"}#{p0RecallId}#{p1InstanceId}");
			if (configBuffer != null)
			{
				return RecallEntity.GetRootAsRecallEntity(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RecallId", (object)p0RecallId));
		((List<(string, object)>)(object)LogPair).Add(("InstanceId", (object)p1InstanceId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RecallId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1InstanceId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RecallEntity rootAsRecallEntity = RecallEntity.GetRootAsRecallEntity(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RecallEntityByRecallAndInstanceId"}#{p0RecallId}#{p1InstanceId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRecallEntity;
	}
}
