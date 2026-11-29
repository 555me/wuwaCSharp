using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhotoMontageBySkinIdAndMainAnimInstanceType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_photograph.db";

	private const string FILE = "p.拍照.xlsx";

	private const string TABLE = "PhotoMontage";

	private const string COMMAND = "select BinData from `PhotoMontage` where SkinId=? And MainAnimInstanceType=?";

	private const string KEY_PREFIX = "PhotoMontageBySkinIdAndMainAnimInstanceType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhotoMontageBySkinIdAndMainAnimInstanceType()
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
			("表名", "PhotoMontage"),
			("语句", "select BinData from `PhotoMontage` where SkinId=? And MainAnimInstanceType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_photograph.db", "select BinData from `PhotoMontage` where SkinId=? And MainAnimInstanceType=?");
	}

	public static IReadOnlyList<PhotoMontage>? GetConfigList(int p0SkinId, int p1MainAnimInstanceType, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhotoMontage> readOnlyList = (IReadOnlyList<PhotoMontage>)ConfigCommon.GetConfig($"{"PhotoMontageBySkinIdAndMainAnimInstanceType"}#{p0SkinId}#{p1MainAnimInstanceType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SkinId", (object)p0SkinId));
		((List<(string, object)>)(object)LogPair).Add(("MainAnimInstanceType", (object)p1MainAnimInstanceType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SkinId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1MainAnimInstanceType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<PhotoMontage> list = new List<PhotoMontage>();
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
			PhotoMontage rootAsPhotoMontage = PhotoMontage.GetRootAsPhotoMontage(new ByteBuffer(array));
			list.Add(rootAsPhotoMontage);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"PhotoMontageBySkinIdAndMainAnimInstanceType"}#{p0SkinId}#{p1MainAnimInstanceType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
