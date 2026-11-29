using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKurotatoLevelCharacterByCharacterIdAndLevelId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_kurotato.db";

	private const string FILE = "t.土豆兄弟_角色.xlsx";

	private const string TABLE = "KurotatoLevelCharacter";

	private const string COMMAND = "select BinData from `KurotatoLevelCharacter` where CharacterId=? And LevelId=?";

	private const string KEY_PREFIX = "KurotatoLevelCharacterByCharacterIdAndLevelId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKurotatoLevelCharacterByCharacterIdAndLevelId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_kurotato.db"),
			("文件", "t.土豆兄弟_角色.xlsx"),
			("表名", "KurotatoLevelCharacter"),
			("语句", "select BinData from `KurotatoLevelCharacter` where CharacterId=? And LevelId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_kurotato.db", "select BinData from `KurotatoLevelCharacter` where CharacterId=? And LevelId=?");
	}

	public static IReadOnlyList<KurotatoLevelCharacter>? GetConfigList(int p0CharacterId, int p1LevelId, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<KurotatoLevelCharacter> readOnlyList = (IReadOnlyList<KurotatoLevelCharacter>)ConfigCommon.GetConfig($"{"KurotatoLevelCharacterByCharacterIdAndLevelId"}#{p0CharacterId}#{p1LevelId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CharacterId", (object)p0CharacterId));
		((List<(string, object)>)(object)LogPair).Add(("LevelId", (object)p1LevelId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0CharacterId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1LevelId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<KurotatoLevelCharacter> list = new List<KurotatoLevelCharacter>();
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
			KurotatoLevelCharacter rootAsKurotatoLevelCharacter = KurotatoLevelCharacter.GetRootAsKurotatoLevelCharacter(new ByteBuffer(array));
			list.Add(rootAsKurotatoLevelCharacter);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"KurotatoLevelCharacterByCharacterIdAndLevelId"}#{p0CharacterId}#{p1LevelId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
