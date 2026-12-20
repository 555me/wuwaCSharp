using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGamepadCustomButtonAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_skillbutton.db";

	private const string FILE = "j.技能按钮.xlsx";

	private const string TABLE = "GamepadCustomButton";

	private const string COMMAND = "select BinData from `GamepadCustomButton`";

	private const string KEY_PREFIX = "GamepadCustomButtonAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGamepadCustomButtonAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_skillbutton.db"),
			("文件", "j.技能按钮.xlsx"),
			("表名", "GamepadCustomButton"),
			("语句", "select BinData from `GamepadCustomButton`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_skillbutton.db", "select BinData from `GamepadCustomButton`");
	}

	public static IReadOnlyList<GamepadCustomButton>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GamepadCustomButton> readOnlyList = (IReadOnlyList<GamepadCustomButton>)ConfigCommon.GetConfig("GamepadCustomButtonAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<GamepadCustomButton> list = new List<GamepadCustomButton>();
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
			GamepadCustomButton rootAsGamepadCustomButton = GamepadCustomButton.GetRootAsGamepadCustomButton(new ByteBuffer(array));
			list.Add(rootAsGamepadCustomButton);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("GamepadCustomButtonAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
