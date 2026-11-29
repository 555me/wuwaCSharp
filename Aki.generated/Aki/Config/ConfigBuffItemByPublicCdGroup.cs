using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBuffItemByPublicCdGroup : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_itemattributereward.db";

	private const string FILE = "s.属性奖励.xlsx";

	private const string TABLE = "BuffItem";

	private const string COMMAND = "select BinData from `BuffItem` where PublicCdGroup=?";

	private const string KEY_PREFIX = "BuffItemByPublicCdGroup";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBuffItemByPublicCdGroup()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_itemattributereward.db"),
			("文件", "s.属性奖励.xlsx"),
			("表名", "BuffItem"),
			("语句", "select BinData from `BuffItem` where PublicCdGroup=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_itemattributereward.db", "select BinData from `BuffItem` where PublicCdGroup=?");
	}

	public static IReadOnlyList<BuffItem>? GetConfigList(int p0PublicCdGroup, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BuffItem> readOnlyList = (IReadOnlyList<BuffItem>)ConfigCommon.GetConfig($"{"BuffItemByPublicCdGroup"}#{p0PublicCdGroup}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PublicCdGroup", (object)p0PublicCdGroup));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PublicCdGroup, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<BuffItem> list = new List<BuffItem>();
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
			BuffItem rootAsBuffItem = BuffItem.GetRootAsBuffItem(new ByteBuffer(array));
			list.Add(rootAsBuffItem);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"BuffItemByPublicCdGroup"}#{p0PublicCdGroup}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
