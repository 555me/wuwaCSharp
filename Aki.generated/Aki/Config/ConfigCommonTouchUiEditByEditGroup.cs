using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCommonTouchUiEditByEditGroup : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_commontouchuiedit.db";

	private const string FILE = "y.移动端活动玩法主界面键位配置.xlsx";

	private const string TABLE = "CommonTouchUiEdit";

	private const string COMMAND = "select BinData from `CommonTouchUiEdit` where EditGroup=?";

	private const string KEY_PREFIX = "CommonTouchUiEditByEditGroup";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCommonTouchUiEditByEditGroup()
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
			("语句", "select BinData from `CommonTouchUiEdit` where EditGroup=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_commontouchuiedit.db", "select BinData from `CommonTouchUiEdit` where EditGroup=?");
	}

	public static IReadOnlyList<CommonTouchUiEdit>? GetConfigList(int p0EditGroup, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CommonTouchUiEdit> readOnlyList = (IReadOnlyList<CommonTouchUiEdit>)ConfigCommon.GetConfig($"{"CommonTouchUiEditByEditGroup"}#{p0EditGroup}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("EditGroup", (object)p0EditGroup));
		if (!ConfigCommon.BindInt(HandleId, 1, p0EditGroup, (LogList<(string, object)>)(object)LogPair))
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
			ConfigCommon.SaveConfig($"{"CommonTouchUiEditByEditGroup"}#{p0EditGroup}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
