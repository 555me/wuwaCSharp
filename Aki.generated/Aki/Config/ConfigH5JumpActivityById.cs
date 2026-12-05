using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigH5JumpActivityById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_h5activity.db";

	private const string FILE = "h.h5活动.xlsx";

	private const string TABLE = "H5JumpActivity";

	private const string COMMAND = "select BinData from `H5JumpActivity` where Id=?";

	private const string KEY_PREFIX = "H5JumpActivityById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigH5JumpActivityById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_h5activity.db"),
			("文件", "h.h5活动.xlsx"),
			("表名", "H5JumpActivity"),
			("语句", "select BinData from `H5JumpActivity` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_h5activity.db", "select BinData from `H5JumpActivity` where Id=?");
	}

	public static H5JumpActivity? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"H5JumpActivityById"}#{p0Id}");
			if (configBuffer != null)
			{
				return H5JumpActivity.GetRootAsH5JumpActivity(configBuffer);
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
		H5JumpActivity rootAsH5JumpActivity = H5JumpActivity.GetRootAsH5JumpActivity(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"H5JumpActivityById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsH5JumpActivity;
	}
}
