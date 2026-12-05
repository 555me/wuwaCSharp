using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKeySettingByTypeIdAndInputControllerTypeExclusive : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_menu.db";

	private const string FILE = "s.设置系统.xlsx";

	private const string TABLE = "KeySetting";

	private const string COMMAND = "select BinData from `KeySetting` where TypeId=? AND InputControllerType=? AND ExclusiveType = ?";

	private const string KEY_PREFIX = "KeySettingByTypeIdAndInputControllerTypeExclusive";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKeySettingByTypeIdAndInputControllerTypeExclusive()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_menu.db"),
			("文件", "s.设置系统.xlsx"),
			("表名", "KeySetting"),
			("语句", "select BinData from `KeySetting` where TypeId=? AND InputControllerType=? AND ExclusiveType = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_menu.db", "select BinData from `KeySetting` where TypeId=? AND InputControllerType=? AND ExclusiveType = ?");
	}

	public static IReadOnlyList<KeySetting>? GetConfigList(int p0TypeId, int p1InputControllerType, int p2ExclusiveType, bool useCache = true)
	{
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<KeySetting> readOnlyList = (IReadOnlyList<KeySetting>)ConfigCommon.GetConfig($"{"KeySettingByTypeIdAndInputControllerTypeExclusive"}#{p0TypeId}#{p1InputControllerType}#{p2ExclusiveType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TypeId", (object)p0TypeId));
		((List<(string, object)>)(object)LogPair).Add(("InputControllerType", (object)p1InputControllerType));
		((List<(string, object)>)(object)LogPair).Add(("ExclusiveType", (object)p2ExclusiveType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TypeId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1InputControllerType, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 3, p2ExclusiveType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<KeySetting> list = new List<KeySetting>();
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
			KeySetting rootAsKeySetting = KeySetting.GetRootAsKeySetting(new ByteBuffer(array));
			list.Add(rootAsKeySetting);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"KeySettingByTypeIdAndInputControllerTypeExclusive"}#{p0TypeId}#{p1InputControllerType}#{p2ExclusiveType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
