using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGiftTipsKeyByTypeId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mecha.db";

	private const string FILE = "j.机甲商业化.xlsx";

	private const string TABLE = "GiftTipsKey";

	private const string COMMAND = "select BinData from `GiftTipsKey` where TypeId=?";

	private const string KEY_PREFIX = "GiftTipsKeyByTypeId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGiftTipsKeyByTypeId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mecha.db"),
			("文件", "j.机甲商业化.xlsx"),
			("表名", "GiftTipsKey"),
			("语句", "select BinData from `GiftTipsKey` where TypeId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mecha.db", "select BinData from `GiftTipsKey` where TypeId=?");
	}

	public static GiftTipsKey? GetConfig(int p0TypeId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"GiftTipsKeyByTypeId"}#{p0TypeId}");
			if (configBuffer != null)
			{
				return GiftTipsKey.GetRootAsGiftTipsKey(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TypeId", (object)p0TypeId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TypeId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		GiftTipsKey rootAsGiftTipsKey = GiftTipsKey.GetRootAsGiftTipsKey(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"GiftTipsKeyByTypeId"}#{p0TypeId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGiftTipsKey;
	}
}
