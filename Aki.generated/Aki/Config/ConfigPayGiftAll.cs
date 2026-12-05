using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPayGiftAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_paycurrency.db";

	private const string FILE = "c.充值.xlsx";

	private const string TABLE = "PayGift";

	private const string COMMAND = "select BinData from `PayGift`";

	private const string KEY_PREFIX = "PayGiftAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPayGiftAll()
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
			("表名", "PayGift"),
			("语句", "select BinData from `PayGift`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_paycurrency.db", "select BinData from `PayGift`");
	}

	public static IReadOnlyList<PayGift>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PayGift> readOnlyList = (IReadOnlyList<PayGift>)ConfigCommon.GetConfig("PayGiftAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PayGift> list = new List<PayGift>();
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
			PayGift rootAsPayGift = PayGift.GetRootAsPayGift(new ByteBuffer(array));
			list.Add(rootAsPayGift);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PayGiftAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
