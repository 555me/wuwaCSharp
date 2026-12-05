using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDangoMonopolyGridByGroup : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dangomonopoly.db";

	private const string FILE = "t.团子大富翁.xlsx";

	private const string TABLE = "DangoMonopolyGrid";

	private const string COMMAND = "select BinData from `DangoMonopolyGrid` where GridGroupId=?";

	private const string KEY_PREFIX = "DangoMonopolyGridByGroup";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDangoMonopolyGridByGroup()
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
			("表名", "DangoMonopolyGrid"),
			("语句", "select BinData from `DangoMonopolyGrid` where GridGroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dangomonopoly.db", "select BinData from `DangoMonopolyGrid` where GridGroupId=?");
	}

	public static IReadOnlyList<DangoMonopolyGrid>? GetConfigList(int p0GridGroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DangoMonopolyGrid> readOnlyList = (IReadOnlyList<DangoMonopolyGrid>)ConfigCommon.GetConfig($"{"DangoMonopolyGridByGroup"}#{p0GridGroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GridGroupId", (object)p0GridGroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GridGroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<DangoMonopolyGrid> list = new List<DangoMonopolyGrid>();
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
			DangoMonopolyGrid rootAsDangoMonopolyGrid = DangoMonopolyGrid.GetRootAsDangoMonopolyGrid(new ByteBuffer(array));
			list.Add(rootAsDangoMonopolyGrid);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"DangoMonopolyGridByGroup"}#{p0GridGroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
