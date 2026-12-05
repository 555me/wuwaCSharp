using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGuideDungeonSetDefineByStrId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_guide_new.db";

	private const string FILE = "y.引导(新).xlsx";

	private const string TABLE = "GuideDungeonSetDefine";

	private const string COMMAND = "select BinData from `GuideDungeonSetDefine` where StrId=?";

	private const string KEY_PREFIX = "GuideDungeonSetDefineByStrId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGuideDungeonSetDefineByStrId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_guide_new.db"),
			("文件", "y.引导(新).xlsx"),
			("表名", "GuideDungeonSetDefine"),
			("语句", "select BinData from `GuideDungeonSetDefine` where StrId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_guide_new.db", "select BinData from `GuideDungeonSetDefine` where StrId=?");
	}

	public static GuideDungeonSetDefine? GetConfig(string p0StrId, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("GuideDungeonSetDefineByStrId#" + p0StrId);
			if (configBuffer != null)
			{
				return GuideDungeonSetDefine.GetRootAsGuideDungeonSetDefine(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("StrId", (object)p0StrId));
		if (!ConfigCommon.BindString(HandleId, 1, p0StrId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		GuideDungeonSetDefine rootAsGuideDungeonSetDefine = GuideDungeonSetDefine.GetRootAsGuideDungeonSetDefine(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("GuideDungeonSetDefineByStrId#" + p0StrId, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGuideDungeonSetDefine;
	}
}
