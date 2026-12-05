using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigElementalReactionAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_element_info.db";

	private const string FILE = "y.元素属性.xlsx";

	private const string TABLE = "ElementalReaction";

	private const string COMMAND = "select BinData from `ElementalReaction`";

	private const string KEY_PREFIX = "ElementalReactionAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigElementalReactionAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_element_info.db"),
			("文件", "y.元素属性.xlsx"),
			("表名", "ElementalReaction"),
			("语句", "select BinData from `ElementalReaction`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_element_info.db", "select BinData from `ElementalReaction`");
	}

	public static IReadOnlyList<ElementalReaction>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ElementalReaction> readOnlyList = (IReadOnlyList<ElementalReaction>)ConfigCommon.GetConfig("ElementalReactionAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ElementalReaction> list = new List<ElementalReaction>();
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
			ElementalReaction rootAsElementalReaction = ElementalReaction.GetRootAsElementalReaction(new ByteBuffer(array));
			list.Add(rootAsElementalReaction);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ElementalReactionAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
