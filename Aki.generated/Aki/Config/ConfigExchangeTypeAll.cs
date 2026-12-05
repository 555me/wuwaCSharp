using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigExchangeTypeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_compose.db";

	private const string FILE = "h.合成.xlsx";

	private const string TABLE = "ExchangeType";

	private const string COMMAND = "select BinData from `ExchangeType`";

	private const string KEY_PREFIX = "ExchangeTypeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigExchangeTypeAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_compose.db"),
			("文件", "h.合成.xlsx"),
			("表名", "ExchangeType"),
			("语句", "select BinData from `ExchangeType`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_compose.db", "select BinData from `ExchangeType`");
	}

	public static IReadOnlyList<ExchangeType>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ExchangeType> readOnlyList = (IReadOnlyList<ExchangeType>)ConfigCommon.GetConfig("ExchangeTypeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ExchangeType> list = new List<ExchangeType>();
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
			ExchangeType rootAsExchangeType = ExchangeType.GetRootAsExchangeType(new ByteBuffer(array));
			list.Add(rootAsExchangeType);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ExchangeTypeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
