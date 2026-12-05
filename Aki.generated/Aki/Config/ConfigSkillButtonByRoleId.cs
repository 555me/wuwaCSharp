using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSkillButtonByRoleId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_skillbutton.db";

	private const string FILE = "j.技能按钮.xlsx";

	private const string TABLE = "SkillButton";

	private const string COMMAND = "select BinData from `SkillButton` where RoleId=?";

	private const string KEY_PREFIX = "SkillButtonByRoleId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSkillButtonByRoleId()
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
			("表名", "SkillButton"),
			("语句", "select BinData from `SkillButton` where RoleId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_skillbutton.db", "select BinData from `SkillButton` where RoleId=?");
	}

	public static IReadOnlyList<SkillButton>? GetConfigList(int p0RoleId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SkillButton> readOnlyList = (IReadOnlyList<SkillButton>)ConfigCommon.GetConfig($"{"SkillButtonByRoleId"}#{p0RoleId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleId", (object)p0RoleId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SkillButton> list = new List<SkillButton>();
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
			SkillButton rootAsSkillButton = SkillButton.GetRootAsSkillButton(new ByteBuffer(array));
			list.Add(rootAsSkillButton);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SkillButtonByRoleId"}#{p0RoleId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
