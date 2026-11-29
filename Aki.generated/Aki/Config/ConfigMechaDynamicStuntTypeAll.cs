using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaDynamicStuntTypeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mecha.db";

	private const string FILE = "j.机甲特技.xlsx";

	private const string TABLE = "MechaDynamicStuntType";

	private const string COMMAND = "select BinData from `MechaDynamicStuntType`";

	private const string KEY_PREFIX = "MechaDynamicStuntTypeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaDynamicStuntTypeAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mecha.db"),
			("文件", "j.机甲特技.xlsx"),
			("表名", "MechaDynamicStuntType"),
			("语句", "select BinData from `MechaDynamicStuntType`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mecha.db", "select BinData from `MechaDynamicStuntType`");
	}

	public static IReadOnlyList<MechaDynamicStuntType>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MechaDynamicStuntType> readOnlyList = (IReadOnlyList<MechaDynamicStuntType>)ConfigCommon.GetConfig("MechaDynamicStuntTypeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MechaDynamicStuntType> list = new List<MechaDynamicStuntType>();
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
			MechaDynamicStuntType rootAsMechaDynamicStuntType = MechaDynamicStuntType.GetRootAsMechaDynamicStuntType(new ByteBuffer(array));
			list.Add(rootAsMechaDynamicStuntType);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MechaDynamicStuntTypeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
