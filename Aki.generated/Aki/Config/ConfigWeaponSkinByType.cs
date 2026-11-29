using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWeaponSkinByType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_weapon.db";

	private const string FILE = "w.武器基础配置.xlsx";

	private const string TABLE = "WeaponSkin";

	private const string COMMAND = "select BinData from `WeaponSkin` where WeaponSkinType = ?";

	private const string KEY_PREFIX = "WeaponSkinByType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWeaponSkinByType()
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
			("表名", "WeaponSkin"),
			("语句", "select BinData from `WeaponSkin` where WeaponSkinType = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_weapon.db", "select BinData from `WeaponSkin` where WeaponSkinType = ?");
	}

	public static IReadOnlyList<WeaponSkin>? GetConfigList(int p0WeaponSkinType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<WeaponSkin> readOnlyList = (IReadOnlyList<WeaponSkin>)ConfigCommon.GetConfig($"{"WeaponSkinByType"}#{p0WeaponSkinType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("WeaponSkinType", (object)p0WeaponSkinType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0WeaponSkinType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<WeaponSkin> list = new List<WeaponSkin>();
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
			WeaponSkin rootAsWeaponSkin = WeaponSkin.GetRootAsWeaponSkin(new ByteBuffer(array));
			list.Add(rootAsWeaponSkin);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"WeaponSkinByType"}#{p0WeaponSkinType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
