using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaGiftQualityByQualityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motorskin.db";

	private const string FILE = "m.礼包外显表.xlsx";

	private const string TABLE = "MechaGiftQuality";

	private const string COMMAND = "select BinData from `MechaGiftQuality` where QualityId=?";

	private const string KEY_PREFIX = "MechaGiftQualityByQualityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaGiftQualityByQualityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_motorskin.db"),
			("文件", "m.礼包外显表.xlsx"),
			("表名", "MechaGiftQuality"),
			("语句", "select BinData from `MechaGiftQuality` where QualityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motorskin.db", "select BinData from `MechaGiftQuality` where QualityId=?");
	}

	public static MechaGiftQuality? GetConfig(int p0QualityId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MechaGiftQualityByQualityId"}#{p0QualityId}");
			if (configBuffer != null)
			{
				return MechaGiftQuality.GetRootAsMechaGiftQuality(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("QualityId", (object)p0QualityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0QualityId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		MechaGiftQuality rootAsMechaGiftQuality = MechaGiftQuality.GetRootAsMechaGiftQuality(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MechaGiftQualityByQualityId"}#{p0QualityId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMechaGiftQuality;
	}
}
