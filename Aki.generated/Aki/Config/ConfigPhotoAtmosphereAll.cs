using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhotoAtmosphereAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_photonew.db";

	private const string FILE = "p.拍照新.xlsx";

	private const string TABLE = "PhotoAtmosphere";

	private const string COMMAND = "select BinData from `PhotoAtmosphere`";

	private const string KEY_PREFIX = "PhotoAtmosphereAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhotoAtmosphereAll()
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
			("表名", "PhotoAtmosphere"),
			("语句", "select BinData from `PhotoAtmosphere`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_photonew.db", "select BinData from `PhotoAtmosphere`");
	}

	public static IReadOnlyList<PhotoAtmosphere>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhotoAtmosphere> readOnlyList = (IReadOnlyList<PhotoAtmosphere>)ConfigCommon.GetConfig("PhotoAtmosphereAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhotoAtmosphere> list = new List<PhotoAtmosphere>();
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
			PhotoAtmosphere rootAsPhotoAtmosphere = PhotoAtmosphere.GetRootAsPhotoAtmosphere(new ByteBuffer(array));
			list.Add(rootAsPhotoAtmosphere);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhotoAtmosphereAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
