using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWanderingTrailsZoneAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_wanderingtrails.db";

	private const string FILE = "p.漂泊行迹.xlsx";

	private const string TABLE = "WanderingTrailsZone";

	private const string COMMAND = "select BinData from `WanderingTrailsZone`";

	private const string KEY_PREFIX = "WanderingTrailsZoneAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWanderingTrailsZoneAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_wanderingtrails.db"),
			("文件", "p.漂泊行迹.xlsx"),
			("表名", "WanderingTrailsZone"),
			("语句", "select BinData from `WanderingTrailsZone`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_wanderingtrails.db", "select BinData from `WanderingTrailsZone`");
	}

	public static IReadOnlyList<WanderingTrailsZone>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<WanderingTrailsZone> readOnlyList = (IReadOnlyList<WanderingTrailsZone>)ConfigCommon.GetConfig("WanderingTrailsZoneAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<WanderingTrailsZone> list = new List<WanderingTrailsZone>();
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
			WanderingTrailsZone rootAsWanderingTrailsZone = WanderingTrailsZone.GetRootAsWanderingTrailsZone(new ByteBuffer(array));
			list.Add(rootAsWanderingTrailsZone);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("WanderingTrailsZoneAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
