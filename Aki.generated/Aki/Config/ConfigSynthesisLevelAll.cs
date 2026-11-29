using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSynthesisLevelAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_compose.db";

	private const string FILE = "h.合成.xlsx";

	private const string TABLE = "SynthesisLevel";

	private const string COMMAND = "select BinData from `SynthesisLevel`";

	private const string KEY_PREFIX = "SynthesisLevelAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSynthesisLevelAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_compose.db"),
			("文件", "h.合成.xlsx"),
			("表名", "SynthesisLevel"),
			("语句", "select BinData from `SynthesisLevel`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_compose.db", "select BinData from `SynthesisLevel`");
	}

	public static IReadOnlyList<SynthesisLevel>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SynthesisLevel> readOnlyList = (IReadOnlyList<SynthesisLevel>)ConfigCommon.GetConfig("SynthesisLevelAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SynthesisLevel> list = new List<SynthesisLevel>();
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
			SynthesisLevel rootAsSynthesisLevel = SynthesisLevel.GetRootAsSynthesisLevel(new ByteBuffer(array));
			list.Add(rootAsSynthesisLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SynthesisLevelAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
