using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWeekCardByPayGiftId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_weekcard.db";

	private const string FILE = "z.周卡.xlsx";

	private const string TABLE = "WeekCard";

	private const string COMMAND = "select BinData from `WeekCard` where PayGiftId=?";

	private const string KEY_PREFIX = "WeekCardByPayGiftId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWeekCardByPayGiftId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_weekcard.db"),
			("文件", "z.周卡.xlsx"),
			("表名", "WeekCard"),
			("语句", "select BinData from `WeekCard` where PayGiftId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_weekcard.db", "select BinData from `WeekCard` where PayGiftId=?");
	}

	public static WeekCard? GetConfig(int p0PayGiftId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"WeekCardByPayGiftId"}#{p0PayGiftId}");
			if (configBuffer != null)
			{
				return WeekCard.GetRootAsWeekCard(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PayGiftId", (object)p0PayGiftId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PayGiftId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		WeekCard rootAsWeekCard = WeekCard.GetRootAsWeekCard(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"WeekCardByPayGiftId"}#{p0PayGiftId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsWeekCard;
	}

	public static IReadOnlyList<WeekCard>? GetConfigList(int p0PayGiftId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<WeekCard> readOnlyList = (IReadOnlyList<WeekCard>)ConfigCommon.GetConfig($"{"WeekCardByPayGiftId"}#{p0PayGiftId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PayGiftId", (object)p0PayGiftId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PayGiftId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<WeekCard> list = new List<WeekCard>();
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
			WeekCard rootAsWeekCard = WeekCard.GetRootAsWeekCard(new ByteBuffer(array));
			list.Add(rootAsWeekCard);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"WeekCardByPayGiftId"}#{p0PayGiftId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
