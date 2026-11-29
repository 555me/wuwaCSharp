using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEffectSaveByEffectId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_effectsave.db";

	private const string FILE = "t.特效保留.xlsx";

	private const string TABLE = "EffectSave";

	private const string COMMAND = "select BinData from `EffectSave` where EffectId = ?";

	private const string KEY_PREFIX = "EffectSaveByEffectId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEffectSaveByEffectId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_effectsave.db"),
			("文件", "t.特效保留.xlsx"),
			("表名", "EffectSave"),
			("语句", "select BinData from `EffectSave` where EffectId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_effectsave.db", "select BinData from `EffectSave` where EffectId = ?");
	}

	public static EffectSave? GetConfig(int p0EffectId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"EffectSaveByEffectId"}#{p0EffectId}");
			if (configBuffer != null)
			{
				return EffectSave.GetRootAsEffectSave(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("EffectId", (object)p0EffectId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0EffectId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		EffectSave rootAsEffectSave = EffectSave.GetRootAsEffectSave(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"EffectSaveByEffectId"}#{p0EffectId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsEffectSave;
	}
}
