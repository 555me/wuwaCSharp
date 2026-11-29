using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWeaponBreachByBreachIdAndLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_weapon.db";

	private const string FILE = "w.武器基础配置.xlsx";

	private const string TABLE = "WeaponBreach";

	private const string COMMAND = "select BinData from `WeaponBreach` where BreachId = ? AND Level = ?";

	private const string KEY_PREFIX = "WeaponBreachByBreachIdAndLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWeaponBreachByBreachIdAndLevel()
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
			("表名", "WeaponBreach"),
			("语句", "select BinData from `WeaponBreach` where BreachId = ? AND Level = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_weapon.db", "select BinData from `WeaponBreach` where BreachId = ? AND Level = ?");
	}

	public static WeaponBreach? GetConfig(int p0BreachId, int p1Level, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"WeaponBreachByBreachIdAndLevel"}#{p0BreachId}#{p1Level}");
			if (configBuffer != null)
			{
				return WeaponBreach.GetRootAsWeaponBreach(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BreachId", (object)p0BreachId));
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p1Level));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BreachId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Level, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		WeaponBreach rootAsWeaponBreach = WeaponBreach.GetRootAsWeaponBreach(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"WeaponBreachByBreachIdAndLevel"}#{p0BreachId}#{p1Level}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsWeaponBreach;
	}
}
