using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSkillButtonIndexByRoleType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_skillbutton.db";

	private const string FILE = "j.技能按钮.xlsx";

	private const string TABLE = "SkillButtonIndex";

	private const string COMMAND = "select BinData from `SkillButtonIndex` where RoleType=?";

	private const string KEY_PREFIX = "SkillButtonIndexByRoleType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSkillButtonIndexByRoleType()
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
			("表名", "SkillButtonIndex"),
			("语句", "select BinData from `SkillButtonIndex` where RoleType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_skillbutton.db", "select BinData from `SkillButtonIndex` where RoleType=?");
	}

	public static IReadOnlyList<SkillButtonIndex>? GetConfigList(int p0RoleType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SkillButtonIndex> readOnlyList = (IReadOnlyList<SkillButtonIndex>)ConfigCommon.GetConfig($"{"SkillButtonIndexByRoleType"}#{p0RoleType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleType", (object)p0RoleType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SkillButtonIndex> list = new List<SkillButtonIndex>();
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
			SkillButtonIndex rootAsSkillButtonIndex = SkillButtonIndex.GetRootAsSkillButtonIndex(new ByteBuffer(array));
			list.Add(rootAsSkillButtonIndex);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SkillButtonIndexByRoleType"}#{p0RoleType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
