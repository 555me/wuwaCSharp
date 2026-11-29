using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMonsterDisplayById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_monsterdisplay.db";

	private const string FILE = "k.可视化编辑/c.Csv/g.怪物展示面板/*.csv*";

	private const string TABLE = "MonsterDisplay";

	private const string COMMAND = "select BinData from `MonsterDisplay` where Id=?";

	private const string KEY_PREFIX = "MonsterDisplayById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMonsterDisplayById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_monsterdisplay.db"),
			("文件", "k.可视化编辑/c.Csv/g.怪物展示面板/*.csv*"),
			("表名", "MonsterDisplay"),
			("语句", "select BinData from `MonsterDisplay` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_monsterdisplay.db", "select BinData from `MonsterDisplay` where Id=?");
	}

	public static MonsterDisplay? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MonsterDisplayById"}#{p0Id}");
			if (configBuffer != null)
			{
				return MonsterDisplay.GetRootAsMonsterDisplay(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		MonsterDisplay rootAsMonsterDisplay = MonsterDisplay.GetRootAsMonsterDisplay(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MonsterDisplayById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMonsterDisplay;
	}
}
