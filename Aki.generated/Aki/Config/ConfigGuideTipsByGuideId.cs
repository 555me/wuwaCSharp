using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGuideTipsByGuideId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_guide_new.db";

	private const string FILE = "y.引导(新).xlsx";

	private const string TABLE = "GuideTips";

	private const string COMMAND = "select BinData from `GuideTips` where GuideId=?";

	private const string KEY_PREFIX = "GuideTipsByGuideId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGuideTipsByGuideId()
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
			("表名", "GuideTips"),
			("语句", "select BinData from `GuideTips` where GuideId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_guide_new.db", "select BinData from `GuideTips` where GuideId=?");
	}

	public static GuideTips? GetConfig(int p0GuideId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"GuideTipsByGuideId"}#{p0GuideId}");
			if (configBuffer != null)
			{
				return GuideTips.GetRootAsGuideTips(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GuideId", (object)p0GuideId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GuideId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		GuideTips rootAsGuideTips = GuideTips.GetRootAsGuideTips(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"GuideTipsByGuideId"}#{p0GuideId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGuideTips;
	}
}
