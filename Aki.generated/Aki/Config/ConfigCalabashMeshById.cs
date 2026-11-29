using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCalabashMeshById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_calabash.db";

	private const string FILE = "h.葫芦.xlsx";

	private const string TABLE = "CalabashMesh";

	private const string COMMAND = "select BinData from `CalabashMesh` where Id=?";

	private const string KEY_PREFIX = "CalabashMeshById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCalabashMeshById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_calabash.db"),
			("文件", "h.葫芦.xlsx"),
			("表名", "CalabashMesh"),
			("语句", "select BinData from `CalabashMesh` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_calabash.db", "select BinData from `CalabashMesh` where Id=?");
	}

	public static CalabashMesh? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"CalabashMeshById"}#{p0Id}");
			if (configBuffer != null)
			{
				return CalabashMesh.GetRootAsCalabashMesh(configBuffer);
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
		CalabashMesh rootAsCalabashMesh = CalabashMesh.GetRootAsCalabashMesh(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"CalabashMeshById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsCalabashMesh;
	}
}
