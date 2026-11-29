using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigArtemisByDay : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_artemis.db";

	private const string FILE = "a.爱弥斯预热签到活动.xlsx";

	private const string TABLE = "Artemis";

	private const string COMMAND = "select BinData from `Artemis` where ActivityId=? AND UnlockDay=?";

	private const string KEY_PREFIX = "ArtemisByDay";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigArtemisByDay()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_artemis.db"),
			("文件", "a.爱弥斯预热签到活动.xlsx"),
			("表名", "Artemis"),
			("语句", "select BinData from `Artemis` where ActivityId=? AND UnlockDay=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_artemis.db", "select BinData from `Artemis` where ActivityId=? AND UnlockDay=?");
	}

	public static Artemis? GetConfig(int p0ActivityId, int p1UnlockDay, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ArtemisByDay"}#{p0ActivityId}#{p1UnlockDay}");
			if (configBuffer != null)
			{
				return Artemis.GetRootAsArtemis(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		((List<(string, object)>)(object)LogPair).Add(("UnlockDay", (object)p1UnlockDay));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1UnlockDay, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		Artemis rootAsArtemis = Artemis.GetRootAsArtemis(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ArtemisByDay"}#{p0ActivityId}#{p1UnlockDay}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsArtemis;
	}
}
