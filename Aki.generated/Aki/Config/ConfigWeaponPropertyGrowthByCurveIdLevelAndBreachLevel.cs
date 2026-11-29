using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWeaponPropertyGrowthByCurveIdLevelAndBreachLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_property.db";

	private const string FILE = "s.属性.xlsx";

	private const string TABLE = "WeaponPropertyGrowth";

	private const string COMMAND = "select BinData from `WeaponPropertyGrowth` where CurveId = ? AND Level = ? AND BreachLevel = ?";

	private const string KEY_PREFIX = "WeaponPropertyGrowthByCurveIdLevelAndBreachLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWeaponPropertyGrowthByCurveIdLevelAndBreachLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_property.db"),
			("文件", "s.属性.xlsx"),
			("表名", "WeaponPropertyGrowth"),
			("语句", "select BinData from `WeaponPropertyGrowth` where CurveId = ? AND Level = ? AND BreachLevel = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_property.db", "select BinData from `WeaponPropertyGrowth` where CurveId = ? AND Level = ? AND BreachLevel = ?");
	}

	public static WeaponPropertyGrowth? GetConfig(int p0CurveId, int p1Level, int p2BreachLevel, bool useCache = true)
	{
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"WeaponPropertyGrowthByCurveIdLevelAndBreachLevel"}#{p0CurveId}#{p1Level}#{p2BreachLevel}");
			if (configBuffer != null)
			{
				return WeaponPropertyGrowth.GetRootAsWeaponPropertyGrowth(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CurveId", (object)p0CurveId));
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p1Level));
		((List<(string, object)>)(object)LogPair).Add(("BreachLevel", (object)p2BreachLevel));
		if (!ConfigCommon.BindInt(HandleId, 1, p0CurveId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Level, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 3, p2BreachLevel, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		WeaponPropertyGrowth rootAsWeaponPropertyGrowth = WeaponPropertyGrowth.GetRootAsWeaponPropertyGrowth(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"WeaponPropertyGrowthByCurveIdLevelAndBreachLevel"}#{p0CurveId}#{p1Level}#{p2BreachLevel}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsWeaponPropertyGrowth;
	}
}
