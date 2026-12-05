using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHonamiStoryWeaponSuitByWeaponPluginType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_honamistory.db";

	private const string FILE = "s.穗波奇妙物语装备栏.xlsx";

	private const string TABLE = "HonamiStoryWeaponSuit";

	private const string COMMAND = "select BinData from `HonamiStoryWeaponSuit` where WeaponPluginType=?";

	private const string KEY_PREFIX = "HonamiStoryWeaponSuitByWeaponPluginType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHonamiStoryWeaponSuitByWeaponPluginType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_honamistory.db"),
			("文件", "s.穗波奇妙物语装备栏.xlsx"),
			("表名", "HonamiStoryWeaponSuit"),
			("语句", "select BinData from `HonamiStoryWeaponSuit` where WeaponPluginType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_honamistory.db", "select BinData from `HonamiStoryWeaponSuit` where WeaponPluginType=?");
	}

	public static IReadOnlyList<HonamiStoryWeaponSuit>? GetConfigList(int p0WeaponPluginType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<HonamiStoryWeaponSuit> readOnlyList = (IReadOnlyList<HonamiStoryWeaponSuit>)ConfigCommon.GetConfig($"{"HonamiStoryWeaponSuitByWeaponPluginType"}#{p0WeaponPluginType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("WeaponPluginType", (object)p0WeaponPluginType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0WeaponPluginType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<HonamiStoryWeaponSuit> list = new List<HonamiStoryWeaponSuit>();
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
			HonamiStoryWeaponSuit rootAsHonamiStoryWeaponSuit = HonamiStoryWeaponSuit.GetRootAsHonamiStoryWeaponSuit(new ByteBuffer(array));
			list.Add(rootAsHonamiStoryWeaponSuit);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"HonamiStoryWeaponSuitByWeaponPluginType"}#{p0WeaponPluginType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
