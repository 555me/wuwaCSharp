using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEffectSpecDataById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_effectspec.db";

	private const string FILE = "UniverseEditor/EffectSpec.csv";

	private const string TABLE = "EffectSpecData";

	private const string COMMAND = "select BinData from `EffectSpecData` where Id=?";

	private const string KEY_PREFIX = "EffectSpecDataById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEffectSpecDataById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_effectspec.db"),
			("文件", "UniverseEditor/EffectSpec.csv"),
			("表名", "EffectSpecData"),
			("语句", "select BinData from `EffectSpecData` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_effectspec.db", "select BinData from `EffectSpecData` where Id=?");
	}

	public static EffectSpecData? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"EffectSpecDataById"}#{p0Id}");
			if (configBuffer != null)
			{
				return EffectSpecData.GetRootAsEffectSpecData(configBuffer);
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
		EffectSpecData rootAsEffectSpecData = EffectSpecData.GetRootAsEffectSpecData(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"EffectSpecDataById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsEffectSpecData;
	}
}
