using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDangoMonopolyGridById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dangomonopoly.db";

	private const string FILE = "t.团子大富翁.xlsx";

	private const string TABLE = "DangoMonopolyGrid";

	private const string COMMAND = "select BinData from `DangoMonopolyGrid` where GridId=?";

	private const string KEY_PREFIX = "DangoMonopolyGridById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDangoMonopolyGridById()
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
			("语句", "select BinData from `DangoMonopolyGrid` where GridId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dangomonopoly.db", "select BinData from `DangoMonopolyGrid` where GridId=?");
	}

	public static DangoMonopolyGrid? GetConfig(int p0GridId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"DangoMonopolyGridById"}#{p0GridId}");
			if (configBuffer != null)
			{
				return DangoMonopolyGrid.GetRootAsDangoMonopolyGrid(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GridId", (object)p0GridId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GridId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		DangoMonopolyGrid rootAsDangoMonopolyGrid = DangoMonopolyGrid.GetRootAsDangoMonopolyGrid(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"DangoMonopolyGridById"}#{p0GridId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsDangoMonopolyGrid;
	}
}
