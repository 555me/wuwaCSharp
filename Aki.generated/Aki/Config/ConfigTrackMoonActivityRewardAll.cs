using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTrackMoonActivityRewardAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_trackmoonactivity.db";

	private const string FILE = "z.追月节活动.xlsx";

	private const string TABLE = "TrackMoonActivityReward";

	private const string COMMAND = "select BinData from `TrackMoonActivityReward`";

	private const string KEY_PREFIX = "TrackMoonActivityRewardAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTrackMoonActivityRewardAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_trackmoonactivity.db"),
			("文件", "z.追月节活动.xlsx"),
			("表名", "TrackMoonActivityReward"),
			("语句", "select BinData from `TrackMoonActivityReward`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_trackmoonactivity.db", "select BinData from `TrackMoonActivityReward`");
	}

	public static IReadOnlyList<TrackMoonActivityReward>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TrackMoonActivityReward> readOnlyList = (IReadOnlyList<TrackMoonActivityReward>)ConfigCommon.GetConfig("TrackMoonActivityRewardAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<TrackMoonActivityReward> list = new List<TrackMoonActivityReward>();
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
			TrackMoonActivityReward rootAsTrackMoonActivityReward = TrackMoonActivityReward.GetRootAsTrackMoonActivityReward(new ByteBuffer(array));
			list.Add(rootAsTrackMoonActivityReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("TrackMoonActivityRewardAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
