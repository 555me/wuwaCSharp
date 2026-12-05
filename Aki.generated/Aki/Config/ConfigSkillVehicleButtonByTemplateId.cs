using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSkillVehicleButtonByTemplateId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_skillbutton.db";

	private const string FILE = "j.技能按钮.xlsx";

	private const string TABLE = "SkillVehicleButton";

	private const string COMMAND = "select BinData from `SkillVehicleButton` where TemplateId=?";

	private const string KEY_PREFIX = "SkillVehicleButtonByTemplateId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSkillVehicleButtonByTemplateId()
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
			("表名", "SkillVehicleButton"),
			("语句", "select BinData from `SkillVehicleButton` where TemplateId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_skillbutton.db", "select BinData from `SkillVehicleButton` where TemplateId=?");
	}

	public static IReadOnlyList<SkillVehicleButton>? GetConfigList(int p0TemplateId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SkillVehicleButton> readOnlyList = (IReadOnlyList<SkillVehicleButton>)ConfigCommon.GetConfig($"{"SkillVehicleButtonByTemplateId"}#{p0TemplateId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TemplateId", (object)p0TemplateId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TemplateId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SkillVehicleButton> list = new List<SkillVehicleButton>();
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
			SkillVehicleButton rootAsSkillVehicleButton = SkillVehicleButton.GetRootAsSkillVehicleButton(new ByteBuffer(array));
			list.Add(rootAsSkillVehicleButton);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SkillVehicleButtonByTemplateId"}#{p0TemplateId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
