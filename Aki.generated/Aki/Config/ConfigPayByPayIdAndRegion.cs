using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPayByPayIdAndRegion : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_paycurrency.db";

	private const string FILE = "c.充值.xlsx";

	private const string TABLE = "Pay";

	private const string COMMAND = "select BinData from `Pay` where PayId=? AND Region=?";

	private const string KEY_PREFIX = "PayByPayIdAndRegion";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPayByPayIdAndRegion()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_paycurrency.db"),
			("文件", "c.充值.xlsx"),
			("表名", "Pay"),
			("语句", "select BinData from `Pay` where PayId=? AND Region=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_paycurrency.db", "select BinData from `Pay` where PayId=? AND Region=?");
	}

	public static IReadOnlyList<Pay>? GetConfigList(int p0PayId, string p1Region, bool useCache = true)
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Pay> readOnlyList = (IReadOnlyList<Pay>)ConfigCommon.GetConfig($"{"PayByPayIdAndRegion"}#{p0PayId}#{p1Region}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PayId", (object)p0PayId));
		((List<(string, object)>)(object)LogPair).Add(("Region", (object)p1Region));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PayId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindString(HandleId, 2, p1Region, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<Pay> list = new List<Pay>();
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
			Pay rootAsPay = Pay.GetRootAsPay(new ByteBuffer(array));
			list.Add(rootAsPay);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"PayByPayIdAndRegion"}#{p0PayId}#{p1Region}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
