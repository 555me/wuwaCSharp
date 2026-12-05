using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhotoTemplateByGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_photonew.db";

	private const string FILE = "p.拍照新.xlsx";

	private const string TABLE = "PhotoTemplate";

	private const string COMMAND = "select BinData from `PhotoTemplate` where GroupId=?";

	private const string KEY_PREFIX = "PhotoTemplateByGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhotoTemplateByGroupId()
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
			("语句", "select BinData from `PhotoTemplate` where GroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_photonew.db", "select BinData from `PhotoTemplate` where GroupId=?");
	}

	public static IReadOnlyList<PhotoTemplate>? GetConfigList(int p0GroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhotoTemplate> readOnlyList = (IReadOnlyList<PhotoTemplate>)ConfigCommon.GetConfig($"{"PhotoTemplateByGroupId"}#{p0GroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GroupId", (object)p0GroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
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
			ConfigCommon.SaveConfig($"{"PhotoTemplateByGroupId"}#{p0GroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
