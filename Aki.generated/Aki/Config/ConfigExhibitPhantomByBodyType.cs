using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigExhibitPhantomByBodyType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_spring26.db";

	private const string FILE = "z.展台.xlsx";

	private const string TABLE = "ExhibitPhantom";

	private const string COMMAND = "select BinData from `ExhibitPhantom` where BodyType=?";

	private const string KEY_PREFIX = "ExhibitPhantomByBodyType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigExhibitPhantomByBodyType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_spring26.db"),
			("文件", "z.展台.xlsx"),
			("表名", "ExhibitPhantom"),
			("语句", "select BinData from `ExhibitPhantom` where BodyType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_spring26.db", "select BinData from `ExhibitPhantom` where BodyType=?");
	}

	public static IReadOnlyList<ExhibitPhantom>? GetConfigList(int p0BodyType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ExhibitPhantom> readOnlyList = (IReadOnlyList<ExhibitPhantom>)ConfigCommon.GetConfig($"{"ExhibitPhantomByBodyType"}#{p0BodyType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BodyType", (object)p0BodyType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BodyType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<ExhibitPhantom> list = new List<ExhibitPhantom>();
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
			ExhibitPhantom rootAsExhibitPhantom = ExhibitPhantom.GetRootAsExhibitPhantom(new ByteBuffer(array));
			list.Add(rootAsExhibitPhantom);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"ExhibitPhantomByBodyType"}#{p0BodyType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
