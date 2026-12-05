using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFloroRanchAudioByCharacterType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_flororanch.db";

	private const string FILE = "f.弗洛洛牧场.xlsx";

	private const string TABLE = "FloroRanchAudio";

	private const string COMMAND = "select BinData from `FloroRanchAudio` where CharacterType=?";

	private const string KEY_PREFIX = "FloroRanchAudioByCharacterType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFloroRanchAudioByCharacterType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_flororanch.db"),
			("文件", "f.弗洛洛牧场.xlsx"),
			("表名", "FloroRanchAudio"),
			("语句", "select BinData from `FloroRanchAudio` where CharacterType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_flororanch.db", "select BinData from `FloroRanchAudio` where CharacterType=?");
	}

	public static IReadOnlyList<FloroRanchAudio>? GetConfigList(int p0CharacterType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FloroRanchAudio> readOnlyList = (IReadOnlyList<FloroRanchAudio>)ConfigCommon.GetConfig($"{"FloroRanchAudioByCharacterType"}#{p0CharacterType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CharacterType", (object)p0CharacterType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0CharacterType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<FloroRanchAudio> list = new List<FloroRanchAudio>();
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
			FloroRanchAudio rootAsFloroRanchAudio = FloroRanchAudio.GetRootAsFloroRanchAudio(new ByteBuffer(array));
			list.Add(rootAsFloroRanchAudio);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"FloroRanchAudioByCharacterType"}#{p0CharacterType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
