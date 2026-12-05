using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhotoSelfieMontageAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_photonew.db";

	private const string FILE = "p.拍照新.xlsx";

	private const string TABLE = "PhotoSelfieMontage";

	private const string COMMAND = "select BinData from `PhotoSelfieMontage`";

	private const string KEY_PREFIX = "PhotoSelfieMontageAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhotoSelfieMontageAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_photonew.db"),
			("文件", "p.拍照新.xlsx"),
			("表名", "PhotoSelfieMontage"),
			("语句", "select BinData from `PhotoSelfieMontage`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_photonew.db", "select BinData from `PhotoSelfieMontage`");
	}

	public static IReadOnlyList<PhotoSelfieMontage>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhotoSelfieMontage> readOnlyList = (IReadOnlyList<PhotoSelfieMontage>)ConfigCommon.GetConfig("PhotoSelfieMontageAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhotoSelfieMontage> list = new List<PhotoSelfieMontage>();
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
			PhotoSelfieMontage rootAsPhotoSelfieMontage = PhotoSelfieMontage.GetRootAsPhotoSelfieMontage(new ByteBuffer(array));
			list.Add(rootAsPhotoSelfieMontage);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhotoSelfieMontageAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
