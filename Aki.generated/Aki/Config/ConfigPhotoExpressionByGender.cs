using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhotoExpressionByGender : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_photonew.db";

	private const string FILE = "p.拍照新.xlsx";

	private const string TABLE = "PhotoExpression";

	private const string COMMAND = "select BinData from `PhotoExpression` where Gender=?";

	private const string KEY_PREFIX = "PhotoExpressionByGender";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhotoExpressionByGender()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_photonew.db"),
			("文件", "p.拍照新.xlsx"),
			("表名", "PhotoExpression"),
			("语句", "select BinData from `PhotoExpression` where Gender=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_photonew.db", "select BinData from `PhotoExpression` where Gender=?");
	}

	public static IReadOnlyList<PhotoExpression>? GetConfigList(int p0Gender, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhotoExpression> readOnlyList = (IReadOnlyList<PhotoExpression>)ConfigCommon.GetConfig($"{"PhotoExpressionByGender"}#{p0Gender}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Gender", (object)p0Gender));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Gender, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<PhotoExpression> list = new List<PhotoExpression>();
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
			PhotoExpression rootAsPhotoExpression = PhotoExpression.GetRootAsPhotoExpression(new ByteBuffer(array));
			list.Add(rootAsPhotoExpression);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"PhotoExpressionByGender"}#{p0Gender}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
