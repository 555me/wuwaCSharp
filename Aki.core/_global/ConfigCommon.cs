using System;
using System.Collections.Generic;
using System.IO;
using CSharpScript.Core.Config;
using CSharpScript.Core.Extensions;
using Google.FlatBuffers;
using UnrealEngine;

public class ConfigCommon : IStaticVariableResetter
{
	private static string? ProjectContentDir;

	private static Dictionary<string, Dictionary<string, int>>? HandleIdMap;

	private static TrimLru<string, ByteBuffer>? LruBuffer;

	private static TrimLru<string, object>? Lru;

	private static Stat? InitDataStatementStat;

	private static Stat? GetLangStatementIdStat;

	private static Stat? BindBigIntStat;

	private static Stat? BindIntStat;

	private static Stat? BindFloatStat;

	private static Stat? BindBoolStat;

	private static Stat? BindStringStat;

	private static Stat? BindFloat64Stat;

	private static Stat? GetValueStat;

	private static Stat? GetValueIntStat;

	public static Stat? AllConfigStatementStat;

	public static bool IsUseDynamicConnectDb;

	static ConfigCommon()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ProjectContentDir = "";
		HandleIdMap = new Dictionary<string, Dictionary<string, int>>();
		LruBuffer = new TrimLru<string, ByteBuffer>(2000);
		Lru = new TrimLru<string, object>(3000);
		InitDataStatementStat = Stat.Create("ConfigCommon.InitDataStatement");
		GetLangStatementIdStat = Stat.Create("ConfigCommon.GetLangStatementId");
		BindBigIntStat = Stat.Create("ConfigCommon.BindBigInt");
		BindIntStat = Stat.Create("ConfigCommon.BindInt");
		BindFloatStat = Stat.Create("ConfigCommon.BindFloat");
		BindBoolStat = Stat.Create("ConfigCommon.BindBool");
		BindStringStat = Stat.Create("ConfigCommon.BindString");
		BindFloat64Stat = Stat.Create("ConfigCommon.BindFloat64Stat");
		GetValueStat = Stat.Create("ConfigCommon.GetValue");
		GetValueIntStat = Stat.Create("ConfigCommon.GetValueInt");
		AllConfigStatementStat = Stat.Create("ConfigCommon.AllConfig");
		IsUseDynamicConnectDb = true;
	}

	public static void ResetStaticDefaultValue()
	{
		ProjectContentDir = null;
		HandleIdMap = null;
		LruBuffer = null;
		Lru = null;
		InitDataStatementStat = null;
		GetLangStatementIdStat = null;
		BindBigIntStat = null;
		BindIntStat = null;
		BindFloatStat = null;
		BindBoolStat = null;
		BindStringStat = null;
		BindFloat64Stat = null;
		GetValueStat = null;
		GetValueIntStat = null;
		AllConfigStatementStat = null;
		IsUseDynamicConnectDb = true;
	}

	public static void SetLruBufferCapacity(int capacity)
	{
		if (LruBuffer != null)
		{
			LruBuffer.Capacity = capacity;
		}
	}

	public static void SetLruCapacity(int capacity)
	{
		if (Lru != null)
		{
			Lru.Capacity = capacity;
		}
	}

	public static void SetDynamicConnectDb(bool isDynamic)
	{
		IsUseDynamicConnectDb = isDynamic;
	}

	public static bool GetDynamicConnectDb()
	{
		return IsUseDynamicConnectDb;
	}

	public static void SaveConfig(string key, object config, int valueSize = 1)
	{
		Lru.Put(key, config, valueSize);
	}

	public static object? GetConfig(string key)
	{
		return Lru.Get(key);
	}

	public static void SaveConfigBuffer(string key, ByteBuffer configBuffer, int valueSize = 1)
	{
		LruBuffer.Put(key, configBuffer, valueSize);
	}

	public static ByteBuffer? GetConfigBuffer(string key)
	{
		return LruBuffer.Get(key);
	}

	public static List<T>? ToList<T>(IReadOnlyList<T>? readonlyArray)
	{
		if (readonlyArray == null)
		{
			return null;
		}
		List<T> list = new List<T>(readonlyArray.Count);
		for (int i = 0; i < readonlyArray.Count; i++)
		{
			list.Add(readonlyArray[i]);
		}
		return list;
	}

	public static string GetProjectContentDir()
	{
		if (string.IsNullOrEmpty(ProjectContentDir))
		{
			ProjectContentDir = UBlueprintPathsLibrary.ProjectContentDir();
		}
		return ProjectContentDir;
	}

	public static int InitDataStatement(int handleId, string dbName, string command)
	{
		if (IsUseDynamicConnectDb)
		{
			return CommonDbConnectManager.InitDataStatement(handleId, dbName, command);
		}
		if (handleId != 0)
		{
			return handleId;
		}
		if (string.IsNullOrEmpty(dbName))
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)2, "dbName为空！请确认该配置表在拆分Db表中是否有正确配置！", default(ReadOnlySpan<(string, object)>));
		}
		string text = Path.Combine(GetProjectContentDir(), "Aki/ConfigDB", dbName);
		int num = ConfigStatementLibSync.CreateStatement(text, command);
		switch (num)
		{
		case -1:
			Log.Instance.Error((ELogModule)13, (ELogAuthor)2, "找不到Db连接", ("path", (object)text));
			break;
		case -2:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("path", text);
			buffer[1] = ("command", command);
			instance.Error((ELogModule)13, (ELogAuthor)2, "创建语句失败", buffer);
			break;
		}
		}
		return num;
	}

	public static int GetLangStatementId(string tableName, string dbName, string command, string culture = "")
	{
		if (IsUseDynamicConnectDb)
		{
			return CommonDbConnectManager.GetLangStatementId(tableName, dbName, command, culture);
		}
		if (string.IsNullOrEmpty(dbName))
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)2, "dbName为空！请确认该配置表在拆分Db表中是否有正确配置！", default(ReadOnlySpan<(string, object)>));
		}
		string text = ((!string.IsNullOrEmpty(culture)) ? culture : LanguageSystem.Instance.PackageLanguage);
		string key = dbName + tableName;
		if (!HandleIdMap.TryGetValue(key, out Dictionary<string, int> value))
		{
			value = new Dictionary<string, int>();
			HandleIdMap[key] = value;
		}
		if (!value.TryGetValue(text, out var value2))
		{
			string text2 = Path.Combine(GetProjectContentDir(), "Aki/ConfigDB/" + text, dbName);
			value2 = ConfigStatementLibSync.CreateStatement(text2, command);
			switch (value2)
			{
			case -1:
				Log.Instance.Error((ELogModule)13, (ELogAuthor)2, "找不到语言表Db连接", ("path", (object)text2));
				break;
			case -2:
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("path", text2);
				buffer[1] = ("command", command);
				instance.Error((ELogModule)13, (ELogAuthor)2, "创建语言表语句失败", buffer);
				break;
			}
			}
			value[text] = value2;
		}
		return value2;
	}

	public static void ClearLangAllStatementId(string tableName, string dbName)
	{
		if (IsUseDynamicConnectDb)
		{
			CommonDbConnectManager.ClearLangAllStatementId(tableName, dbName);
			return;
		}
		string key = dbName + tableName;
		if (HandleIdMap.TryGetValue(key, out Dictionary<string, int> value) && value.Count > 0)
		{
			foreach (int value2 in value.Values)
			{
				UKuroPrepareStatementLib.DestroyStatement(value2);
			}
		}
		HandleIdMap.Remove(key);
	}

	public static bool CheckStatement(int handleId, params LogList<(string, object?)> pairs)
	{
		if (IsUseDynamicConnectDb)
		{
			return CommonDbConnectManager.CheckStatement(handleId, pairs);
		}
		bool result = true;
		string text = "";
		switch (handleId)
		{
		case 0:
			text = "语句未初始化！";
			break;
		case -1:
			text = "找不到该语句的 DB 连接！";
			break;
		case -2:
			text = "语句创建不成功！";
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			result = false;
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, text, pairs);
		}
		return result;
	}

	public static bool BindBigInt(int handleId, int bindingIndex, long value, params LogList<(string, object?)> pairs)
	{
		if (IsUseDynamicConnectDb)
		{
			return CommonDbConnectManager.BindBigInt(handleId, bindingIndex, value, pairs);
		}
		bool flag = UKuroPrepareStatementLib.SetBindingValueBigInt(handleId, bindingIndex, value);
		if (!flag)
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, $"绑定参数 int64 失败 handleId {handleId} bindingIndex {bindingIndex}", pairs);
		}
		return flag;
	}

	public static bool BindInt(int handleId, int bindingIndex, int value, params LogList<(string, object?)> pairs)
	{
		if (IsUseDynamicConnectDb)
		{
			return CommonDbConnectManager.BindInt(handleId, bindingIndex, value, pairs);
		}
		bool flag = UKuroPrepareStatementLib.SetBindingValueInt(handleId, bindingIndex, value);
		if (!flag)
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, $"绑定参数 int32 失败 handleId {handleId} bindingIndex {bindingIndex}", pairs);
		}
		return flag;
	}

	public static bool BindFloat(int handleId, int bindingIndex, float value, params LogList<(string, object?)> pairs)
	{
		if (IsUseDynamicConnectDb)
		{
			return CommonDbConnectManager.BindFloat(handleId, bindingIndex, value, pairs);
		}
		bool flag = UKuroPrepareStatementLib.SetBindingValueFloat(handleId, bindingIndex, value);
		if (!flag)
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, $"绑定参数 float 失败 handleId {handleId} bindingIndex {bindingIndex}", pairs);
		}
		return flag;
	}

	public static bool BindFloat64(int handleId, int bindingIndex, double value, params LogList<(string, object?)> pairs)
	{
		if (IsUseDynamicConnectDb)
		{
			return CommonDbConnectManager.BindFloat64(handleId, bindingIndex, value, pairs);
		}
		bool flag = UKuroPrepareStatementLib.SetBindingValueFloat64(handleId, bindingIndex, value);
		if (!flag)
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)63, $"绑定参数 float64 失败 handleId {handleId} bindingIndex {bindingIndex}", pairs);
		}
		return flag;
	}

	public static bool BindBool(int handleId, int bindingIndex, bool value, params LogList<(string, object?)> pairs)
	{
		if (IsUseDynamicConnectDb)
		{
			return CommonDbConnectManager.BindBool(handleId, bindingIndex, value, pairs);
		}
		bool flag = UKuroPrepareStatementLib.SetBindingValueBool(handleId, bindingIndex, value);
		if (!flag)
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, $"绑定参数 bool 失败 handleId {handleId} bindingIndex {bindingIndex}", pairs);
		}
		return flag;
	}

	public static bool BindString(int handleId, int bindingIndex, string value, params LogList<(string, object?)> pairs)
	{
		if (IsUseDynamicConnectDb)
		{
			return CommonDbConnectManager.BindString(handleId, bindingIndex, value, pairs);
		}
		bool flag = UKuroPrepareStatementLib.SetBindingValueString(handleId, bindingIndex, value);
		if (!flag)
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, $"绑定参数 string 失败 handleId {handleId} bindingIndex {bindingIndex}", pairs);
		}
		return flag;
	}

	public static void ClearBind(int handleId)
	{
		if (IsUseDynamicConnectDb)
		{
			CommonDbConnectManager.ClearBind(handleId);
		}
		else
		{
			UKuroPrepareStatementLib.ClearBindings(handleId);
		}
	}

	public static bool Reset(int handleId, params LogList<(string, object?)> pairs)
	{
		if (IsUseDynamicConnectDb)
		{
			return CommonDbConnectManager.Reset(handleId, pairs);
		}
		bool flag = UKuroPrepareStatementLib.Reset(handleId);
		if (!flag)
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, $"重置语句失败！ handleId {handleId}", pairs);
		}
		return flag;
	}

	public static int Step(int handleId, bool errZero = false, params LogList<(string, object?)> pairs)
	{
		if (IsUseDynamicConnectDb)
		{
			return CommonDbConnectManager.Step(handleId, errZero, pairs);
		}
		int num = UKuroPrepareStatementLib.Step(handleId);
		string value = "";
		switch (num)
		{
		case 0:
			value = (errZero ? "配置表中没有该数据，请确认该问题，或修改为合理的查询！" : null);
			break;
		case -1:
			value = "找不到创建的语句，确认语句是否已调用过销毁，但业务还持有着句柄！";
			break;
		case -2:
			value = "创建的语句无效或已被释放！";
			break;
		case -3:
			value = "事务繁忙中，查询失败！";
			break;
		case -4:
			value = "执行查询出错！";
			break;
		}
		if (!string.IsNullOrEmpty(value))
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, $"{value} handleId {handleId}", pairs);
		}
		return num;
	}

	public static (bool, byte[]?) GetValue(int handleId, int columnIndex, params LogList<(string, object?)> pairs)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (IsUseDynamicConnectDb)
		{
			return CommonDbConnectManager.GetValue(handleId, columnIndex, pairs);
		}
		FArrayBuffer val = default;
		bool columnValueBytes = UKuroPrepareStatementLib.GetColumnValueBytes(handleId, columnIndex, ref val);
		if (!columnValueBytes)
		{
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)2, $"获取配置表字段数值出错 handleId {handleId}", pairs);
		}
		byte[] item = (columnValueBytes ? ArrayBufferExtension.ToByteArray(val) : null);
		return (columnValueBytes, item);
	}

	public static (bool, int?) GetValueInt(int handleId, int columnIndex, params LogList<(string, object?)> pairs)
	{
		if (IsUseDynamicConnectDb)
		{
			return CommonDbConnectManager.GetValueInt(handleId, columnIndex, pairs);
		}
		int num = 0;
		bool columnValueInt = UKuroPrepareStatementLib.GetColumnValueInt32(handleId, columnIndex, ref num);
		if (!columnValueInt)
		{
			((List<(string, object)>)(object)pairs).Add(("handleId", (object)handleId));
			Log.Instance.ErrorWithLogList((ELogModule)13, (ELogAuthor)63, "获取配置表int字段数值出错", pairs);
		}
		int value = (columnValueInt ? num : 0);
		return (columnValueInt, value);
	}

	public static void CloseAllConnection()
	{
		if (IsUseDynamicConnectDb)
		{
			CommonDbConnectManager.CloseAllConnection();
		}
		else
		{
			ConfigStatementLibSync.CloseAllConnection();
		}
	}
}
