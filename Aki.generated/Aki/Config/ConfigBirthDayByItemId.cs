using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBirthDayByItemId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_birthday.db";

	private const string FILE = "s.生日.xlsx";

	private const string TABLE = "BirthDay";

	private const string COMMAND = "select BinData from `BirthDay` where BirthDayCardItemId=?";

	private const string KEY_PREFIX = "BirthDayByItemId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBirthDayByItemId()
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
			("表名", "BirthDay"),
			("语句", "select BinData from `BirthDay` where BirthDayCardItemId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_birthday.db", "select BinData from `BirthDay` where BirthDayCardItemId=?");
	}

	public static BirthDay? GetConfig(int p0BirthDayCardItemId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"BirthDayByItemId"}#{p0BirthDayCardItemId}");
			if (configBuffer != null)
			{
				return BirthDay.GetRootAsBirthDay(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BirthDayCardItemId", (object)p0BirthDayCardItemId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BirthDayCardItemId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		BirthDay rootAsBirthDay = BirthDay.GetRootAsBirthDay(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"BirthDayByItemId"}#{p0BirthDayCardItemId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsBirthDay;
	}
}
