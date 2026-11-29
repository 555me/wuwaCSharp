using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDownLoadVersionByVersion : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_download.db";

	private const string FILE = "b.包体管理.xlsx";

	private const string TABLE = "DownLoadVersion";

	private const string COMMAND = "select BinData from `DownLoadVersion` where Version=?";

	private const string KEY_PREFIX = "DownLoadVersionByVersion";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDownLoadVersionByVersion()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_download.db"),
			("文件", "b.包体管理.xlsx"),
			("表名", "DownLoadVersion"),
			("语句", "select BinData from `DownLoadVersion` where Version=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_download.db", "select BinData from `DownLoadVersion` where Version=?");
	}

	public static DownLoadVersion? GetConfig(int p0Version, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"DownLoadVersionByVersion"}#{p0Version}");
			if (configBuffer != null)
			{
				return DownLoadVersion.GetRootAsDownLoadVersion(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Version", (object)p0Version));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Version, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		DownLoadVersion rootAsDownLoadVersion = DownLoadVersion.GetRootAsDownLoadVersion(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"DownLoadVersionByVersion"}#{p0Version}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsDownLoadVersion;
	}
}
