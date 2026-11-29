using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEffectSaveByEffectPath : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_effectsave.db";

	private const string FILE = "t.特效保留.xlsx";

	private const string TABLE = "EffectSave";

	private const string COMMAND = "select BinData from `EffectSave` where EffectPath = ?";

	private const string KEY_PREFIX = "EffectSaveByEffectPath";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEffectSaveByEffectPath()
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
			("语句", "select BinData from `EffectSave` where EffectPath = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_effectsave.db", "select BinData from `EffectSave` where EffectPath = ?");
	}

	public static EffectSave? GetConfig(string p0EffectPath, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("EffectSaveByEffectPath#" + p0EffectPath);
			if (configBuffer != null)
			{
				return EffectSave.GetRootAsEffectSave(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("EffectPath", (object)p0EffectPath));
		if (!ConfigCommon.BindString(HandleId, 1, p0EffectPath, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
			ConfigCommon.SaveConfigBuffer("EffectSaveByEffectPath#" + p0EffectPath, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsEffectSave;
	}
}
