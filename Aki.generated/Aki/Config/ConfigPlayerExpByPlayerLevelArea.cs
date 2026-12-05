using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPlayerExpByPlayerLevelArea : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_player_exp.db";

	private const string FILE = "j.经验.xlsx";

	private const string TABLE = "PlayerExp";

	private const string COMMAND = "select BinData from `PlayerExp` where PlayerLevel >= ? AND PlayerLevel < ?";

	private const string KEY_PREFIX = "PlayerExpByPlayerLevelArea";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPlayerExpByPlayerLevelArea()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_player_exp.db"),
			("文件", "j.经验.xlsx"),
			("表名", "PlayerExp"),
			("语句", "select BinData from `PlayerExp` where PlayerLevel >= ? AND PlayerLevel < ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_player_exp.db", "select BinData from `PlayerExp` where PlayerLevel >= ? AND PlayerLevel < ?");
	}

	public static IReadOnlyList<PlayerExp>? GetConfigList(int p0PlayerLevel, int p1PlayerLevel, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PlayerExp> readOnlyList = (IReadOnlyList<PlayerExp>)ConfigCommon.GetConfig($"{"PlayerExpByPlayerLevelArea"}#{p0PlayerLevel}#{p1PlayerLevel}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PlayerLevel", (object)p0PlayerLevel));
		((List<(string, object)>)(object)LogPair).Add(("PlayerLevel", (object)p1PlayerLevel));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PlayerLevel, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1PlayerLevel, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<PlayerExp> list = new List<PlayerExp>();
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
			PlayerExp rootAsPlayerExp = PlayerExp.GetRootAsPlayerExp(new ByteBuffer(array));
			list.Add(rootAsPlayerExp);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"PlayerExpByPlayerLevelArea"}#{p0PlayerLevel}#{p1PlayerLevel}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
