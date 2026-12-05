using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSilentAreaDetectionAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_adventure_detect.db";

	private const string FILE = "k.开拓探测.xlsx";

	private const string TABLE = "SilentAreaDetection";

	private const string COMMAND = "select BinData from `SilentAreaDetection`";

	private const string KEY_PREFIX = "SilentAreaDetectionAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSilentAreaDetectionAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_adventure_detect.db"),
			("文件", "k.开拓探测.xlsx"),
			("表名", "SilentAreaDetection"),
			("语句", "select BinData from `SilentAreaDetection`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_adventure_detect.db", "select BinData from `SilentAreaDetection`");
	}

	public static IReadOnlyList<SilentAreaDetection>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SilentAreaDetection> readOnlyList = (IReadOnlyList<SilentAreaDetection>)ConfigCommon.GetConfig("SilentAreaDetectionAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SilentAreaDetection> list = new List<SilentAreaDetection>();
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
			SilentAreaDetection rootAsSilentAreaDetection = SilentAreaDetection.GetRootAsSilentAreaDetection(new ByteBuffer(array));
			list.Add(rootAsSilentAreaDetection);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SilentAreaDetectionAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
