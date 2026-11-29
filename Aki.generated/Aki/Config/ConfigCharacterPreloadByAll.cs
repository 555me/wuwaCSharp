using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCharacterPreloadByAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_character_preload.db";

	private const string FILE = "Preload/CharacterPreload.csv";

	private const string TABLE = "CharacterPreload";

	private const string COMMAND = "select BinData from `CharacterPreload`";

	private const string KEY_PREFIX = "CharacterPreloadByAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCharacterPreloadByAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_character_preload.db"),
			("文件", "Preload/CharacterPreload.csv"),
			("表名", "CharacterPreload"),
			("语句", "select BinData from `CharacterPreload`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_character_preload.db", "select BinData from `CharacterPreload`");
	}

	public static IReadOnlyList<CharacterPreload>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CharacterPreload> readOnlyList = (IReadOnlyList<CharacterPreload>)ConfigCommon.GetConfig("CharacterPreloadByAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<CharacterPreload> list = new List<CharacterPreload>();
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
			CharacterPreload rootAsCharacterPreload = CharacterPreload.GetRootAsCharacterPreload(new ByteBuffer(array));
			list.Add(rootAsCharacterPreload);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("CharacterPreloadByAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
