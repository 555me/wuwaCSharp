using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLinkageRewardByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_linkagereward.db";

	private const string FILE = "l.联动签到活动.xlsx";

	private const string TABLE = "LinkageReward";

	private const string COMMAND = "select BinData from `LinkageReward` where ActivityId=?";

	private const string KEY_PREFIX = "LinkageRewardByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLinkageRewardByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_linkagereward.db"),
			("文件", "l.联动签到活动.xlsx"),
			("表名", "LinkageReward"),
			("语句", "select BinData from `LinkageReward` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_linkagereward.db", "select BinData from `LinkageReward` where ActivityId=?");
	}

	public static IReadOnlyList<LinkageReward>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<LinkageReward> readOnlyList = (IReadOnlyList<LinkageReward>)ConfigCommon.GetConfig($"{"LinkageRewardByActivityId"}#{p0ActivityId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<LinkageReward> list = new List<LinkageReward>();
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
			LinkageReward rootAsLinkageReward = LinkageReward.GetRootAsLinkageReward(new ByteBuffer(array));
			list.Add(rootAsLinkageReward);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"LinkageRewardByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
