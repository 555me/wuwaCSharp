using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhantomMainPropertyByRandGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phantom.db";

	private const string FILE = "h.幻象.xlsx";

	private const string TABLE = "PhantomMainProperty";

	private const string COMMAND = "select BinData from `PhantomMainProperty` where RandGroupId=?";

	private const string KEY_PREFIX = "PhantomMainPropertyByRandGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhantomMainPropertyByRandGroupId()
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
			("表名", "PhantomMainProperty"),
			("语句", "select BinData from `PhantomMainProperty` where RandGroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phantom.db", "select BinData from `PhantomMainProperty` where RandGroupId=?");
	}

	public static IReadOnlyList<PhantomMainProperty>? GetConfigList(int p0RandGroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhantomMainProperty> readOnlyList = (IReadOnlyList<PhantomMainProperty>)ConfigCommon.GetConfig($"{"PhantomMainPropertyByRandGroupId"}#{p0RandGroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RandGroupId", (object)p0RandGroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RandGroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<PhantomMainProperty> list = new List<PhantomMainProperty>();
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
			PhantomMainProperty rootAsPhantomMainProperty = PhantomMainProperty.GetRootAsPhantomMainProperty(new ByteBuffer(array));
			list.Add(rootAsPhantomMainProperty);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"PhantomMainPropertyByRandGroupId"}#{p0RandGroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
