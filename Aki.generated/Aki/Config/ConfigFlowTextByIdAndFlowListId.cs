using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFlowTextByIdAndFlowListId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_flow_text.db";

	private const string FILE = "k.可视化编辑/j.剧情/Text_剧情*";

	private const string TABLE = "FlowText";

	private const string COMMAND = "select BinData from `FlowText` where Id=? AND FlowListId=?";

	private const string KEY_PREFIX = "FlowTextByIdAndFlowListId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFlowTextByIdAndFlowListId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_flow_text.db"),
			("文件", "k.可视化编辑/j.剧情/Text_剧情*"),
			("表名", "FlowText"),
			("语句", "select BinData from `FlowText` where Id=? AND FlowListId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_flow_text.db", "select BinData from `FlowText` where Id=? AND FlowListId=?");
	}

	public static FlowText? GetConfig(int p0Id, string p1FlowListId, bool useCache = true)
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"FlowTextByIdAndFlowListId"}#{p0Id}#{p1FlowListId}");
			if (configBuffer != null)
			{
				return FlowText.GetRootAsFlowText(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		((List<(string, object)>)(object)LogPair).Add(("FlowListId", (object)p1FlowListId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindString(HandleId, 2, p1FlowListId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		FlowText rootAsFlowText = FlowText.GetRootAsFlowText(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"FlowTextByIdAndFlowListId"}#{p0Id}#{p1FlowListId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFlowText;
	}
}
