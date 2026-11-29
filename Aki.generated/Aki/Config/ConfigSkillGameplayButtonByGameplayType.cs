using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSkillGameplayButtonByGameplayType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_skillbutton.db";

	private const string FILE = "j.技能按钮.xlsx";

	private const string TABLE = "SkillGameplayButton";

	private const string COMMAND = "select BinData from `SkillGameplayButton` where GameplayType=?";

	private const string KEY_PREFIX = "SkillGameplayButtonByGameplayType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSkillGameplayButtonByGameplayType()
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
			("表名", "SkillGameplayButton"),
			("语句", "select BinData from `SkillGameplayButton` where GameplayType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_skillbutton.db", "select BinData from `SkillGameplayButton` where GameplayType=?");
	}

	public static IReadOnlyList<SkillGameplayButton>? GetConfigList(int p0GameplayType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SkillGameplayButton> readOnlyList = (IReadOnlyList<SkillGameplayButton>)ConfigCommon.GetConfig($"{"SkillGameplayButtonByGameplayType"}#{p0GameplayType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GameplayType", (object)p0GameplayType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GameplayType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SkillGameplayButton> list = new List<SkillGameplayButton>();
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
			SkillGameplayButton rootAsSkillGameplayButton = SkillGameplayButton.GetRootAsSkillGameplayButton(new ByteBuffer(array));
			list.Add(rootAsSkillGameplayButton);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SkillGameplayButtonByGameplayType"}#{p0GameplayType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
