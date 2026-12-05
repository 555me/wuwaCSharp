using System;
using System.Collections.Generic;
using CSharpScript.Core.Extensions;
using UnrealEngine;

namespace CSharpScript.Core.Config;

public class CommonDbConnectManager : IStaticVariableResetter
{
	private static readonly int DB_CONNECT_LRU_SIZE;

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

	private static int IncrementId;

	private static Dictionary<string, Dictionary<string, int>>? HandleIdMap;

	private static Dictionary<int, CommonDbData>? CommonDbDataMap;

	private static Lru<int, ConnectDbObject>? DbConnectLru;

	public static Func<CommonDbData, bool>? EditorCheckDbReconnectCreated;

	static CommonDbConnectManager()
	{
		DB_CONNECT_LRU_SIZE = 200;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private static int CreateIncrementId()
	{
		return ++IncrementId;
	}

	private static ConnectDbObject LruCreator(int incrementId)
	{
		if (CommonDbDataMap.TryGetValue(incrementId, out CommonDbData value))
		{
			ConnectDbObject connectDbObject = new ConnectDbObject();
			connectDbObject.ConnectStatement(value);
			return connectDbObject;
		}
		throw new Exception($"创建 ConnectDbObject失败, incrementId:{incrementId}，可能是没有执行InitConnectDbData");
	}

	private static void LruClearer(ConnectDbObject data)
	{
		data.DisConnectStatement();
	}

	private static ConnectDbObject? CreateOrGetConnectDbObject(int incrementId)
	{
		ConnectDbObject connectDbObject = DbConnectLru.Get(incrementId);
		if (connectDbObject == null)
		{
			if (EditorCheckDbReconnectCreated != null && CommonDbDataMap.TryGetValue(incrementId, out CommonDbData value) && EditorCheckDbReconnectCreated(value))
			{
				Log.Instance.Warn((ELogModule)14, (ELogAuthor)111, "[EditorCheckDbReconnectCreated] 编辑器检查阻止Db重连", ("dbName", (object)value.DbName));
				return null;
			}
			connectDbObject = DbConnectLru.Create(incrementId);
		}
		DbConnectLru.Put(connectDbObject);
		return connectDbObject;
	}

	private static CommonDbData InitConnectDbData(string dbName, string command, string culture)
	{
		int num = CreateIncrementId();
		CommonDbData commonDbData = new CommonDbData(num, dbName, command, culture);
		CommonDbDataMap[num] = commonDbData;
		return commonDbData;
	}

	public static int InitDataStatement(int incrementId, string dbName, string command)
	{
		if (incrementId != 0)
		{
			return incrementId;
		}
		if (string.IsNullOrEmpty(dbName))
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "dbName为空！请确认该配置表在拆分Db表中是否有正确配置！", default(ReadOnlySpan<(string, object)>));
		}
		return InitConnectDbData(dbName, command, string.Empty).IncrementId;
	}

	public static int GetLangStatementId(string tableName, string dbName, string command, string culture = "")
	{
		if (string.IsNullOrEmpty(dbName))
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "dbName为空！请确认该配置表在拆分Db表中是否有正确配置！", default(ReadOnlySpan<(string, object)>));
		}
		string text = ((!string.IsNullOrEmpty(culture)) ? culture : LanguageSystem.Instance.PackageLanguage);
		string key = dbName + tableName;
		if (!HandleIdMap.TryGetValue(key, out Dictionary<string, int> value))
		{
			value = new Dictionary<string, int>();
			HandleIdMap[key] = value;
		}
		if (value.TryGetValue(text, out var value2))
		{
			return value2;
		}
		CommonDbData commonDbData = InitConnectDbData(dbName, command, text);
		int incrementId = commonDbData.IncrementId;
		ConnectDbObject connectDbObject = CreateOrGetConnectDbObject(commonDbData.IncrementId);
		if (connectDbObject == null)
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "创建Db连接对象失败", ("dbName", (object)dbName));
			return incrementId;
		}
		switch (connectDbObject.HandleId)
		{
		case -1:
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "找不到语言表Db连接", ("dbName", (object)dbName));
			break;
		case -2:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("dbName", dbName);
			buffer[1] = ("command", command);
			instance.Error((ELogModule)14, (ELogAuthor)10, "创建语言表语句失败", buffer);
			break;
		}
		}
		value[text] = incrementId;
		return incrementId;
	}

	public static void ClearLangAllStatementId(string tableName, string dbName)
	{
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

	public static bool CheckStatement(int incrementId, params LogList<(string, object?)> pairs)
	{
		string text = string.Empty;
		bool result = true;
		if (incrementId <= 0)
		{
			text = "未调用InitDataStatement进行初始化";
		}
		else
		{
			ConnectDbObject connectDbObject = CreateOrGetConnectDbObject(incrementId);
			if (connectDbObject == null)
			{
				Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "[CheckStatement]未调用InitDataStatement进行初始化", default(ReadOnlySpan<(string, object)>));
				return false;
			}
			switch (connectDbObject.HandleId)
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
		}
		if (!string.IsNullOrEmpty(text))
		{
			result = false;
			Log.Instance.ErrorWithLogList((ELogModule)14, (ELogAuthor)10, text, pairs);
		}
		return result;
	}

	public static bool BindBigInt(int incrementId, int bindingIndex, long value, params LogList<(string, object?)> pairs)
	{
		ConnectDbObject connectDbObject = CreateOrGetConnectDbObject(incrementId);
		if (connectDbObject == null)
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "[BindBigInt]未调用InitDataStatement进行初始化", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int handleId = connectDbObject.HandleId;
		bool flag = UKuroPrepareStatementLib.SetBindingValueBigInt(handleId, bindingIndex, value);
		if (!flag)
		{
			((List<(string, object)>)(object)pairs).Add(("handleId", (object)handleId));
			((List<(string, object)>)(object)pairs).Add(("bindingIndex", (object)bindingIndex));
			((List<(string, object)>)(object)pairs).Add(("value", (object)value));
			Log.Instance.ErrorWithLogList((ELogModule)14, (ELogAuthor)10, "绑定参数 int64 失败", pairs);
		}
		return flag;
	}

	public static bool BindInt(int incrementId, int bindingIndex, int value, params LogList<(string, object?)> pairs)
	{
		ConnectDbObject connectDbObject = CreateOrGetConnectDbObject(incrementId);
		if (connectDbObject == null)
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "[BindInt]未调用InitDataStatement进行初始化", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int handleId = connectDbObject.HandleId;
		bool flag = UKuroPrepareStatementLib.SetBindingValueInt(handleId, bindingIndex, value);
		if (!flag)
		{
			((List<(string, object)>)(object)pairs).Add(("handleId", (object)handleId));
			((List<(string, object)>)(object)pairs).Add(("bindingIndex", (object)bindingIndex));
			((List<(string, object)>)(object)pairs).Add(("value", (object)value));
			Log.Instance.ErrorWithLogList((ELogModule)14, (ELogAuthor)10, "绑定参数 int32 失败", pairs);
		}
		return flag;
	}

	public static bool BindFloat(int incrementId, int bindingIndex, float value, params LogList<(string, object?)> pairs)
	{
		ConnectDbObject connectDbObject = CreateOrGetConnectDbObject(incrementId);
		if (connectDbObject == null)
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "[BindFloat]未调用InitDataStatement进行初始化", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int handleId = connectDbObject.HandleId;
		bool flag = UKuroPrepareStatementLib.SetBindingValueFloat(handleId, bindingIndex, value);
		if (!flag)
		{
			((List<(string, object)>)(object)pairs).Add(("handleId", (object)handleId));
			((List<(string, object)>)(object)pairs).Add(("bindingIndex", (object)bindingIndex));
			((List<(string, object)>)(object)pairs).Add(("value", (object)value));
			Log.Instance.ErrorWithLogList((ELogModule)14, (ELogAuthor)10, "绑定参数 float 失败", pairs);
		}
		return flag;
	}

	public static bool BindFloat64(int incrementId, int bindingIndex, double value, params LogList<(string, object?)> pairs)
	{
		ConnectDbObject connectDbObject = CreateOrGetConnectDbObject(incrementId);
		if (connectDbObject == null)
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "[BindFloat64]未调用InitDataStatement进行初始化", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int handleId = connectDbObject.HandleId;
		bool flag = UKuroPrepareStatementLib.SetBindingValueFloat64(handleId, bindingIndex, value);
		if (!flag)
		{
			((List<(string, object)>)(object)pairs).Add(("handleId", (object)handleId));
			((List<(string, object)>)(object)pairs).Add(("bindingIndex", (object)bindingIndex));
			((List<(string, object)>)(object)pairs).Add(("value", (object)value));
			Log.Instance.ErrorWithLogList((ELogModule)14, (ELogAuthor)10, "绑定参数 float64 失败", pairs);
		}
		return flag;
	}

	public static bool BindBool(int incrementId, int bindingIndex, bool value, params LogList<(string, object?)> pairs)
	{
		ConnectDbObject connectDbObject = CreateOrGetConnectDbObject(incrementId);
		if (connectDbObject == null)
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "[BindBool]未调用InitDataStatement进行初始化", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int handleId = connectDbObject.HandleId;
		bool flag = UKuroPrepareStatementLib.SetBindingValueBool(handleId, bindingIndex, value);
		if (!flag)
		{
			((List<(string, object)>)(object)pairs).Add(("handleId", (object)handleId));
			((List<(string, object)>)(object)pairs).Add(("bindingIndex", (object)bindingIndex));
			((List<(string, object)>)(object)pairs).Add(("value", (object)value));
			Log.Instance.ErrorWithLogList((ELogModule)14, (ELogAuthor)10, "绑定参数 bool 失败", pairs);
		}
		return flag;
	}

	public static bool BindString(int incrementId, int bindingIndex, string value, params LogList<(string, object?)> pairs)
	{
		ConnectDbObject connectDbObject = CreateOrGetConnectDbObject(incrementId);
		if (connectDbObject == null)
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "[BindString]未调用InitDataStatement进行初始化", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int handleId = connectDbObject.HandleId;
		bool flag = UKuroPrepareStatementLib.SetBindingValueString(handleId, bindingIndex, value);
		if (!flag)
		{
			((List<(string, object)>)(object)pairs).Add(("handleId", (object)handleId));
			((List<(string, object)>)(object)pairs).Add(("bindingIndex", (object)bindingIndex));
			((List<(string, object)>)(object)pairs).Add(("value", (object)value));
			Log.Instance.ErrorWithLogList((ELogModule)14, (ELogAuthor)10, "绑定参数 string 失败", pairs);
		}
		return flag;
	}

	public static bool Reset(int incrementId, params LogList<(string, object?)> pairs)
	{
		ConnectDbObject connectDbObject = CreateOrGetConnectDbObject(incrementId);
		if (connectDbObject == null)
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "[Reset]未调用InitDataStatement进行初始化", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int handleId = connectDbObject.HandleId;
		bool flag = UKuroPrepareStatementLib.Reset(handleId);
		if (!flag)
		{
			((List<(string, object)>)(object)pairs).Add(("handleId", (object)handleId));
			Log.Instance.ErrorWithLogList((ELogModule)14, (ELogAuthor)10, "重置语句失败！", pairs);
		}
		return flag;
	}

	public static int Step(int incrementId, bool errZero = false, params LogList<(string, object?)> pairs)
	{
		ConnectDbObject connectDbObject = CreateOrGetConnectDbObject(incrementId);
		if (connectDbObject == null)
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "[Step]未调用InitDataStatement进行初始化", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		int handleId = connectDbObject.HandleId;
		int num = UKuroPrepareStatementLib.Step(handleId);
		string text = null;
		switch (num)
		{
		case 0:
			text = (errZero ? "配置表中没有该数据，请确认该问题，或修改为合理的查询！" : null);
			break;
		case -1:
			text = "找不到创建的语句，确认语句是否已调用过销毁，但业务还持有着句柄！";
			break;
		case -2:
			text = "创建的语句无效或已被释放！";
			break;
		case -3:
			text = "事务繁忙中，查询失败！";
			break;
		case -4:
			text = "执行查询出错！";
			break;
		}
		if (text != null)
		{
			((List<(string, object)>)(object)pairs).Add(("handleId", (object)handleId));
			Log.Instance.ErrorWithLogList((ELogModule)14, (ELogAuthor)10, text, pairs);
		}
		return num;
	}

	public static (bool, byte[]?) GetValue(int incrementId, int columnIndex, params LogList<(string, object?)> pairs)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		ConnectDbObject? connectDbObject = CreateOrGetConnectDbObject(incrementId);
		if (connectDbObject == null)
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "[GetValue]未调用InitDataStatement进行初始化", default(ReadOnlySpan<(string, object)>));
			throw new Exception($"CommonDbConnectManager->GetValue失败, incrementId:{incrementId}，columnIndex:{columnIndex} 未调用InitDataStatement进行初始化");
		}
		int handleId = connectDbObject.HandleId;
		FArrayBuffer val = default;
		bool columnValueBytes = UKuroPrepareStatementLib.GetColumnValueBytes(handleId, columnIndex, ref val);
		if (!columnValueBytes)
		{
			((List<(string, object)>)(object)pairs).Add(("handleId", (object)handleId));
			Log.Instance.ErrorWithLogList((ELogModule)14, (ELogAuthor)10, "获取配置表字段数值出错", pairs);
		}
		byte[] item = (columnValueBytes ? ArrayBufferExtension.ToByteArray(val) : null);
		return (columnValueBytes, item);
	}

	public static (bool, int?) GetValueInt(int incrementId, int columnIndex, params LogList<(string, object?)> pairs)
	{
		ConnectDbObject connectDbObject = CreateOrGetConnectDbObject(incrementId);
		if (connectDbObject == null)
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "[GetValueInt]未调用InitDataStatement进行初始化", default(ReadOnlySpan<(string, object)>));
			return (false, null);
		}
		int handleId = connectDbObject.HandleId;
		int num = 0;
		bool columnValueInt = UKuroPrepareStatementLib.GetColumnValueInt32(handleId, columnIndex, ref num);
		if (!columnValueInt)
		{
			((List<(string, object)>)(object)pairs).Add(("handleId", (object)handleId));
			Log.Instance.ErrorWithLogList((ELogModule)14, (ELogAuthor)63, "获取配置表int字段数值出错", pairs);
		}
		int value = (columnValueInt ? num : 0);
		return (columnValueInt, value);
	}

	public static void ClearBind(int incrementId)
	{
		ConnectDbObject connectDbObject = DbConnectLru.Get(incrementId);
		if (connectDbObject != null)
		{
			connectDbObject.DisConnectStatement();
		}
		else
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)10, "[ClearBind]未调用InitDataStatement进行初始化", default(ReadOnlySpan<(string, object)>));
		}
	}

	public static bool UnloadDb(string dbName)
	{
		bool flag = false;
		int num = 0;
		string text = NormalizeDbName(dbName);
		foreach (KeyValuePair<int, CommonDbData> item in CommonDbDataMap)
		{
			if (NormalizeDbName(item.Value.DbName) == text)
			{
				ConnectDbObject connectDbObject = DbConnectLru.Get(item.Key);
				if (connectDbObject != null)
				{
					num++;
					flag = DbConnectLru.RemoveExternal(connectDbObject);
					connectDbObject.DisConnectStatement();
				}
			}
		}
		if (flag)
		{
			Log.Instance.Info((ELogModule)14, (ELogAuthor)111, "卸载数据库成功", ("dbName", (object)dbName));
		}
		else if (num == 0)
		{
			Log.Instance.Info((ELogModule)14, (ELogAuthor)111, "未找到可卸载的数据库连接", ("dbName", (object)dbName));
		}
		else
		{
			Log.Instance.Error((ELogModule)14, (ELogAuthor)111, "卸载数据库失败", ("dbName", (object)dbName));
		}
		return flag;
	}

	public static void CloseAllConnection()
	{
		Log.Instance.Info((ELogModule)14, (ELogAuthor)10, "[CloseAllConnection]关闭所有Db连接", default(ReadOnlySpan<(string, object)>));
		DbConnectLru.Clear();
		HandleIdMap.Clear();
		CommonDbDataMap.Clear();
		ConfigStatementLibSync.CloseAllConnection();
	}

	public static void LogConnection()
	{
		int size = DbConnectLru.Size;
		Log.Instance.Info((ELogModule)14, (ELogAuthor)10, "[LogConnection]连接Db数量", ("connectionCount", (object)size));
	}

	public static void DynamicChangeLruCapacity(int capacity)
	{
		DbConnectLru.Capacity = capacity;
		Log.Instance.Info((ELogModule)14, (ELogAuthor)10, "[DynamicChangeLruCapacity]修改Db连接LRU容量", ("capacity", (object)capacity));
	}

	private static string NormalizeDbName(string dbName)
	{
		return dbName.Trim().ToLowerInvariant();
	}

	public static void CreateStaticDefaultValue()
	{
		InitDataStatementStat = Stat.Create("CommonDbConnectManager.InitDataStatement");
		GetLangStatementIdStat = Stat.Create("CommonDbConnectManager.GetLangStatementId");
		BindBigIntStat = Stat.Create("CommonDbConnectManager.BindBigInt");
		BindIntStat = Stat.Create("CommonDbConnectManager.BindInt");
		BindFloatStat = Stat.Create("CommonDbConnectManager.BindFloat");
		BindBoolStat = Stat.Create("CommonDbConnectManager.BindBool");
		BindStringStat = Stat.Create("CommonDbConnectManager.BindString");
		BindFloat64Stat = Stat.Create("CommonDbConnectManager.BindFloat64Stat");
		GetValueStat = Stat.Create("CommonDbConnectManager.GetValue");
		GetValueIntStat = Stat.Create("CommonDbConnectManager.GetValueInt");
		IncrementId = 0;
		HandleIdMap = new Dictionary<string, Dictionary<string, int>>();
		CommonDbDataMap = new Dictionary<int, CommonDbData>();
		EditorCheckDbReconnectCreated = null;
		DbConnectLru = new Lru<int, ConnectDbObject>(DB_CONNECT_LRU_SIZE, LruCreator, LruClearer);
	}

	public static void ResetStaticDefaultValue()
	{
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
		IncrementId = 0;
		HandleIdMap = null;
		CommonDbDataMap = null;
		EditorCheckDbReconnectCreated = null;
		DbConnectLru = null;
	}
}
