using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTransBuffGroupByGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_transbuffgroup.db";

	private const string FILE = "z.转化Buff组.xlsx";

	private const string TABLE = "TransBuffGroup";

	private const string COMMAND = "select BinData from `TransBuffGroup` where GroupId=?";

	private const string KEY_PREFIX = "TransBuffGroupByGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTransBuffGroupByGroupId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_transbuffgroup.db"),
			("文件", "z.转化Buff组.xlsx"),
			("表名", "TransBuffGroup"),
			("语句", "select BinData from `TransBuffGroup` where GroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_transbuffgroup.db", "select BinData from `TransBuffGroup` where GroupId=?");
	}

	public static IReadOnlyList<TransBuffGroup>? GetConfigList(int p0GroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TransBuffGroup> readOnlyList = (IReadOnlyList<TransBuffGroup>)ConfigCommon.GetConfig($"{"TransBuffGroupByGroupId"}#{p0GroupId}");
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
		List<TransBuffGroup> list = new List<TransBuffGroup>();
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
			TransBuffGroup rootAsTransBuffGroup = TransBuffGroup.GetRootAsTransBuffGroup(new ByteBuffer(array));
			list.Add(rootAsTransBuffGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"TransBuffGroupByGroupId"}#{p0GroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
