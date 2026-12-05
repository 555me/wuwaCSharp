using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleMorphAudioRulesByModelId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_audio.db";

	private const string FILE = "y.音频_角色音频.xlsx";

	private const string TABLE = "RoleMorphAudioRules";

	private const string COMMAND = "select BinData from `RoleMorphAudioRules` where MorphId=?";

	private const string KEY_PREFIX = "RoleMorphAudioRulesByModelId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleMorphAudioRulesByModelId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_audio.db"),
			("文件", "y.音频_角色音频.xlsx"),
			("表名", "RoleMorphAudioRules"),
			("语句", "select BinData from `RoleMorphAudioRules` where MorphId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_audio.db", "select BinData from `RoleMorphAudioRules` where MorphId=?");
	}

	public static RoleMorphAudioRules? GetConfig(int p0MorphId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RoleMorphAudioRulesByModelId"}#{p0MorphId}");
			if (configBuffer != null)
			{
				return RoleMorphAudioRules.GetRootAsRoleMorphAudioRules(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MorphId", (object)p0MorphId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MorphId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RoleMorphAudioRules rootAsRoleMorphAudioRules = RoleMorphAudioRules.GetRootAsRoleMorphAudioRules(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RoleMorphAudioRulesByModelId"}#{p0MorphId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRoleMorphAudioRules;
	}
}
