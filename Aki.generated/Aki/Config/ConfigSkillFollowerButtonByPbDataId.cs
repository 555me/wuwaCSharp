using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSkillFollowerButtonByPbDataId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_skillbutton.db";

	private const string FILE = "j.技能按钮.xlsx";

	private const string TABLE = "SkillFollowerButton";

	private const string COMMAND = "select BinData from `SkillFollowerButton` where PbDataId=?";

	private const string KEY_PREFIX = "SkillFollowerButtonByPbDataId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSkillFollowerButtonByPbDataId()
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
			("表名", "SkillFollowerButton"),
			("语句", "select BinData from `SkillFollowerButton` where PbDataId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_skillbutton.db", "select BinData from `SkillFollowerButton` where PbDataId=?");
	}

	public static IReadOnlyList<SkillFollowerButton>? GetConfigList(int p0PbDataId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SkillFollowerButton> readOnlyList = (IReadOnlyList<SkillFollowerButton>)ConfigCommon.GetConfig($"{"SkillFollowerButtonByPbDataId"}#{p0PbDataId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PbDataId", (object)p0PbDataId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PbDataId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SkillFollowerButton> list = new List<SkillFollowerButton>();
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
			SkillFollowerButton rootAsSkillFollowerButton = SkillFollowerButton.GetRootAsSkillFollowerButton(new ByteBuffer(array));
			list.Add(rootAsSkillFollowerButton);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SkillFollowerButtonByPbDataId"}#{p0PbDataId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
