using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSpeakerAfterChangeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phonemsg.db";

	private const string FILE = "s.手机系统.xlsx";

	private const string TABLE = "SpeakerAfterChange";

	private const string COMMAND = "select BinData from `SpeakerAfterChange`";

	private const string KEY_PREFIX = "SpeakerAfterChangeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSpeakerAfterChangeAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_phonemsg.db"),
			("文件", "s.手机系统.xlsx"),
			("表名", "SpeakerAfterChange"),
			("语句", "select BinData from `SpeakerAfterChange`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phonemsg.db", "select BinData from `SpeakerAfterChange`");
	}

	public static IReadOnlyList<SpeakerAfterChange>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SpeakerAfterChange> readOnlyList = (IReadOnlyList<SpeakerAfterChange>)ConfigCommon.GetConfig("SpeakerAfterChangeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SpeakerAfterChange> list = new List<SpeakerAfterChange>();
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
			SpeakerAfterChange rootAsSpeakerAfterChange = SpeakerAfterChange.GetRootAsSpeakerAfterChange(new ByteBuffer(array));
			list.Add(rootAsSpeakerAfterChange);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SpeakerAfterChangeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
