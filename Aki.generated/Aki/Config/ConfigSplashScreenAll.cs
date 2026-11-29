using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSplashScreenAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_splashscreen.db";

	private const string FILE = "k.开屏动画.xlsx";

	private const string TABLE = "SplashScreen";

	private const string COMMAND = "select BinData from `SplashScreen`";

	private const string KEY_PREFIX = "SplashScreenAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSplashScreenAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_splashscreen.db"),
			("文件", "k.开屏动画.xlsx"),
			("表名", "SplashScreen"),
			("语句", "select BinData from `SplashScreen`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_splashscreen.db", "select BinData from `SplashScreen`");
	}

	public static IReadOnlyList<SplashScreen>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SplashScreen> readOnlyList = (IReadOnlyList<SplashScreen>)ConfigCommon.GetConfig("SplashScreenAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SplashScreen> list = new List<SplashScreen>();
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
			SplashScreen rootAsSplashScreen = SplashScreen.GetRootAsSplashScreen(new ByteBuffer(array));
			list.Add(rootAsSplashScreen);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SplashScreenAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
