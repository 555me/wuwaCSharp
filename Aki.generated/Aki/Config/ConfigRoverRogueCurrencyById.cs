using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoverRogueCurrencyById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roverlike.db";

	private const string FILE = "f.俯视肉鸽_局外.xlsx";

	private const string TABLE = "RoverRogueCurrency";

	private const string COMMAND = "select BinData from `RoverRogueCurrency` where Id=?";

	private const string KEY_PREFIX = "RoverRogueCurrencyById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoverRogueCurrencyById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roverlike.db"),
			("文件", "f.俯视肉鸽_局外.xlsx"),
			("表名", "RoverRogueCurrency"),
			("语句", "select BinData from `RoverRogueCurrency` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roverlike.db", "select BinData from `RoverRogueCurrency` where Id=?");
	}

	public static RoverRogueCurrency? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RoverRogueCurrencyById"}#{p0Id}");
			if (configBuffer != null)
			{
				return RoverRogueCurrency.GetRootAsRoverRogueCurrency(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RoverRogueCurrency rootAsRoverRogueCurrency = RoverRogueCurrency.GetRootAsRoverRogueCurrency(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RoverRogueCurrencyById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRoverRogueCurrency;
	}
}
