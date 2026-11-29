using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDollGrabMachineHelpInfoAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dollgrabmachinehelpinfo.db";

	private const string FILE = "w.娃娃机帮助文档.xlsx";

	private const string TABLE = "DollGrabMachineHelpInfo";

	private const string COMMAND = "select BinData from `DollGrabMachineHelpInfo`";

	private const string KEY_PREFIX = "DollGrabMachineHelpInfoAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDollGrabMachineHelpInfoAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dollgrabmachinehelpinfo.db"),
			("文件", "w.娃娃机帮助文档.xlsx"),
			("表名", "DollGrabMachineHelpInfo"),
			("语句", "select BinData from `DollGrabMachineHelpInfo`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dollgrabmachinehelpinfo.db", "select BinData from `DollGrabMachineHelpInfo`");
	}

	public static IReadOnlyList<DollGrabMachineHelpInfo>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DollGrabMachineHelpInfo> readOnlyList = (IReadOnlyList<DollGrabMachineHelpInfo>)ConfigCommon.GetConfig("DollGrabMachineHelpInfoAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DollGrabMachineHelpInfo> list = new List<DollGrabMachineHelpInfo>();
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
			DollGrabMachineHelpInfo rootAsDollGrabMachineHelpInfo = DollGrabMachineHelpInfo.GetRootAsDollGrabMachineHelpInfo(new ByteBuffer(array));
			list.Add(rootAsDollGrabMachineHelpInfo);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DollGrabMachineHelpInfoAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
