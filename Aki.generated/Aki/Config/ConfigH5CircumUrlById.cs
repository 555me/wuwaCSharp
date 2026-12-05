using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigH5CircumUrlById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_h5circum.db";

	private const string FILE = "h.H5拉人活动.xlsx";

	private const string TABLE = "H5CircumUrl";

	private const string COMMAND = "select BinData from `H5CircumUrl` where Id=?";

	private const string KEY_PREFIX = "H5CircumUrlById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigH5CircumUrlById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_h5circum.db"),
			("文件", "h.H5拉人活动.xlsx"),
			("表名", "H5CircumUrl"),
			("语句", "select BinData from `H5CircumUrl` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_h5circum.db", "select BinData from `H5CircumUrl` where Id=?");
	}

	public static H5CircumUrl? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"H5CircumUrlById"}#{p0Id}");
			if (configBuffer != null)
			{
				return H5CircumUrl.GetRootAsH5CircumUrl(configBuffer);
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
		H5CircumUrl rootAsH5CircumUrl = H5CircumUrl.GetRootAsH5CircumUrl(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"H5CircumUrlById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsH5CircumUrl;
	}
}
