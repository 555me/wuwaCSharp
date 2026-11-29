using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSolarSchoolScratchTicketCoByRoundId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_solarschool.db";

	private const string FILE = "d.第二索拉_玩法.xlsx";

	private const string TABLE = "SolarSchoolScratchTicketCo";

	private const string COMMAND = "select BinData from `SolarSchoolScratchTicketCo` where RoundId=?";

	private const string KEY_PREFIX = "SolarSchoolScratchTicketCoByRoundId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSolarSchoolScratchTicketCoByRoundId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_solarschool.db"),
			("文件", "d.第二索拉_玩法.xlsx"),
			("表名", "SolarSchoolScratchTicketCo"),
			("语句", "select BinData from `SolarSchoolScratchTicketCo` where RoundId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_solarschool.db", "select BinData from `SolarSchoolScratchTicketCo` where RoundId=?");
	}

	public static SolarSchoolScratchTicketCo? GetConfig(int p0RoundId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"SolarSchoolScratchTicketCoByRoundId"}#{p0RoundId}");
			if (configBuffer != null)
			{
				return SolarSchoolScratchTicketCo.GetRootAsSolarSchoolScratchTicketCo(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoundId", (object)p0RoundId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoundId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		SolarSchoolScratchTicketCo rootAsSolarSchoolScratchTicketCo = SolarSchoolScratchTicketCo.GetRootAsSolarSchoolScratchTicketCo(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"SolarSchoolScratchTicketCoByRoundId"}#{p0RoundId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsSolarSchoolScratchTicketCo;
	}
}
