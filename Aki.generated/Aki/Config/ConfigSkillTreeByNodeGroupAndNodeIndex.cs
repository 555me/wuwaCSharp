using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSkillTreeByNodeGroupAndNodeIndex : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_skilltree.db";

	private const string FILE = "j.技能树.xlsx";

	private const string TABLE = "SkillTree";

	private const string COMMAND = "select BinData from `SkillTree` where NodeGroup = ? AND NodeIndex = ?";

	private const string KEY_PREFIX = "SkillTreeByNodeGroupAndNodeIndex";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSkillTreeByNodeGroupAndNodeIndex()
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
			("语句", "select BinData from `SkillTree` where NodeGroup = ? AND NodeIndex = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_skilltree.db", "select BinData from `SkillTree` where NodeGroup = ? AND NodeIndex = ?");
	}

	public static SkillTree? GetConfig(int p0NodeGroup, int p1NodeIndex, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"SkillTreeByNodeGroupAndNodeIndex"}#{p0NodeGroup}#{p1NodeIndex}");
			if (configBuffer != null)
			{
				return SkillTree.GetRootAsSkillTree(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("NodeGroup", (object)p0NodeGroup));
		((List<(string, object)>)(object)LogPair).Add(("NodeIndex", (object)p1NodeIndex));
		if (!ConfigCommon.BindInt(HandleId, 1, p0NodeGroup, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1NodeIndex, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		SkillTree rootAsSkillTree = SkillTree.GetRootAsSkillTree(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"SkillTreeByNodeGroupAndNodeIndex"}#{p0NodeGroup}#{p1NodeIndex}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsSkillTree;
	}
}
