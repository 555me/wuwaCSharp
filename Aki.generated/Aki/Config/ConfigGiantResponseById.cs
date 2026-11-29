using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGiantResponseById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_giantresponse.db";

	private const string FILE = "k.可视化编辑/c.Csv/j.巨人响应/*.csv*";

	private const string TABLE = "GiantResponse";

	private const string COMMAND = "select BinData from `GiantResponse` where Id=?";

	private const string KEY_PREFIX = "GiantResponseById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGiantResponseById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_giantresponse.db"),
			("文件", "k.可视化编辑/c.Csv/j.巨人响应/*.csv*"),
			("表名", "GiantResponse"),
			("语句", "select BinData from `GiantResponse` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_giantresponse.db", "select BinData from `GiantResponse` where Id=?");
	}

	public static GiantResponse? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"GiantResponseById"}#{p0Id}");
			if (configBuffer != null)
			{
				return GiantResponse.GetRootAsGiantResponse(configBuffer);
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
		GiantResponse rootAsGiantResponse = GiantResponse.GetRootAsGiantResponse(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"GiantResponseById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGiantResponse;
	}

	public static IReadOnlyList<GiantResponse>? GetConfigList(int p0Id, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GiantResponse> readOnlyList = (IReadOnlyList<GiantResponse>)ConfigCommon.GetConfig($"{"GiantResponseById"}#{p0Id}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<GiantResponse> list = new List<GiantResponse>();
		while (ConfigCommon.Step(HandleId, false, (LogList<(string, object)>)(object)LogPair) == 1)
		{
			byte[] array = null;
			bool flag;
			(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
			if (!flag)
			{
				ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
				return null;
			}
			GiantResponse rootAsGiantResponse = GiantResponse.GetRootAsGiantResponse(new ByteBuffer(array));
			list.Add(rootAsGiantResponse);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"GiantResponseById"}#{p0Id}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
