using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigProjectorPatternById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_projectorpattern.db";

	private const string FILE = "k.可视化编辑/c.Csv/t.投影仪玩法配置/*.csv*";

	private const string TABLE = "ProjectorPattern";

	private const string COMMAND = "select BinData from `ProjectorPattern` where ProjectorPatternId=?";

	private const string KEY_PREFIX = "ProjectorPatternById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigProjectorPatternById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_projectorpattern.db"),
			("文件", "k.可视化编辑/c.Csv/t.投影仪玩法配置/*.csv*"),
			("表名", "ProjectorPattern"),
			("语句", "select BinData from `ProjectorPattern` where ProjectorPatternId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_projectorpattern.db", "select BinData from `ProjectorPattern` where ProjectorPatternId=?");
	}

	public static ProjectorPattern? GetConfig(int p0ProjectorPatternId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ProjectorPatternById"}#{p0ProjectorPatternId}");
			if (configBuffer != null)
			{
				return ProjectorPattern.GetRootAsProjectorPattern(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ProjectorPatternId", (object)p0ProjectorPatternId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ProjectorPatternId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ProjectorPattern rootAsProjectorPattern = ProjectorPattern.GetRootAsProjectorPattern(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ProjectorPatternById"}#{p0ProjectorPatternId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsProjectorPattern;
	}
}
