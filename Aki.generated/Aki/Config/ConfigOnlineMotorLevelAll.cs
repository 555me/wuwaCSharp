using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigOnlineMotorLevelAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db.onlinemotor.db";

	private const string FILE = "l.联机摩托跑酷.xlsx";

	private const string TABLE = "OnlineMotorLevel";

	private const string COMMAND = "select BinData from `OnlineMotorLevel`";

	private const string KEY_PREFIX = "OnlineMotorLevelAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigOnlineMotorLevelAll()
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
			("表名", "OnlineMotorLevel"),
			("语句", "select BinData from `OnlineMotorLevel`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db.onlinemotor.db", "select BinData from `OnlineMotorLevel`");
	}

	public static IReadOnlyList<OnlineMotorLevel>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<OnlineMotorLevel> readOnlyList = (IReadOnlyList<OnlineMotorLevel>)ConfigCommon.GetConfig("OnlineMotorLevelAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<OnlineMotorLevel> list = new List<OnlineMotorLevel>();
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
			OnlineMotorLevel rootAsOnlineMotorLevel = OnlineMotorLevel.GetRootAsOnlineMotorLevel(new ByteBuffer(array));
			list.Add(rootAsOnlineMotorLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("OnlineMotorLevelAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
