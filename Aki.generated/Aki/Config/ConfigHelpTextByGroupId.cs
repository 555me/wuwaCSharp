using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHelpTextByGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_help.db";

	private const string FILE = "b.帮助.xlsx";

	private const string TABLE = "HelpText";

	private const string COMMAND = "select BinData from `HelpText` where GroupId=? Order By Id";

	private const string KEY_PREFIX = "HelpTextByGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHelpTextByGroupId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_help.db"),
			("文件", "b.帮助.xlsx"),
			("表名", "HelpText"),
			("语句", "select BinData from `HelpText` where GroupId=? Order By Id")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_help.db", "select BinData from `HelpText` where GroupId=? Order By Id");
	}

	public static IReadOnlyList<HelpText>? GetConfigList(int p0GroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<HelpText> readOnlyList = (IReadOnlyList<HelpText>)ConfigCommon.GetConfig($"{"HelpTextByGroupId"}#{p0GroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GroupId", (object)p0GroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<HelpText> list = new List<HelpText>();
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
			HelpText rootAsHelpText = HelpText.GetRootAsHelpText(new ByteBuffer(array));
			list.Add(rootAsHelpText);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"HelpTextByGroupId"}#{p0GroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
