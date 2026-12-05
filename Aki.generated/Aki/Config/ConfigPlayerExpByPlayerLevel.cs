using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPlayerExpByPlayerLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_player_exp.db";

	private const string FILE = "j.经验.xlsx";

	private const string TABLE = "PlayerExp";

	private const string COMMAND = "select BinData from `PlayerExp` where PlayerLevel=?";

	private const string KEY_PREFIX = "PlayerExpByPlayerLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPlayerExpByPlayerLevel()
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
			("语句", "select BinData from `PlayerExp` where PlayerLevel=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_player_exp.db", "select BinData from `PlayerExp` where PlayerLevel=?");
	}

	public static PlayerExp? GetConfig(int p0PlayerLevel, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"PlayerExpByPlayerLevel"}#{p0PlayerLevel}");
			if (configBuffer != null)
			{
				return PlayerExp.GetRootAsPlayerExp(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PlayerLevel", (object)p0PlayerLevel));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PlayerLevel, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PlayerExp rootAsPlayerExp = PlayerExp.GetRootAsPlayerExp(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"PlayerExpByPlayerLevel"}#{p0PlayerLevel}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPlayerExp;
	}
}
