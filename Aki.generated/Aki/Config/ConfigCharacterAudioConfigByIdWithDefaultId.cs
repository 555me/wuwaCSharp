using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCharacterAudioConfigByIdWithDefaultId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_entity_audio.db";

	private const string FILE = "y.音频组件配置.xlsx";

	private const string TABLE = "CharacterAudioConfig";

	private const string COMMAND = "select BinData from `CharacterAudioConfig` where id = ? AND (SELECT count(0) from `CharacterAudioConfig` WHERE id = ?) <= 0 OR id = ? AND (SELECT count(0) from `CharacterAudioConfig` WHERE id = ?) >0;";

	private const string KEY_PREFIX = "CharacterAudioConfigByIdWithDefaultId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCharacterAudioConfigByIdWithDefaultId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_entity_audio.db"),
			("文件", "y.音频组件配置.xlsx"),
			("表名", "CharacterAudioConfig"),
			("语句", "select BinData from `CharacterAudioConfig` where id = ? AND (SELECT count(0) from `CharacterAudioConfig` WHERE id = ?) <= 0 OR id = ? AND (SELECT count(0) from `CharacterAudioConfig` WHERE id = ?) >0;")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_entity_audio.db", "select BinData from `CharacterAudioConfig` where id = ? AND (SELECT count(0) from `CharacterAudioConfig` WHERE id = ?) <= 0 OR id = ? AND (SELECT count(0) from `CharacterAudioConfig` WHERE id = ?) >0;");
	}

	public static CharacterAudioConfig? GetConfig(int p0Id, int p1Id, int p2Id, int p3Id, bool useCache = true)
	{
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"CharacterAudioConfigByIdWithDefaultId"}#{p0Id}#{p1Id}#{p2Id}#{p3Id}");
			if (configBuffer != null)
			{
				return CharacterAudioConfig.GetRootAsCharacterAudioConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p1Id));
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p2Id));
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p3Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Id, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 3, p2Id, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 4, p3Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		CharacterAudioConfig rootAsCharacterAudioConfig = CharacterAudioConfig.GetRootAsCharacterAudioConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"CharacterAudioConfigByIdWithDefaultId"}#{p0Id}#{p1Id}#{p2Id}#{p3Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsCharacterAudioConfig;
	}
}
