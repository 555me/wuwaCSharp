using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBrochureByActivityIdAndType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_brochure.db";

	private const string FILE = "c.册子玩法.xlsx";

	private const string TABLE = "Brochure";

	private const string COMMAND = "select BinData from `Brochure` where ActivityId=? AND Type=?";

	private const string KEY_PREFIX = "BrochureByActivityIdAndType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBrochureByActivityIdAndType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_brochure.db"),
			("文件", "c.册子玩法.xlsx"),
			("表名", "Brochure"),
			("语句", "select BinData from `Brochure` where ActivityId=? AND Type=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_brochure.db", "select BinData from `Brochure` where ActivityId=? AND Type=?");
	}

	public static Brochure? GetConfig(int p0ActivityId, int p1Type, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"BrochureByActivityIdAndType"}#{p0ActivityId}#{p1Type}");
			if (configBuffer != null)
			{
				return Brochure.GetRootAsBrochure(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		((List<(string, object)>)(object)LogPair).Add(("Type", (object)p1Type));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Type, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		Brochure rootAsBrochure = Brochure.GetRootAsBrochure(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"BrochureByActivityIdAndType"}#{p0ActivityId}#{p1Type}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsBrochure;
	}
}
