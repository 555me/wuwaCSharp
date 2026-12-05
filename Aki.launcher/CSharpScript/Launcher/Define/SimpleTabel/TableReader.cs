using System;
using System.Collections.Generic;
using CSharpScript.Core.Extensions;
using CSharpScript.Typing;
using Google.FlatBuffers;
using UnrealEngine;

namespace CSharpScript.Launcher.Define.SimpleTabel;

public abstract class TableReader<T> where T : TableBaseRow
{
	protected List<T> Rows = new List<T>();

	protected Dictionary<object, T> RowMap = new Dictionary<object, T>();

	protected abstract string GetTableName();

	protected abstract string GetDbFile();

	protected abstract string GetIdString();

	private string GetDbPath()
	{
		return KuroApplication.ProjectContentDir() + "Aki/ConfigDB/" + GetDbFile();
	}

	public T? GetById(int id)
	{
		if (RowMap.TryGetValue(id, out var value))
		{
			return value;
		}
		return LoadFromDbById(id, id.ToString());
	}

	public T? GetById(string id)
	{
		if (RowMap.TryGetValue(id, out var value))
		{
			return value;
		}
		return LoadFromDbById(id, id);
	}

	private T? LoadFromDbById(object id, string tempId)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected Obj, but got Unknown
		string text = $"SELECT BinData FROM `{GetTableName()}` WHERE {GetIdString()}={tempId}";
		UKuroSqliteResultSet val = new UKuroSqliteResultSet();
		try
		{
			if (!UKuroSqliteLibrary.Query(GetDbPath(), text, val) || !val.HasValue())
			{
				LauncherLog.Instance.Warn("查询" + GetTableName() + "失败", ("id", (object)tempId));
				return null;
			}
			FArrayBuffer val2 = default;
			if (!val.GetBytes("BinData", ref val2))
			{
				LauncherLog.Instance.Error("获取" + GetTableName() + "数据字段失败，没有BinData字段", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			if (val2.Length == 0L)
			{
				return null;
			}
			T val3 = Parse(new ByteBuffer(ArrayBufferExtension.ToByteArray(val2)));
			if (val3 != null)
			{
				RowMap[id] = val3;
			}
			return val3;
		}
		finally
		{
			val.Release();
		}
	}

	protected List<T> LoadFromDb()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		string text = "SELECT BinData FROM `" + GetTableName() + "`";
		UKuroSqliteResultSet val = new UKuroSqliteResultSet();
		try
		{
			if (!UKuroSqliteLibrary.Query(GetDbPath(), text, val) || !val.HasValue())
			{
				LauncherLog.Instance.Error("查询" + GetTableName() + "失败", default(ReadOnlySpan<(string, object)>));
				return new List<T>();
			}
			List<T> list = new List<T>();
			do
			{
				FArrayBuffer val2 = default;
				if (!val.GetBytes("BinData", ref val2))
				{
					LauncherLog.Instance.Error("获取" + GetTableName() + "数据字段失败，没有BinData字段", default(ReadOnlySpan<(string, object)>));
					return new List<T>();
				}
				if (val2.Length != 0L)
				{
					T val3 = Parse(new ByteBuffer(ArrayBufferExtension.ToByteArray(val2)));
					if (val3 != null)
					{
						list.Add(val3);
						RowMap[val3.GetId()] = val3;
					}
				}
			}
			while (val.MoveToNext());
			return list;
		}
		finally
		{
			val.Release();
		}
	}

	public abstract T Parse(ByteBuffer byteBuffer);

	public List<T> GetAll()
	{
		if (Rows.Count == 0)
		{
			Rows = LoadFromDb();
		}
		return Rows;
	}
}
