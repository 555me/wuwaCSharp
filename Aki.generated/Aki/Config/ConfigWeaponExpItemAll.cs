using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWeaponExpItemAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_weapon.db";

	private const string FILE = "w.武器基础配置.xlsx";

	private const string TABLE = "WeaponExpItem";

	private const string COMMAND = "select BinData from `WeaponExpItem`";

	private const string KEY_PREFIX = "WeaponExpItemAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWeaponExpItemAll()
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
			("表名", "WeaponExpItem"),
			("语句", "select BinData from `WeaponExpItem`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_weapon.db", "select BinData from `WeaponExpItem`");
	}

	public static IReadOnlyList<WeaponExpItem>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<WeaponExpItem> readOnlyList = (IReadOnlyList<WeaponExpItem>)ConfigCommon.GetConfig("WeaponExpItemAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<WeaponExpItem> list = new List<WeaponExpItem>();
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
			WeaponExpItem rootAsWeaponExpItem = WeaponExpItem.GetRootAsWeaponExpItem(new ByteBuffer(array));
			list.Add(rootAsWeaponExpItem);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("WeaponExpItemAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
