using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBackgroundCardAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_personal_card.db";

	private const string FILE = "m.名片.xlsx";

	private const string TABLE = "BackgroundCard";

	private const string COMMAND = "select BinData from `BackgroundCard`";

	private const string KEY_PREFIX = "BackgroundCardAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBackgroundCardAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_personal_card.db"),
			("文件", "m.名片.xlsx"),
			("表名", "BackgroundCard"),
			("语句", "select BinData from `BackgroundCard`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_personal_card.db", "select BinData from `BackgroundCard`");
	}

	public static IReadOnlyList<BackgroundCard>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BackgroundCard> readOnlyList = (IReadOnlyList<BackgroundCard>)ConfigCommon.GetConfig("BackgroundCardAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<BackgroundCard> list = new List<BackgroundCard>();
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
			BackgroundCard rootAsBackgroundCard = BackgroundCard.GetRootAsBackgroundCard(new ByteBuffer(array));
			list.Add(rootAsBackgroundCard);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("BackgroundCardAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
