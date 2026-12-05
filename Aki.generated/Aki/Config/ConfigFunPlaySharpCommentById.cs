using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFunPlaySharpCommentById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_activityfunplay.db";

	private const string FILE = "q.趣味玩法活动.xlsx";

	private const string TABLE = "FunPlaySharpComment";

	private const string COMMAND = "select BinData from `FunPlaySharpComment` where CommentId=?";

	private const string KEY_PREFIX = "FunPlaySharpCommentById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFunPlaySharpCommentById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_activityfunplay.db"),
			("文件", "q.趣味玩法活动.xlsx"),
			("表名", "FunPlaySharpComment"),
			("语句", "select BinData from `FunPlaySharpComment` where CommentId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_activityfunplay.db", "select BinData from `FunPlaySharpComment` where CommentId=?");
	}

	public static FunPlaySharpComment? GetConfig(int p0CommentId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"FunPlaySharpCommentById"}#{p0CommentId}");
			if (configBuffer != null)
			{
				return FunPlaySharpComment.GetRootAsFunPlaySharpComment(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CommentId", (object)p0CommentId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0CommentId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		FunPlaySharpComment rootAsFunPlaySharpComment = FunPlaySharpComment.GetRootAsFunPlaySharpComment(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"FunPlaySharpCommentById"}#{p0CommentId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFunPlaySharpComment;
	}
}
