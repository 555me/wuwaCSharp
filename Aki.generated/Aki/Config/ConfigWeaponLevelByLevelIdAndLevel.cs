using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWeaponLevelByLevelIdAndLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_weapon.db";

	private const string FILE = "w.武器基础配置.xlsx";

	private const string TABLE = "WeaponLevel";

	private const string COMMAND = "select BinData from `WeaponLevel` where LevelId = ? AND Level =?";

	private const string KEY_PREFIX = "WeaponLevelByLevelIdAndLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWeaponLevelByLevelIdAndLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_weapon.db"),
			("文件", "w.武器基础配置.xlsx"),
			("表名", "WeaponLevel"),
			("语句", "select BinData from `WeaponLevel` where LevelId = ? AND Level =?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_weapon.db", "select BinData from `WeaponLevel` where LevelId = ? AND Level =?");
	}

	public static WeaponLevel? GetConfig(int p0LevelId, int p1Level, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"WeaponLevelByLevelIdAndLevel"}#{p0LevelId}#{p1Level}");
			if (configBuffer != null)
			{
				return WeaponLevel.GetRootAsWeaponLevel(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("LevelId", (object)p0LevelId));
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p1Level));
		if (!ConfigCommon.BindInt(HandleId, 1, p0LevelId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Level, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		WeaponLevel rootAsWeaponLevel = WeaponLevel.GetRootAsWeaponLevel(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"WeaponLevelByLevelIdAndLevel"}#{p0LevelId}#{p1Level}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsWeaponLevel;
	}
}
