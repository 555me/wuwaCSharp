using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMatchThreeCommentAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_matchthree.db";

	private const string FILE = "s.三消活动局内.xlsx";

	private const string TABLE = "MatchThreeComment";

	private const string COMMAND = "select BinData from `MatchThreeComment`";

	private const string KEY_PREFIX = "MatchThreeCommentAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMatchThreeCommentAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_matchthree.db"),
			("文件", "s.三消活动局内.xlsx"),
			("表名", "MatchThreeComment"),
			("语句", "select BinData from `MatchThreeComment`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_matchthree.db", "select BinData from `MatchThreeComment`");
	}

	public static IReadOnlyList<MatchThreeComment>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MatchThreeComment> readOnlyList = (IReadOnlyList<MatchThreeComment>)ConfigCommon.GetConfig("MatchThreeCommentAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MatchThreeComment> list = new List<MatchThreeComment>();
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
			MatchThreeComment rootAsMatchThreeComment = MatchThreeComment.GetRootAsMatchThreeComment(new ByteBuffer(array));
			list.Add(rootAsMatchThreeComment);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MatchThreeCommentAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
