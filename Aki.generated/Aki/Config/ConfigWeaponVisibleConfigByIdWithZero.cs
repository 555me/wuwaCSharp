using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWeaponVisibleConfigByIdWithZero : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_weapon_visible.db";

	private const string FILE = "w.武器显示配置.xlsx";

	private const string TABLE = "WeaponVisibleConfig";

	private const string COMMAND = "select BinData from `WeaponVisibleConfig` where id=0 AND (SELECT count(0) from `WeaponVisibleConfig` WHERE id = ?) <= 0 OR id = ? AND (SELECT count(0) from `WeaponVisibleConfig` WHERE id = ?) >0;";

	private const string KEY_PREFIX = "WeaponVisibleConfigByIdWithZero";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWeaponVisibleConfigByIdWithZero()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_weapon_visible.db"),
			("文件", "w.武器显示配置.xlsx"),
			("表名", "WeaponVisibleConfig"),
			("语句", "select BinData from `WeaponVisibleConfig` where id=0 AND (SELECT count(0) from `WeaponVisibleConfig` WHERE id = ?) <= 0 OR id = ? AND (SELECT count(0) from `WeaponVisibleConfig` WHERE id = ?) >0;")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_weapon_visible.db", "select BinData from `WeaponVisibleConfig` where id=0 AND (SELECT count(0) from `WeaponVisibleConfig` WHERE id = ?) <= 0 OR id = ? AND (SELECT count(0) from `WeaponVisibleConfig` WHERE id = ?) >0;");
	}

	public static WeaponVisibleConfig? GetConfig(int p0Id, int p1Id, int p2Id, bool useCache = true)
	{
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"WeaponVisibleConfigByIdWithZero"}#{p0Id}#{p1Id}#{p2Id}");
			if (configBuffer != null)
			{
				return WeaponVisibleConfig.GetRootAsWeaponVisibleConfig(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p1Id));
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p2Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Id, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 3, p2Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		WeaponVisibleConfig rootAsWeaponVisibleConfig = WeaponVisibleConfig.GetRootAsWeaponVisibleConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"WeaponVisibleConfigByIdWithZero"}#{p0Id}#{p1Id}#{p2Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsWeaponVisibleConfig;
	}
}
