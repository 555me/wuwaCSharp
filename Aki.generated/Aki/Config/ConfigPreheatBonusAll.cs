using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPreheatBonusAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_preheat.db";

	private const string FILE = "y.预热签到活动.xlsx";

	private const string TABLE = "PreheatBonus";

	private const string COMMAND = "select BinData from `PreheatBonus`";

	private const string KEY_PREFIX = "PreheatBonusAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPreheatBonusAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_preheat.db"),
			("文件", "y.预热签到活动.xlsx"),
			("表名", "PreheatBonus"),
			("语句", "select BinData from `PreheatBonus`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_preheat.db", "select BinData from `PreheatBonus`");
	}

	public static IReadOnlyList<PreheatBonus>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PreheatBonus> readOnlyList = (IReadOnlyList<PreheatBonus>)ConfigCommon.GetConfig("PreheatBonusAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PreheatBonus> list = new List<PreheatBonus>();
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
			PreheatBonus rootAsPreheatBonus = PreheatBonus.GetRootAsPreheatBonus(new ByteBuffer(array));
			list.Add(rootAsPreheatBonus);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PreheatBonusAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
