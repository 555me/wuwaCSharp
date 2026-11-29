using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhotoTemplateAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_photonew.db";

	private const string FILE = "p.拍照新.xlsx";

	private const string TABLE = "PhotoTemplate";

	private const string COMMAND = "select BinData from `PhotoTemplate`";

	private const string KEY_PREFIX = "PhotoTemplateAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhotoTemplateAll()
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
			("表名", "PhotoTemplate"),
			("语句", "select BinData from `PhotoTemplate`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_photonew.db", "select BinData from `PhotoTemplate`");
	}

	public static IReadOnlyList<PhotoTemplate>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhotoTemplate> readOnlyList = (IReadOnlyList<PhotoTemplate>)ConfigCommon.GetConfig("PhotoTemplateAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhotoTemplate> list = new List<PhotoTemplate>();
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
			PhotoTemplate rootAsPhotoTemplate = PhotoTemplate.GetRootAsPhotoTemplate(new ByteBuffer(array));
			list.Add(rootAsPhotoTemplate);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhotoTemplateAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
