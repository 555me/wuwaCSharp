using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorDecalPreviewByStickerId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motorstickerip.db";

	private const string FILE = "m.摩托车贴纸活动.xlsx";

	private const string TABLE = "MotorDecalPreview";

	private const string COMMAND = "select BinData from `MotorDecalPreview` where StickerId=?";

	private const string KEY_PREFIX = "MotorDecalPreviewByStickerId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorDecalPreviewByStickerId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_motorstickerip.db"),
			("文件", "m.摩托车贴纸活动.xlsx"),
			("表名", "MotorDecalPreview"),
			("语句", "select BinData from `MotorDecalPreview` where StickerId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motorstickerip.db", "select BinData from `MotorDecalPreview` where StickerId=?");
	}

	public static MotorDecalPreview? GetConfig(int p0StickerId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MotorDecalPreviewByStickerId"}#{p0StickerId}");
			if (configBuffer != null)
			{
				return MotorDecalPreview.GetRootAsMotorDecalPreview(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("StickerId", (object)p0StickerId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0StickerId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		MotorDecalPreview rootAsMotorDecalPreview = MotorDecalPreview.GetRootAsMotorDecalPreview(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MotorDecalPreviewByStickerId"}#{p0StickerId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMotorDecalPreview;
	}
}
