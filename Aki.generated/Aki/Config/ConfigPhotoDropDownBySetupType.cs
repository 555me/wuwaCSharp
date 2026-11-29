using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhotoDropDownBySetupType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_photograph.db";

	private const string FILE = "p.拍照.xlsx";

	private const string TABLE = "PhotoDropDown";

	private const string COMMAND = "select BinData from `PhotoDropDown` where SetupType=?";

	private const string KEY_PREFIX = "PhotoDropDownBySetupType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhotoDropDownBySetupType()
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
			("表名", "PhotoDropDown"),
			("语句", "select BinData from `PhotoDropDown` where SetupType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_photograph.db", "select BinData from `PhotoDropDown` where SetupType=?");
	}

	public static IReadOnlyList<PhotoDropDown>? GetConfigList(int p0SetupType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhotoDropDown> readOnlyList = (IReadOnlyList<PhotoDropDown>)ConfigCommon.GetConfig($"{"PhotoDropDownBySetupType"}#{p0SetupType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SetupType", (object)p0SetupType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SetupType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<PhotoDropDown> list = new List<PhotoDropDown>();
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
			PhotoDropDown rootAsPhotoDropDown = PhotoDropDown.GetRootAsPhotoDropDown(new ByteBuffer(array));
			list.Add(rootAsPhotoDropDown);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"PhotoDropDownBySetupType"}#{p0SetupType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
