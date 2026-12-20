using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaAttrDisplayInfoForAttrDetailView : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mecha.db";

	private const string FILE = "j.机甲养成.xlsx";

	private const string TABLE = "MechaAttrDisplayInfo";

	private const string COMMAND = "select BinData from `MechaAttrDisplayInfo` where DisplayInAttrDetailView IS TRUE";

	private const string KEY_PREFIX = "MechaAttrDisplayInfoForAttrDetailView";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaAttrDisplayInfoForAttrDetailView()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mecha.db"),
			("文件", "j.机甲养成.xlsx"),
			("表名", "MechaAttrDisplayInfo"),
			("语句", "select BinData from `MechaAttrDisplayInfo` where DisplayInAttrDetailView IS TRUE")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mecha.db", "select BinData from `MechaAttrDisplayInfo` where DisplayInAttrDetailView IS TRUE");
	}

	public static IReadOnlyList<MechaAttrDisplayInfo>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MechaAttrDisplayInfo> readOnlyList = (IReadOnlyList<MechaAttrDisplayInfo>)ConfigCommon.GetConfig("MechaAttrDisplayInfoForAttrDetailView");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MechaAttrDisplayInfo> list = new List<MechaAttrDisplayInfo>();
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
			MechaAttrDisplayInfo rootAsMechaAttrDisplayInfo = MechaAttrDisplayInfo.GetRootAsMechaAttrDisplayInfo(new ByteBuffer(array));
			list.Add(rootAsMechaAttrDisplayInfo);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MechaAttrDisplayInfoForAttrDetailView", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
