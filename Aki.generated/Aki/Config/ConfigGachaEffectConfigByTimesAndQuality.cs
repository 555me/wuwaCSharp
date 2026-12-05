using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGachaEffectConfigByTimesAndQuality : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_gacha.db";

	private const string FILE = "c.抽卡.xlsx";

	private const string TABLE = "GachaEffectConfig";

	private const string COMMAND = "select BinData from `GachaEffectConfig` where Times=? AND Quality=?";

	private const string KEY_PREFIX = "GachaEffectConfigByTimesAndQuality";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGachaEffectConfigByTimesAndQuality()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_gacha.db"),
			("文件", "c.抽卡.xlsx"),
			("表名", "GachaEffectConfig"),
			("语句", "select BinData from `GachaEffectConfig` where Times=? AND Quality=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_gacha.db", "select BinData from `GachaEffectConfig` where Times=? AND Quality=?");
	}

	public static GachaEffectConfig? GetConfig(int p0Times, int p1Quality, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"GachaEffectConfigByTimesAndQuality"}#{p0Times}#{p1Quality}");
			if (configBuffer != null)
			{
				return GachaEffectConfig.GetRootAsGachaEffectConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Times", (object)p0Times));
		((List<(string, object)>)(object)LogPair).Add(("Quality", (object)p1Quality));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Times, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Quality, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		GachaEffectConfig rootAsGachaEffectConfig = GachaEffectConfig.GetRootAsGachaEffectConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"GachaEffectConfigByTimesAndQuality"}#{p0Times}#{p1Quality}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGachaEffectConfig;
	}
}
