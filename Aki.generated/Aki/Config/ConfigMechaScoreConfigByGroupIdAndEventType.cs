using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaScoreConfigByGroupIdAndEventType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mechascoreconfig.db";

	private const string FILE = "j.机甲赛道计分配置.xlsx";

	private const string TABLE = "MechaScoreConfig";

	private const string COMMAND = "select BinData from `MechaScoreConfig` where GroupId=? And ScoreEventType=?";

	private const string KEY_PREFIX = "MechaScoreConfigByGroupIdAndEventType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaScoreConfigByGroupIdAndEventType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mechascoreconfig.db"),
			("文件", "j.机甲赛道计分配置.xlsx"),
			("表名", "MechaScoreConfig"),
			("语句", "select BinData from `MechaScoreConfig` where GroupId=? And ScoreEventType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mechascoreconfig.db", "select BinData from `MechaScoreConfig` where GroupId=? And ScoreEventType=?");
	}

	public static IReadOnlyList<MechaScoreConfig>? GetConfigList(int p0GroupId, int p1ScoreEventType, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MechaScoreConfig> readOnlyList = (IReadOnlyList<MechaScoreConfig>)ConfigCommon.GetConfig($"{"MechaScoreConfigByGroupIdAndEventType"}#{p0GroupId}#{p1ScoreEventType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GroupId", (object)p0GroupId));
		((List<(string, object)>)(object)LogPair).Add(("ScoreEventType", (object)p1ScoreEventType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GroupId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1ScoreEventType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MechaScoreConfig> list = new List<MechaScoreConfig>();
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
			MechaScoreConfig rootAsMechaScoreConfig = MechaScoreConfig.GetRootAsMechaScoreConfig(new ByteBuffer(array));
			list.Add(rootAsMechaScoreConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MechaScoreConfigByGroupIdAndEventType"}#{p0GroupId}#{p1ScoreEventType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
