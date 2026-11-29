using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSkillTreeByNodeIndex : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_skilltree.db";

	private const string FILE = "j.技能树.xlsx";

	private const string TABLE = "SkillTree";

	private const string COMMAND = "select BinData from `SkillTree` where NodeGroup = ?";

	private const string KEY_PREFIX = "SkillTreeByNodeIndex";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSkillTreeByNodeIndex()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_skilltree.db"),
			("文件", "j.技能树.xlsx"),
			("表名", "SkillTree"),
			("语句", "select BinData from `SkillTree` where NodeGroup = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_skilltree.db", "select BinData from `SkillTree` where NodeGroup = ?");
	}

	public static IReadOnlyList<SkillTree>? GetConfigList(int p0NodeGroup, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SkillTree> readOnlyList = (IReadOnlyList<SkillTree>)ConfigCommon.GetConfig($"{"SkillTreeByNodeIndex"}#{p0NodeGroup}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("NodeGroup", (object)p0NodeGroup));
		if (!ConfigCommon.BindInt(HandleId, 1, p0NodeGroup, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SkillTree> list = new List<SkillTree>();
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
			SkillTree rootAsSkillTree = SkillTree.GetRootAsSkillTree(new ByteBuffer(array));
			list.Add(rootAsSkillTree);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SkillTreeByNodeIndex"}#{p0NodeGroup}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
