using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigElementalReactionByReactionId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_element_info.db";

	private const string FILE = "y.元素属性.xlsx";

	private const string TABLE = "ElementalReaction";

	private const string COMMAND = "select BinData from `ElementalReaction` where ReactionId=?";

	private const string KEY_PREFIX = "ElementalReactionByReactionId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigElementalReactionByReactionId()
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
			("语句", "select BinData from `ElementalReaction` where ReactionId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_element_info.db", "select BinData from `ElementalReaction` where ReactionId=?");
	}

	public static ElementalReaction? GetConfig(int p0ReactionId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ElementalReactionByReactionId"}#{p0ReactionId}");
			if (configBuffer != null)
			{
				return ElementalReaction.GetRootAsElementalReaction(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ReactionId", (object)p0ReactionId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ReactionId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ElementalReaction rootAsElementalReaction = ElementalReaction.GetRootAsElementalReaction(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ElementalReactionByReactionId"}#{p0ReactionId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsElementalReaction;
	}
}
