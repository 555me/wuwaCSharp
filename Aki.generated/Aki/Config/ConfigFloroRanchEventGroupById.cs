using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFloroRanchEventGroupById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_flororanch.db";

	private const string FILE = "f.弗洛洛牧场.xlsx";

	private const string TABLE = "FloroRanchEventGroup";

	private const string COMMAND = "select BinData from `FloroRanchEventGroup` where Id=?";

	private const string KEY_PREFIX = "FloroRanchEventGroupById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFloroRanchEventGroupById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_flororanch.db"),
			("文件", "f.弗洛洛牧场.xlsx"),
			("表名", "FloroRanchEventGroup"),
			("语句", "select BinData from `FloroRanchEventGroup` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_flororanch.db", "select BinData from `FloroRanchEventGroup` where Id=?");
	}

	public static FloroRanchEventGroup? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"FloroRanchEventGroupById"}#{p0Id}");
			if (configBuffer != null)
			{
				return FloroRanchEventGroup.GetRootAsFloroRanchEventGroup(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		FloroRanchEventGroup rootAsFloroRanchEventGroup = FloroRanchEventGroup.GetRootAsFloroRanchEventGroup(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"FloroRanchEventGroupById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFloroRanchEventGroup;
	}
}
