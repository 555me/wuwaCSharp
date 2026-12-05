using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTetrisByActivityIdAndGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_tetris.db";

	private const string FILE = "e.俄罗斯方块.xlsx";

	private const string TABLE = "Tetris";

	private const string COMMAND = "select BinData from `Tetris` where ActivityId=? And GroupId=?";

	private const string KEY_PREFIX = "TetrisByActivityIdAndGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTetrisByActivityIdAndGroupId()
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
			("表名", "Tetris"),
			("语句", "select BinData from `Tetris` where ActivityId=? And GroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_tetris.db", "select BinData from `Tetris` where ActivityId=? And GroupId=?");
	}

	public static IReadOnlyList<Tetris>? GetConfigList(int p0ActivityId, int p1GroupId, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Tetris> readOnlyList = (IReadOnlyList<Tetris>)ConfigCommon.GetConfig($"{"TetrisByActivityIdAndGroupId"}#{p0ActivityId}#{p1GroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		((List<(string, object)>)(object)LogPair).Add(("GroupId", (object)p1GroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1GroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<Tetris> list = new List<Tetris>();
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
			Tetris rootAsTetris = Tetris.GetRootAsTetris(new ByteBuffer(array));
			list.Add(rootAsTetris);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"TetrisByActivityIdAndGroupId"}#{p0ActivityId}#{p1GroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
