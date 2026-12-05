using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigComicDisplayConfigById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_comic.db";

	private const string FILE = "m.漫画.xlsx";

	private const string TABLE = "ComicDisplayConfig";

	private const string COMMAND = "select BinData from `ComicDisplayConfig` where Id=?";

	private const string KEY_PREFIX = "ComicDisplayConfigById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigComicDisplayConfigById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_comic.db"),
			("文件", "m.漫画.xlsx"),
			("表名", "ComicDisplayConfig"),
			("语句", "select BinData from `ComicDisplayConfig` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_comic.db", "select BinData from `ComicDisplayConfig` where Id=?");
	}

	public static ComicDisplayConfig? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ComicDisplayConfigById"}#{p0Id}");
			if (configBuffer != null)
			{
				return ComicDisplayConfig.GetRootAsComicDisplayConfig(configBuffer);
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
		ComicDisplayConfig rootAsComicDisplayConfig = ComicDisplayConfig.GetRootAsComicDisplayConfig(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ComicDisplayConfigById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsComicDisplayConfig;
	}
}
