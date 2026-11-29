using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorFightAttrShowAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motorfight.db";

	private const string FILE = "m.摩托战斗_局外.xlsx";

	private const string TABLE = "MotorFightAttrShow";

	private const string COMMAND = "select BinData from `MotorFightAttrShow`";

	private const string KEY_PREFIX = "MotorFightAttrShowAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorFightAttrShowAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_motorfight.db"),
			("文件", "m.摩托战斗_局外.xlsx"),
			("表名", "MotorFightAttrShow"),
			("语句", "select BinData from `MotorFightAttrShow`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motorfight.db", "select BinData from `MotorFightAttrShow`");
	}

	public static IReadOnlyList<MotorFightAttrShow>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MotorFightAttrShow> readOnlyList = (IReadOnlyList<MotorFightAttrShow>)ConfigCommon.GetConfig("MotorFightAttrShowAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MotorFightAttrShow> list = new List<MotorFightAttrShow>();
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
			MotorFightAttrShow rootAsMotorFightAttrShow = MotorFightAttrShow.GetRootAsMotorFightAttrShow(new ByteBuffer(array));
			list.Add(rootAsMotorFightAttrShow);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MotorFightAttrShowAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
