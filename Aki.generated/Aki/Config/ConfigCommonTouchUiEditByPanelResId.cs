using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCommonTouchUiEditByPanelResId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_commontouchuiedit.db";

	private const string FILE = "y.移动端活动玩法主界面键位配置.xlsx";

	private const string TABLE = "CommonTouchUiEdit";

	private const string COMMAND = "select BinData from `CommonTouchUiEdit` where PanelResId=?";

	private const string KEY_PREFIX = "CommonTouchUiEditByPanelResId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCommonTouchUiEditByPanelResId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_commontouchuiedit.db"),
			("文件", "y.移动端活动玩法主界面键位配置.xlsx"),
			("表名", "CommonTouchUiEdit"),
			("语句", "select BinData from `CommonTouchUiEdit` where PanelResId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_commontouchuiedit.db", "select BinData from `CommonTouchUiEdit` where PanelResId=?");
	}

	public static CommonTouchUiEdit? GetConfig(string p0PanelResId, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("CommonTouchUiEditByPanelResId#" + p0PanelResId);
			if (configBuffer != null)
			{
				return CommonTouchUiEdit.GetRootAsCommonTouchUiEdit(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PanelResId", (object)p0PanelResId));
		if (!ConfigCommon.BindString(HandleId, 1, p0PanelResId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		CommonTouchUiEdit rootAsCommonTouchUiEdit = CommonTouchUiEdit.GetRootAsCommonTouchUiEdit(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("CommonTouchUiEditByPanelResId#" + p0PanelResId, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsCommonTouchUiEdit;
	}

	public static IReadOnlyList<CommonTouchUiEdit>? GetConfigList(string p0PanelResId, bool useCache = true)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CommonTouchUiEdit> readOnlyList = (IReadOnlyList<CommonTouchUiEdit>)ConfigCommon.GetConfig("CommonTouchUiEditByPanelResId#" + p0PanelResId);
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PanelResId", (object)p0PanelResId));
		if (!ConfigCommon.BindString(HandleId, 1, p0PanelResId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<CommonTouchUiEdit> list = new List<CommonTouchUiEdit>();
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
			CommonTouchUiEdit rootAsCommonTouchUiEdit = CommonTouchUiEdit.GetRootAsCommonTouchUiEdit(new ByteBuffer(array));
			list.Add(rootAsCommonTouchUiEdit);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("CommonTouchUiEditByPanelResId#" + p0PanelResId, (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
