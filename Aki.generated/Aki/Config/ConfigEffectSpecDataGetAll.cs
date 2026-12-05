using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEffectSpecDataGetAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_effectspec.db";

	private const string FILE = "UniverseEditor/EffectSpec.csv";

	private const string TABLE = "EffectSpecData";

	private const string COMMAND = "select BinData from `EffectSpecData`";

	private const string KEY_PREFIX = "EffectSpecDataGetAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEffectSpecDataGetAll()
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
			("语句", "select BinData from `EffectSpecData`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_effectspec.db", "select BinData from `EffectSpecData`");
	}

	public static IReadOnlyList<EffectSpecData>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EffectSpecData> readOnlyList = (IReadOnlyList<EffectSpecData>)ConfigCommon.GetConfig("EffectSpecDataGetAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<EffectSpecData> list = new List<EffectSpecData>();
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
			EffectSpecData rootAsEffectSpecData = EffectSpecData.GetRootAsEffectSpecData(new ByteBuffer(array));
			list.Add(rootAsEffectSpecData);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("EffectSpecDataGetAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
