using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDarkCoastDeliveryAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dragon_ball.db";

	private const string FILE = "m.鸣素体.xlsx";

	private const string TABLE = "DarkCoastDelivery";

	private const string COMMAND = "select BinData from `DarkCoastDelivery`";

	private const string KEY_PREFIX = "DarkCoastDeliveryAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDarkCoastDeliveryAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dragon_ball.db"),
			("文件", "m.鸣素体.xlsx"),
			("表名", "DarkCoastDelivery"),
			("语句", "select BinData from `DarkCoastDelivery`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dragon_ball.db", "select BinData from `DarkCoastDelivery`");
	}

	public static IReadOnlyList<DarkCoastDelivery>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DarkCoastDelivery> readOnlyList = (IReadOnlyList<DarkCoastDelivery>)ConfigCommon.GetConfig("DarkCoastDeliveryAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DarkCoastDelivery> list = new List<DarkCoastDelivery>();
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
			DarkCoastDelivery rootAsDarkCoastDelivery = DarkCoastDelivery.GetRootAsDarkCoastDelivery(new ByteBuffer(array));
			list.Add(rootAsDarkCoastDelivery);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DarkCoastDeliveryAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
