using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDreamLinkWorldRunByMarkId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dreamlink.db";

	private const string FILE = "m.梦境链接活动.xlsx";

	private const string TABLE = "DreamLinkWorldRun";

	private const string COMMAND = "select BinData from `DreamLinkWorldRun` where MarkId=?";

	private const string KEY_PREFIX = "DreamLinkWorldRunByMarkId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDreamLinkWorldRunByMarkId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dreamlink.db"),
			("文件", "m.梦境链接活动.xlsx"),
			("表名", "DreamLinkWorldRun"),
			("语句", "select BinData from `DreamLinkWorldRun` where MarkId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dreamlink.db", "select BinData from `DreamLinkWorldRun` where MarkId=?");
	}

	public static DreamLinkWorldRun? GetConfig(int p0MarkId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"DreamLinkWorldRunByMarkId"}#{p0MarkId}");
			if (configBuffer != null)
			{
				return DreamLinkWorldRun.GetRootAsDreamLinkWorldRun(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MarkId", (object)p0MarkId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MarkId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		DreamLinkWorldRun rootAsDreamLinkWorldRun = DreamLinkWorldRun.GetRootAsDreamLinkWorldRun(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"DreamLinkWorldRunByMarkId"}#{p0MarkId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsDreamLinkWorldRun;
	}
}
