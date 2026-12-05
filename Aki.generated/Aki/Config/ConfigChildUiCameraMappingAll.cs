using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigChildUiCameraMappingAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_uicamera.db";

	private const string FILE = "u.Ui相机.xlsx";

	private const string TABLE = "ChildUiCameraMapping";

	private const string COMMAND = "select BinData from `ChildUiCameraMapping`";

	private const string KEY_PREFIX = "ChildUiCameraMappingAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigChildUiCameraMappingAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_uicamera.db"),
			("文件", "u.Ui相机.xlsx"),
			("表名", "ChildUiCameraMapping"),
			("语句", "select BinData from `ChildUiCameraMapping`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_uicamera.db", "select BinData from `ChildUiCameraMapping`");
	}

	public static IReadOnlyList<ChildUiCameraMapping>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ChildUiCameraMapping> readOnlyList = (IReadOnlyList<ChildUiCameraMapping>)ConfigCommon.GetConfig("ChildUiCameraMappingAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ChildUiCameraMapping> list = new List<ChildUiCameraMapping>();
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
			ChildUiCameraMapping rootAsChildUiCameraMapping = ChildUiCameraMapping.GetRootAsChildUiCameraMapping(new ByteBuffer(array));
			list.Add(rootAsChildUiCameraMapping);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ChildUiCameraMappingAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
