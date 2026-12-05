using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFloatingSubtitle2DAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_floatingsubtitle.db";

	private const string FILE = "p.飘浮字幕.xlsx";

	private const string TABLE = "FloatingSubtitle2D";

	private const string COMMAND = "select BinData from `FloatingSubtitle2D`";

	private const string KEY_PREFIX = "FloatingSubtitle2DAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFloatingSubtitle2DAll()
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
			("表名", "FloatingSubtitle2D"),
			("语句", "select BinData from `FloatingSubtitle2D`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_floatingsubtitle.db", "select BinData from `FloatingSubtitle2D`");
	}

	public static IReadOnlyList<FloatingSubtitle2D>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FloatingSubtitle2D> readOnlyList = (IReadOnlyList<FloatingSubtitle2D>)ConfigCommon.GetConfig("FloatingSubtitle2DAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FloatingSubtitle2D> list = new List<FloatingSubtitle2D>();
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
			FloatingSubtitle2D rootAsFloatingSubtitle2D = FloatingSubtitle2D.GetRootAsFloatingSubtitle2D(new ByteBuffer(array));
			list.Add(rootAsFloatingSubtitle2D);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FloatingSubtitle2DAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
