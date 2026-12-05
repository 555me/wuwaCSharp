using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhotoSetupByValueType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_photograph.db";

	private const string FILE = "p.拍照.xlsx";

	private const string TABLE = "PhotoSetup";

	private const string COMMAND = "select BinData from `PhotoSetup` where ValueType=?";

	private const string KEY_PREFIX = "PhotoSetupByValueType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhotoSetupByValueType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_photograph.db"),
			("文件", "p.拍照.xlsx"),
			("表名", "PhotoSetup"),
			("语句", "select BinData from `PhotoSetup` where ValueType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_photograph.db", "select BinData from `PhotoSetup` where ValueType=?");
	}

	public static PhotoSetup? GetConfig(int p0ValueType, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"PhotoSetupByValueType"}#{p0ValueType}");
			if (configBuffer != null)
			{
				return PhotoSetup.GetRootAsPhotoSetup(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ValueType", (object)p0ValueType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ValueType, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PhotoSetup rootAsPhotoSetup = PhotoSetup.GetRootAsPhotoSetup(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"PhotoSetupByValueType"}#{p0ValueType}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPhotoSetup;
	}
}
