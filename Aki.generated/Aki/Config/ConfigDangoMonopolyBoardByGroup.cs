using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDangoMonopolyBoardByGroup : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dangomonopoly.db";

	private const string FILE = "t.团子大富翁.xlsx";

	private const string TABLE = "DangoMonopolyBoard";

	private const string COMMAND = "select BinData from `DangoMonopolyBoard` where BoardGroupId=?";

	private const string KEY_PREFIX = "DangoMonopolyBoardByGroup";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDangoMonopolyBoardByGroup()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dangomonopoly.db"),
			("文件", "t.团子大富翁.xlsx"),
			("表名", "DangoMonopolyBoard"),
			("语句", "select BinData from `DangoMonopolyBoard` where BoardGroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dangomonopoly.db", "select BinData from `DangoMonopolyBoard` where BoardGroupId=?");
	}

	public static IReadOnlyList<DangoMonopolyBoard>? GetConfigList(int p0BoardGroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DangoMonopolyBoard> readOnlyList = (IReadOnlyList<DangoMonopolyBoard>)ConfigCommon.GetConfig($"{"DangoMonopolyBoardByGroup"}#{p0BoardGroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BoardGroupId", (object)p0BoardGroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BoardGroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<DangoMonopolyBoard> list = new List<DangoMonopolyBoard>();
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
			DangoMonopolyBoard rootAsDangoMonopolyBoard = DangoMonopolyBoard.GetRootAsDangoMonopolyBoard(new ByteBuffer(array));
			list.Add(rootAsDangoMonopolyBoard);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"DangoMonopolyBoardByGroup"}#{p0BoardGroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
