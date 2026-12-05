using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSkillAudioEventAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_skillaudioevent.db";

	private const string FILE = "y.音频_技能音频.xlsx";

	private const string TABLE = "SkillAudioEvent";

	private const string COMMAND = "select BinData from `SkillAudioEvent`";

	private const string KEY_PREFIX = "SkillAudioEventAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSkillAudioEventAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_skillaudioevent.db"),
			("文件", "y.音频_技能音频.xlsx"),
			("表名", "SkillAudioEvent"),
			("语句", "select BinData from `SkillAudioEvent`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_skillaudioevent.db", "select BinData from `SkillAudioEvent`");
	}

	public static IReadOnlyList<SkillAudioEvent>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SkillAudioEvent> readOnlyList = (IReadOnlyList<SkillAudioEvent>)ConfigCommon.GetConfig("SkillAudioEventAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SkillAudioEvent> list = new List<SkillAudioEvent>();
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
			SkillAudioEvent rootAsSkillAudioEvent = SkillAudioEvent.GetRootAsSkillAudioEvent(new ByteBuffer(array));
			list.Add(rootAsSkillAudioEvent);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SkillAudioEventAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
