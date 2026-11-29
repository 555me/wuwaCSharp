using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTrackMoonHandbookRewardAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_moonchasing.db";

	private const string FILE = "z.追月节.xlsx";

	private const string TABLE = "TrackMoonHandbookReward";

	private const string COMMAND = "select BinData from `TrackMoonHandbookReward`";

	private const string KEY_PREFIX = "TrackMoonHandbookRewardAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTrackMoonHandbookRewardAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_moonchasing.db"),
			("文件", "z.追月节.xlsx"),
			("表名", "TrackMoonHandbookReward"),
			("语句", "select BinData from `TrackMoonHandbookReward`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_moonchasing.db", "select BinData from `TrackMoonHandbookReward`");
	}

	public static IReadOnlyList<TrackMoonHandbookReward>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TrackMoonHandbookReward> readOnlyList = (IReadOnlyList<TrackMoonHandbookReward>)ConfigCommon.GetConfig("TrackMoonHandbookRewardAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<TrackMoonHandbookReward> list = new List<TrackMoonHandbookReward>();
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
			TrackMoonHandbookReward rootAsTrackMoonHandbookReward = TrackMoonHandbookReward.GetRootAsTrackMoonHandbookReward(new ByteBuffer(array));
			list.Add(rootAsTrackMoonHandbookReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("TrackMoonHandbookRewardAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
