using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGuideFromMontageByEventGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_guide_new.db";

	private const string FILE = "y.引导(新).xlsx";

	private const string TABLE = "GuideFromMontage";

	private const string COMMAND = "select BinData from `GuideFromMontage` where EventGroupId=?";

	private const string KEY_PREFIX = "GuideFromMontageByEventGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGuideFromMontageByEventGroupId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_guide_new.db"),
			("文件", "y.引导(新).xlsx"),
			("表名", "GuideFromMontage"),
			("语句", "select BinData from `GuideFromMontage` where EventGroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_guide_new.db", "select BinData from `GuideFromMontage` where EventGroupId=?");
	}

	public static GuideFromMontage? GetConfig(int p0EventGroupId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"GuideFromMontageByEventGroupId"}#{p0EventGroupId}");
			if (configBuffer != null)
			{
				return GuideFromMontage.GetRootAsGuideFromMontage(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("EventGroupId", (object)p0EventGroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0EventGroupId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		GuideFromMontage rootAsGuideFromMontage = GuideFromMontage.GetRootAsGuideFromMontage(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"GuideFromMontageByEventGroupId"}#{p0EventGroupId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGuideFromMontage;
	}
}
