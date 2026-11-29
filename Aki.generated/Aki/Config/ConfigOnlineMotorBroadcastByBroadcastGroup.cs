using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigOnlineMotorBroadcastByBroadcastGroup : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db.onlinemotor.db";

	private const string FILE = "l.联机摩托跑酷.xlsx";

	private const string TABLE = "OnlineMotorBroadcast";

	private const string COMMAND = "select BinData from `OnlineMotorBroadcast` where BroadcastGroup=?";

	private const string KEY_PREFIX = "OnlineMotorBroadcastByBroadcastGroup";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigOnlineMotorBroadcastByBroadcastGroup()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db.onlinemotor.db"),
			("文件", "l.联机摩托跑酷.xlsx"),
			("表名", "OnlineMotorBroadcast"),
			("语句", "select BinData from `OnlineMotorBroadcast` where BroadcastGroup=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db.onlinemotor.db", "select BinData from `OnlineMotorBroadcast` where BroadcastGroup=?");
	}

	public static IReadOnlyList<OnlineMotorBroadcast>? GetConfigList(int p0BroadcastGroup, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<OnlineMotorBroadcast> readOnlyList = (IReadOnlyList<OnlineMotorBroadcast>)ConfigCommon.GetConfig($"{"OnlineMotorBroadcastByBroadcastGroup"}#{p0BroadcastGroup}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BroadcastGroup", (object)p0BroadcastGroup));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BroadcastGroup, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<OnlineMotorBroadcast> list = new List<OnlineMotorBroadcast>();
		while (ConfigCommon.Step(HandleId, false, (LogList<(string, object)>)(object)LogPair) == 1)
		{
			byte[] array = null;
			bool flag;
			(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
			if (!flag)
			{
				ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
				return null;
			}
			OnlineMotorBroadcast rootAsOnlineMotorBroadcast = OnlineMotorBroadcast.GetRootAsOnlineMotorBroadcast(new ByteBuffer(array));
			list.Add(rootAsOnlineMotorBroadcast);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"OnlineMotorBroadcastByBroadcastGroup"}#{p0BroadcastGroup}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
