using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaDyeColorByPartTypeIdAndZoneId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mecha.db";

	private const string FILE = "j.机甲.xlsx";

	private const string TABLE = "MechaDyeColor";

	private const string COMMAND = "select BinData from `MechaDyeColor` where PartTypeId=? And ZoneId=?";

	private const string KEY_PREFIX = "MechaDyeColorByPartTypeIdAndZoneId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaDyeColorByPartTypeIdAndZoneId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mecha.db"),
			("文件", "j.机甲.xlsx"),
			("表名", "MechaDyeColor"),
			("语句", "select BinData from `MechaDyeColor` where PartTypeId=? And ZoneId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mecha.db", "select BinData from `MechaDyeColor` where PartTypeId=? And ZoneId=?");
	}

	public static IReadOnlyList<MechaDyeColor>? GetConfigList(int p0PartTypeId, int p1ZoneId, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MechaDyeColor> readOnlyList = (IReadOnlyList<MechaDyeColor>)ConfigCommon.GetConfig($"{"MechaDyeColorByPartTypeIdAndZoneId"}#{p0PartTypeId}#{p1ZoneId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PartTypeId", (object)p0PartTypeId));
		((List<(string, object)>)(object)LogPair).Add(("ZoneId", (object)p1ZoneId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PartTypeId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1ZoneId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MechaDyeColor> list = new List<MechaDyeColor>();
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
			MechaDyeColor rootAsMechaDyeColor = MechaDyeColor.GetRootAsMechaDyeColor(new ByteBuffer(array));
			list.Add(rootAsMechaDyeColor);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MechaDyeColorByPartTypeIdAndZoneId"}#{p0PartTypeId}#{p1ZoneId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
