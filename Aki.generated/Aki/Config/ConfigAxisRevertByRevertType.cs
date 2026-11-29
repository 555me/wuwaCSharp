using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAxisRevertByRevertType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_menu.db";

	private const string FILE = "s.设置系统.xlsx";

	private const string TABLE = "AxisRevert";

	private const string COMMAND = "select BinData from `AxisRevert` where RevertType=?";

	private const string KEY_PREFIX = "AxisRevertByRevertType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAxisRevertByRevertType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_menu.db"),
			("文件", "s.设置系统.xlsx"),
			("表名", "AxisRevert"),
			("语句", "select BinData from `AxisRevert` where RevertType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_menu.db", "select BinData from `AxisRevert` where RevertType=?");
	}

	public static IReadOnlyList<AxisRevert>? GetConfigList(int p0RevertType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AxisRevert> readOnlyList = (IReadOnlyList<AxisRevert>)ConfigCommon.GetConfig($"{"AxisRevertByRevertType"}#{p0RevertType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RevertType", (object)p0RevertType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RevertType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<AxisRevert> list = new List<AxisRevert>();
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
			AxisRevert rootAsAxisRevert = AxisRevert.GetRootAsAxisRevert(new ByteBuffer(array));
			list.Add(rootAsAxisRevert);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"AxisRevertByRevertType"}#{p0RevertType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
