using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKurotatoHandbookByActivityIdAndType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_kurotato.db";

	private const string FILE = "t.土豆兄弟_局外.xlsx";

	private const string TABLE = "KurotatoHandbook";

	private const string COMMAND = "select BinData from `KurotatoHandbook` where ActivityId=? And Type=?";

	private const string KEY_PREFIX = "KurotatoHandbookByActivityIdAndType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKurotatoHandbookByActivityIdAndType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_kurotato.db"),
			("文件", "t.土豆兄弟_局外.xlsx"),
			("表名", "KurotatoHandbook"),
			("语句", "select BinData from `KurotatoHandbook` where ActivityId=? And Type=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_kurotato.db", "select BinData from `KurotatoHandbook` where ActivityId=? And Type=?");
	}

	public static IReadOnlyList<KurotatoHandbook>? GetConfigList(int p0ActivityId, int p1Type, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<KurotatoHandbook> readOnlyList = (IReadOnlyList<KurotatoHandbook>)ConfigCommon.GetConfig($"{"KurotatoHandbookByActivityIdAndType"}#{p0ActivityId}#{p1Type}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		((List<(string, object)>)(object)LogPair).Add(("Type", (object)p1Type));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Type, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<KurotatoHandbook> list = new List<KurotatoHandbook>();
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
			KurotatoHandbook rootAsKurotatoHandbook = KurotatoHandbook.GetRootAsKurotatoHandbook(new ByteBuffer(array));
			list.Add(rootAsKurotatoHandbook);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"KurotatoHandbookByActivityIdAndType"}#{p0ActivityId}#{p1Type}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
