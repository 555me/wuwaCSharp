using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHonamiStoryResidentTaskById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_honamistory.db";

	private const string FILE = "s.穗波奇妙物语局外.xlsx";

	private const string TABLE = "HonamiStoryResidentTask";

	private const string COMMAND = "select BinData from `HonamiStoryResidentTask` where Id=?";

	private const string KEY_PREFIX = "HonamiStoryResidentTaskById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHonamiStoryResidentTaskById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_honamistory.db"),
			("文件", "s.穗波奇妙物语局外.xlsx"),
			("表名", "HonamiStoryResidentTask"),
			("语句", "select BinData from `HonamiStoryResidentTask` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_honamistory.db", "select BinData from `HonamiStoryResidentTask` where Id=?");
	}

	public static HonamiStoryResidentTask? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"HonamiStoryResidentTaskById"}#{p0Id}");
			if (configBuffer != null)
			{
				return HonamiStoryResidentTask.GetRootAsHonamiStoryResidentTask(configBuffer);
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
		HonamiStoryResidentTask rootAsHonamiStoryResidentTask = HonamiStoryResidentTask.GetRootAsHonamiStoryResidentTask(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"HonamiStoryResidentTaskById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsHonamiStoryResidentTask;
	}
}
