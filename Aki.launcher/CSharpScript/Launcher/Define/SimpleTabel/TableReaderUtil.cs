using System;
using System.Collections.Generic;
using CSharpScript.Core.Extensions;
using CSharpScript.Typing;
using Google.FlatBuffers;
using UnrealEngine;

namespace CSharpScript.Launcher.Define.SimpleTabel;

public class TableReaderUtil : IStaticVariableResetter
{
	private static Dictionary<int, int> ArrayCapacityObject;

	private static Func<object> ArrayElementInitFunc;

	private const string CommonConfigDb = "db_common_param.db";

	private const string CommonConfigTableName = "CommonParam";

	static TableReaderUtil()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public static T[] ReadArray<T>(int fieldOffset, ByteBuffer byteBuffer, int bbPos, Func<ByteBuffer, int, T> readItemFunc) where T : struct
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		Table val = new Table(bbPos, byteBuffer);
		return val.__vector_as_array<T>(fieldOffset) ?? Array.Empty<T>();
	}

	public static int GetIntFromCommonConfig(string key, int defaultValue)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		string text = KuroApplication.ProjectContentDir() + "Aki/ConfigDB/db_common_param.db";
		UKuroSqliteResultSet val = new UKuroSqliteResultSet();
		string text2 = $"select BinData from `{"CommonParam"}` where KeyName = '{key}'";
		try
		{
			if (!UKuroSqliteLibrary.Query(text, text2, val) || !val.HasValue())
			{
				LauncherLog.Instance.Error("查询CommonParam失败", ("key", (object)key));
				return defaultValue;
			}
			FArrayBuffer val2 = default;
			if (!val.GetBytes("BinData", ref val2))
			{
				LauncherLog.Instance.Error("获取CommonParam数据字段失败，没有BinData字段", default(ReadOnlySpan<(string, object)>));
				return defaultValue;
			}
			if (val2.Length < 4)
			{
				return defaultValue;
			}
			return BitConverter.ToInt32(ArrayBufferExtension.ToByteArray(val2), 0);
		}
		finally
		{
			val.Release();
		}
	}

	public static void CreateStaticDefaultValue()
	{
		ArrayCapacityObject = new Dictionary<int, int>();
		ArrayElementInitFunc = () => 0;
	}

	public static void ResetStaticDefaultValue()
	{
		ArrayCapacityObject = null;
		ArrayElementInitFunc = null;
	}
}
