using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTetrisPresetByLevelIdAndRound : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_tetris.db";

	private const string FILE = "e.俄罗斯方块.xlsx";

	private const string TABLE = "TetrisPreset";

	private const string COMMAND = "select BinData from `TetrisPreset` where LevelId=? And Round=?";

	private const string KEY_PREFIX = "TetrisPresetByLevelIdAndRound";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTetrisPresetByLevelIdAndRound()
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
			("表名", "TetrisPreset"),
			("语句", "select BinData from `TetrisPreset` where LevelId=? And Round=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_tetris.db", "select BinData from `TetrisPreset` where LevelId=? And Round=?");
	}

	public static IReadOnlyList<TetrisPreset>? GetConfigList(int p0LevelId, int p1Round, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TetrisPreset> readOnlyList = (IReadOnlyList<TetrisPreset>)ConfigCommon.GetConfig($"{"TetrisPresetByLevelIdAndRound"}#{p0LevelId}#{p1Round}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("LevelId", (object)p0LevelId));
		((List<(string, object)>)(object)LogPair).Add(("Round", (object)p1Round));
		if (!ConfigCommon.BindInt(HandleId, 1, p0LevelId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Round, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<TetrisPreset> list = new List<TetrisPreset>();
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
			TetrisPreset rootAsTetrisPreset = TetrisPreset.GetRootAsTetrisPreset(new ByteBuffer(array));
			list.Add(rootAsTetrisPreset);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"TetrisPresetByLevelIdAndRound"}#{p0LevelId}#{p1Round}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
