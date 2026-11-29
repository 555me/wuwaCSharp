using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMatchThreeBoardByBoardId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_matchthree.db";

	private const string FILE = "s.三消活动局内.xlsx";

	private const string TABLE = "MatchThreeBoard";

	private const string COMMAND = "select BinData from `MatchThreeBoard` where BoardId=?";

	private const string KEY_PREFIX = "MatchThreeBoardByBoardId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMatchThreeBoardByBoardId()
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
			("表名", "MatchThreeBoard"),
			("语句", "select BinData from `MatchThreeBoard` where BoardId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_matchthree.db", "select BinData from `MatchThreeBoard` where BoardId=?");
	}

	public static IReadOnlyList<MatchThreeBoard>? GetConfigList(int p0BoardId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MatchThreeBoard> readOnlyList = (IReadOnlyList<MatchThreeBoard>)ConfigCommon.GetConfig($"{"MatchThreeBoardByBoardId"}#{p0BoardId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BoardId", (object)p0BoardId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BoardId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MatchThreeBoard> list = new List<MatchThreeBoard>();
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
			MatchThreeBoard rootAsMatchThreeBoard = MatchThreeBoard.GetRootAsMatchThreeBoard(new ByteBuffer(array));
			list.Add(rootAsMatchThreeBoard);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MatchThreeBoardByBoardId"}#{p0BoardId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
