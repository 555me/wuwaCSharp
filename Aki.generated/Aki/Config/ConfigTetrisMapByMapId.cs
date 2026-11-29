using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTetrisMapByMapId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_tetris.db";

	private const string FILE = "e.俄罗斯方块.xlsx";

	private const string TABLE = "TetrisMap";

	private const string COMMAND = "select BinData from `TetrisMap` where MapId=?";

	private const string KEY_PREFIX = "TetrisMapByMapId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTetrisMapByMapId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_tetris.db"),
			("文件", "e.俄罗斯方块.xlsx"),
			("表名", "TetrisMap"),
			("语句", "select BinData from `TetrisMap` where MapId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_tetris.db", "select BinData from `TetrisMap` where MapId=?");
	}

	public static IReadOnlyList<TetrisMap>? GetConfigList(int p0MapID, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TetrisMap> readOnlyList = (IReadOnlyList<TetrisMap>)ConfigCommon.GetConfig($"{"TetrisMapByMapId"}#{p0MapID}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MapID", (object)p0MapID));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MapID, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<TetrisMap> list = new List<TetrisMap>();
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
			TetrisMap rootAsTetrisMap = TetrisMap.GetRootAsTetrisMap(new ByteBuffer(array));
			list.Add(rootAsTetrisMap);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"TetrisMapByMapId"}#{p0MapID}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
