using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhotoSetupAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_photograph.db";

	private const string FILE = "p.拍照.xlsx";

	private const string TABLE = "PhotoSetup";

	private const string COMMAND = "select BinData from `PhotoSetup`";

	private const string KEY_PREFIX = "PhotoSetupAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhotoSetupAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_photograph.db"),
			("文件", "p.拍照.xlsx"),
			("表名", "PhotoSetup"),
			("语句", "select BinData from `PhotoSetup`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_photograph.db", "select BinData from `PhotoSetup`");
	}

	public static IReadOnlyList<PhotoSetup>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhotoSetup> readOnlyList = (IReadOnlyList<PhotoSetup>)ConfigCommon.GetConfig("PhotoSetupAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhotoSetup> list = new List<PhotoSetup>();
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
			PhotoSetup rootAsPhotoSetup = PhotoSetup.GetRootAsPhotoSetup(new ByteBuffer(array));
			list.Add(rootAsPhotoSetup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhotoSetupAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
