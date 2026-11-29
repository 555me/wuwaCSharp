using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBirthDayTextByDateAndType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_birthday.db";

	private const string FILE = "s.生日.xlsx";

	private const string TABLE = "BirthDayText";

	private const string COMMAND = "select BinData from `BirthDayText` where Date=? And DateType=?";

	private const string KEY_PREFIX = "BirthDayTextByDateAndType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBirthDayTextByDateAndType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_birthday.db"),
			("文件", "s.生日.xlsx"),
			("表名", "BirthDayText"),
			("语句", "select BinData from `BirthDayText` where Date=? And DateType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_birthday.db", "select BinData from `BirthDayText` where Date=? And DateType=?");
	}

	public static BirthDayText? GetConfig(int p0Date, int p1DateType, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"BirthDayTextByDateAndType"}#{p0Date}#{p1DateType}");
			if (configBuffer != null)
			{
				return BirthDayText.GetRootAsBirthDayText(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Date", (object)p0Date));
		((List<(string, object)>)(object)LogPair).Add(("DateType", (object)p1DateType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Date, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1DateType, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		BirthDayText rootAsBirthDayText = BirthDayText.GetRootAsBirthDayText(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"BirthDayTextByDateAndType"}#{p0Date}#{p1DateType}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsBirthDayText;
	}
}
