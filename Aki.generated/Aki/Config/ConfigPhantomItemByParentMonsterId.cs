using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhantomItemByParentMonsterId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phantom.db";

	private const string FILE = "h.幻象.xlsx";

	private const string TABLE = "PhantomItem";

	private const string COMMAND = "select BinData from `PhantomItem` where ParentMonsterId=?";

	private const string KEY_PREFIX = "PhantomItemByParentMonsterId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhantomItemByParentMonsterId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_phantom.db"),
			("文件", "h.幻象.xlsx"),
			("表名", "PhantomItem"),
			("语句", "select BinData from `PhantomItem` where ParentMonsterId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phantom.db", "select BinData from `PhantomItem` where ParentMonsterId=?");
	}

	public static IReadOnlyList<PhantomItem>? GetConfigList(int p0ParentMonsterId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhantomItem> readOnlyList = (IReadOnlyList<PhantomItem>)ConfigCommon.GetConfig($"{"PhantomItemByParentMonsterId"}#{p0ParentMonsterId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ParentMonsterId", (object)p0ParentMonsterId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ParentMonsterId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<PhantomItem> list = new List<PhantomItem>();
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
			PhantomItem rootAsPhantomItem = PhantomItem.GetRootAsPhantomItem(new ByteBuffer(array));
			list.Add(rootAsPhantomItem);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"PhantomItemByParentMonsterId"}#{p0ParentMonsterId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
