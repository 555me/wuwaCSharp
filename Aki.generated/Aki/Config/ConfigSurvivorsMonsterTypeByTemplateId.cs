using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSurvivorsMonsterTypeByTemplateId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_survivors.db";

	private const string FILE = "x.幸存者_怪物.xlsx";

	private const string TABLE = "SurvivorsMonsterType";

	private const string COMMAND = "select BinData from `SurvivorsMonsterType` where TemplateId=?";

	private const string KEY_PREFIX = "SurvivorsMonsterTypeByTemplateId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSurvivorsMonsterTypeByTemplateId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_survivors.db"),
			("文件", "x.幸存者_怪物.xlsx"),
			("表名", "SurvivorsMonsterType"),
			("语句", "select BinData from `SurvivorsMonsterType` where TemplateId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_survivors.db", "select BinData from `SurvivorsMonsterType` where TemplateId=?");
	}

	public static SurvivorsMonsterType? GetConfig(int p0TemplateId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"SurvivorsMonsterTypeByTemplateId"}#{p0TemplateId}");
			if (configBuffer != null)
			{
				return SurvivorsMonsterType.GetRootAsSurvivorsMonsterType(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TemplateId", (object)p0TemplateId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TemplateId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		SurvivorsMonsterType rootAsSurvivorsMonsterType = SurvivorsMonsterType.GetRootAsSurvivorsMonsterType(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"SurvivorsMonsterTypeByTemplateId"}#{p0TemplateId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsSurvivorsMonsterType;
	}
}
