using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGenericPromptTypesByTypeId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_generic_tips.db";

	private const string FILE = "t.通用提示.xlsx";

	private const string TABLE = "GenericPromptTypes";

	private const string COMMAND = "select BinData from `GenericPromptTypes` where TypeId=?";

	private const string KEY_PREFIX = "GenericPromptTypesByTypeId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGenericPromptTypesByTypeId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_generic_tips.db"),
			("文件", "t.通用提示.xlsx"),
			("表名", "GenericPromptTypes"),
			("语句", "select BinData from `GenericPromptTypes` where TypeId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_generic_tips.db", "select BinData from `GenericPromptTypes` where TypeId=?");
	}

	public static GenericPromptTypes? GetConfig(int p0TypeId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"GenericPromptTypesByTypeId"}#{p0TypeId}");
			if (configBuffer != null)
			{
				return GenericPromptTypes.GetRootAsGenericPromptTypes(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TypeId", (object)p0TypeId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TypeId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		GenericPromptTypes rootAsGenericPromptTypes = GenericPromptTypes.GetRootAsGenericPromptTypes(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"GenericPromptTypesByTypeId"}#{p0TypeId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGenericPromptTypes;
	}
}
