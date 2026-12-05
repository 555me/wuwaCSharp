using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFloatingSubtitle3DById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_floatingsubtitle.db";

	private const string FILE = "p.飘浮字幕.xlsx";

	private const string TABLE = "FloatingSubtitle3D";

	private const string COMMAND = "select BinData from `FloatingSubtitle3D` where Id=?";

	private const string KEY_PREFIX = "FloatingSubtitle3DById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFloatingSubtitle3DById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_floatingsubtitle.db"),
			("文件", "p.飘浮字幕.xlsx"),
			("表名", "FloatingSubtitle3D"),
			("语句", "select BinData from `FloatingSubtitle3D` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_floatingsubtitle.db", "select BinData from `FloatingSubtitle3D` where Id=?");
	}

	public static FloatingSubtitle3D? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"FloatingSubtitle3DById"}#{p0Id}");
			if (configBuffer != null)
			{
				return FloatingSubtitle3D.GetRootAsFloatingSubtitle3D(configBuffer);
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
		FloatingSubtitle3D rootAsFloatingSubtitle3D = FloatingSubtitle3D.GetRootAsFloatingSubtitle3D(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"FloatingSubtitle3DById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFloatingSubtitle3D;
	}
}
