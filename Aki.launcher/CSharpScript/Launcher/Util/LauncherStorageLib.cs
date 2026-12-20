using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.Json;
using CSharpScript.Launcher.Util.Json;
using UnrealEngine;

namespace CSharpScript.Launcher.Util;

public class LauncherStorageLib : Singleton
{
	private enum EJournalMode
	{
		Delete,
		Truncate,
		Persist,
		Memory,
		Off
	}

	private const string DBPATH = "LocalStorage/LocalStorage";

	private const string DEVICEDBPATH = "DeviceSaved/DeviceStorage";

	private const string DBSUFFIX = ".db";

	private const string TABLENAME = "LocalStorage";

	private const int DBNUM = 10;

	private const bool USE_THREAD = false;

	private const int SQLITE_ERR = -1;

	private const int SQLITE_NO_DATA = 1;

	private const EJournalMode USE_JOURNAL_MODE = EJournalMode.Persist;

	private string? DbPath;

	private string? DeviceDbPath;

	private bool IsInit;

	private bool IsDbPathLocked;

	private static LauncherStorageLib? _instance;

	public static LauncherStorageLib Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LauncherStorageLib();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private static string GetJournalMode(EJournalMode mode)
	{
		return mode switch
		{
			EJournalMode.Delete => "PRAGMA journal_mode=DELETE", 
			EJournalMode.Truncate => "PRAGMA journal_mode=TRUNCATE", 
			EJournalMode.Persist => "PRAGMA journal_mode=PERSIST", 
			EJournalMode.Memory => "PRAGMA journal_mode=MEMORY", 
			EJournalMode.Off => "PRAGMA journal_mode=OFF", 
			_ => "PRAGMA journal_mode=PERSIST", 
		};
	}

	public void LockDbPath(bool isLockDbPath, string reason)
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("isLockDbPath", isLockDbPath);
		buffer[1] = ("reason", reason);
		instance.Info("[LauncherStorageLib][LockDbPath] 设置锁", buffer);
		IsDbPathLocked = isLockDbPath;
	}

	public void Initialize()
	{
		if (!IsInit)
		{
			IsInit = true;
			InitDbPath();
			OpenOrCreateDb();
		}
	}

	public void Destroy()
	{
	}

	public T? GetGlobal<T>(ELauncherStorageGlobalKey key, T? defaultValue = default(T?))
	{
		string text = CheckAndGetGlobalKeyName(key);
		if (text == null)
		{
			return defaultValue;
		}
		var (flag, text2) = GetValue(text, bIsDeviceDb: false);
		if (!flag)
		{
			return defaultValue;
		}
		if (text2 == null)
		{
			return defaultValue;
		}
		return Decode<T>(text2);
	}

	public bool SetGlobal<T>(ELauncherStorageGlobalKey key, T value)
	{
		string text = CheckAndGetGlobalKeyName(key);
		if (text == null)
		{
			return false;
		}
		if (value == null)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("keyName", text);
			buffer[1] = ("value", value);
			instance.Error("value值非法", buffer);
			return false;
		}
		string text2 = Encode(value);
		if (text2 == null)
		{
			return false;
		}
		return SetValue(text, text2, bIsDeviceDb: false);
	}

	public bool DeleteGlobal(ELauncherStorageGlobalKey key)
	{
		string text = CheckAndGetGlobalKeyName(key);
		if (text == null)
		{
			return false;
		}
		return DeleteKey(text, bIsDeviceDb: false);
	}

	public T? GetDeviceSaved<T>(ELauncherStorageDeviceKey key, T? defaultValue = default(T?))
	{
		string text = CheckAndGetDeviceKeyName(key);
		if (text == null)
		{
			return defaultValue;
		}
		var (flag, text2) = GetValue(text, bIsDeviceDb: true);
		if (!flag)
		{
			return defaultValue;
		}
		if (text2 == null)
		{
			return defaultValue;
		}
		return Decode<T>(text2);
	}

	public bool SetDeviceSaved<T>(ELauncherStorageDeviceKey key, T value)
	{
		string text = CheckAndGetDeviceKeyName(key);
		if (text == null)
		{
			return false;
		}
		if (value == null)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("keyName", text);
			buffer[1] = ("value", value);
			instance.Error("value值非法", buffer);
			return false;
		}
		string text2 = Encode(value);
		if (text2 == null)
		{
			return false;
		}
		return SetValue(text, text2, bIsDeviceDb: true);
	}

	public bool DeleteDeviceSaved(ELauncherStorageDeviceKey key)
	{
		string text = CheckAndGetDeviceKeyName(key);
		if (text == null)
		{
			return false;
		}
		return DeleteKey(text, bIsDeviceDb: true);
	}

	public string? GetDeviceSavedString(string key, string? defaultValue = null)
	{
		if (string.IsNullOrEmpty(key))
		{
			LauncherLog.Instance.Error("key值非法", ("key", (object)key));
			return null;
		}
		var (flag, text) = GetValue(key, bIsDeviceDb: true);
		if (!flag)
		{
			return null;
		}
		if (text == null)
		{
			return defaultValue;
		}
		return Decode<string>(text);
	}

	public bool SetDeviceSavedString(string key, string value)
	{
		if (string.IsNullOrEmpty(key))
		{
			LauncherLog.Instance.Error("key值非法", ("key", (object)key));
			return false;
		}
		if (value == null)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", key);
			buffer[1] = ("value", value);
			instance.Error("value值非法", buffer);
			return false;
		}
		string text = Encode(value);
		if (text == null)
		{
			return false;
		}
		return SetValue(key, text, bIsDeviceDb: true);
	}

	public List<string> GetDeviceSavedKeysEndingWith(string suffix)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		if (string.IsNullOrEmpty(suffix) || suffix.IndexOfAny(new char[3] { '\'', '%', '_' }) >= 0)
		{
			throw new ArgumentException("非法存储键后缀", "suffix");
		}
		List<string> list = new List<string>();
		UKuroSqliteResultSet val = new UKuroSqliteResultSet();
		if (!UKuroSqliteLibrary.Query(DeviceDbPath, $"SELECT key FROM {"LocalStorage"} WHERE key LIKE '%{suffix}'", val))
		{
			throw new InvalidOperationException("读取 Patch 任务索引失败");
		}
		try
		{
			while (val.HasValue())
			{
				string item = "";
				if (!val.GetString("key", ref item))
				{
					throw new InvalidOperationException("读取 Patch 任务 key 失败");
				}
				list.Add(item);
				if (!val.MoveToNext())
				{
					break;
				}
			}
		}
		finally
		{
			val.Release();
		}
		return list;
	}

	public bool DeleteDeviceSavedString(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			LauncherLog.Instance.Error("key值非法", ("key", (object)key));
			return false;
		}
		return DeleteKey(key, bIsDeviceDb: true);
	}

	private void InitDbPath()
	{
		string text = UKuroLauncherLibrary.GameSavedDir();
		if (DbPath == null)
		{
			DbPath = text + "LocalStorage/LocalStorage.db";
		}
		if (DeviceDbPath == null)
		{
			DeviceDbPath = text + "DeviceSaved/DeviceStorage.db";
		}
	}

	private bool OpenOrCreateDb()
	{
		if (!IsDbPathLocked)
		{
			string text = DbPath;
			LauncherLog.Instance.Info("OpenSync", ("dbFilePath", (object)text));
			bool flag = UKuroSqliteLibrary.OpenCreateDB(text, false);
			if (!flag)
			{
				LauncherLog.Instance.Error("打开DB失败！", ("dbFilePath", (object)text));
				for (int i = 2; i <= 10; i++)
				{
					text = UKuroLauncherLibrary.GameSavedDir() + "LocalStorage/LocalStorage" + i + ".db";
					flag = UKuroSqliteLibrary.OpenCreateDB(text, false);
					if (flag)
					{
						DbPath = text;
						break;
					}
				}
				if (!flag)
				{
					LauncherLog.Instance.Error("创建10次DB都失败！", ("dbFilePath", (object)text));
					return false;
				}
			}
			UKuroSqliteLibrary.Execute(text, GetJournalMode(EJournalMode.Persist));
		}
		string text2 = DeviceDbPath;
		LauncherLog.Instance.Info("OpenSync", ("deviceDbPath", (object)text2));
		bool flag2 = UKuroSqliteLibrary.OpenCreateDB(text2, false);
		if (!flag2)
		{
			LauncherLog.Instance.Error("打开DB失败！", ("deviceDbPath", (object)text2));
			for (int j = 2; j <= 10; j++)
			{
				text2 = UKuroLauncherLibrary.GameSavedDir() + "DeviceSaved/DeviceStorage" + j + ".db";
				flag2 = UKuroSqliteLibrary.OpenCreateDB(text2, false);
				if (flag2)
				{
					DeviceDbPath = text2;
					break;
				}
			}
			if (!flag2)
			{
				LauncherLog.Instance.Error("创建10次DB都失败！", ("deviceDbPath", (object)text2));
				return false;
			}
		}
		UKuroSqliteLibrary.Execute(text2, GetJournalMode(EJournalMode.Persist));
		return CreateTable();
	}

	private bool CreateTable()
	{
		string text = "create table if not exists LocalStorage(key text primary key not null , value text not null)";
		if (!IsDbPathLocked && !UKuroSqliteLibrary.Execute(DbPath, text))
		{
			LauncherLog.Instance.Error("创建DbTable失败！", ("command", (object)text));
		}
		bool flag = UKuroSqliteLibrary.Execute(DeviceDbPath, text);
		if (!flag)
		{
			LauncherLog.Instance.Error("创建DeviceDbTable失败！", ("command", (object)text));
		}
		return flag;
	}

	private (bool success, string? value) GetValue(string keyName, bool bIsDeviceDb)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		if (!bIsDeviceDb && IsDbPathLocked)
		{
			LauncherLog.Instance.Info("[LauncherStorageLib][LockDbPath] 获取默认值", ("keyName", (object)keyName));
			return (success: true, value: null);
		}
		string? text = (bIsDeviceDb ? DeviceDbPath : DbPath);
		string text2 = $"SELECT value FROM {"LocalStorage"} WHERE key ='{keyName}'";
		UKuroSqliteResultSet val = new UKuroSqliteResultSet();
		if (!UKuroSqliteLibrary.Query(text, text2, val))
		{
			return (success: false, value: null);
		}
		if (!val.HasValue())
		{
			val.Release();
			return (success: true, value: null);
		}
		string item = "";
		if (!val.GetString("value", ref item))
		{
			val.Release();
			return (success: true, value: null);
		}
		val.Release();
		return (success: true, value: item);
	}

	private bool SetValue(string keyName, string value, bool bIsDeviceDb)
	{
		if (!bIsDeviceDb && IsDbPathLocked)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("keyName", keyName);
			buffer[1] = ("value", value);
			instance.Info("[LauncherStorageLib][LockDbPath] 跳过设置值", buffer);
			return true;
		}
		string text = (bIsDeviceDb ? DeviceDbPath : DbPath);
		string value2 = value.Replace("'", "''");
		string text2 = $"insert into {"LocalStorage"} (key,value) values('{keyName}' , '{value2}') on CONFLICT(key) do update set value = '{value2}'";
		return UKuroSqliteLibrary.Execute(text, text2);
	}

	private bool DeleteKey(string key, bool bIsDeviceDb)
	{
		if (!bIsDeviceDb && IsDbPathLocked)
		{
			LauncherLog.Instance.Info("[LauncherStorageLib][LockDbPath] 跳过删除值", ("key", (object)key));
			return true;
		}
		string text = (bIsDeviceDb ? DeviceDbPath : DbPath);
		string text2 = $"delete from {"LocalStorage"} where key = '{key}'";
		return UKuroSqliteLibrary.Execute(text, text2);
	}

	private string? CheckAndGetGlobalKeyName(ELauncherStorageGlobalKey key)
	{
		string text = key.ToString();
		if (string.IsNullOrEmpty(text))
		{
			LauncherLog.Instance.Error("keyName值非法", ("key", (object)key));
			return null;
		}
		return text;
	}

	private string? CheckAndGetDeviceKeyName(ELauncherStorageDeviceKey key)
	{
		string text = key.ToString();
		if (string.IsNullOrEmpty(text))
		{
			LauncherLog.Instance.Error("keyName值非法", ("key", (object)key));
			return null;
		}
		return text;
	}

	private static string? Encode<T>(T value)
	{
		try
		{
			JsonSerializerOptions serializerOptions = LauncherJsonSettings.GetSerializerOptions<T>();
			return JsonSerializer.Serialize(value, serializerOptions);
		}
		catch (Exception ex)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("value", value);
			buffer[1] = ("error", ex.Message);
			buffer[2] = ("type", typeof(T).Name);
			instance.ErrorWithStack("序列化异常", ex, buffer);
		}
		return null;
	}

	private static T? Decode<T>(string text)
	{
		try
		{
			LauncherLog.Instance.Debug("反序列化", ("text", (object)text));
			JsonSerializerOptions serializerOptions = LauncherJsonSettings.GetSerializerOptions<T>();
			return JsonSerializer.Deserialize<T>(text, serializerOptions);
		}
		catch (Exception ex)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("text", text);
			buffer[1] = ("error", ex.Message);
			buffer[2] = ("type", typeof(T).Name);
			instance.ErrorWithStack("反序列化异常", ex, buffer);
		}
		return default;
	}

	private static object? Replacer(object? value)
	{
		if (value == null)
		{
			return ESpecialValue.Undefined.ToEnumString();
		}
		if (value is double d)
		{
			if (double.IsNaN(d))
			{
				return ESpecialValue.NaN.ToEnumString();
			}
			if (double.IsPositiveInfinity(d))
			{
				return ESpecialValue.Infinity.ToEnumString();
			}
			if (double.IsNegativeInfinity(d))
			{
				return ESpecialValue.InfinityNegative.ToEnumString();
			}
		}
		if (value is bool)
		{
			if (!(bool)value)
			{
				return ESpecialValue.BooleanFalse.ToEnumString();
			}
			return ESpecialValue.BooleanTrue.ToEnumString();
		}
		if (value is long)
		{
			return value.ToString() + ESpecialValue.BigInt.ToEnumString();
		}
		if (value is IDictionary dictionary)
		{
			List<object> list = new List<object>();
			foreach (DictionaryEntry item in dictionary)
			{
				list.Add(new object[2]
				{
					Replacer(item.Key),
					Replacer(item.Value)
				});
			}
			return new Dictionary<string, object>
			{
				["___MetaType___"] = EMetaType.Map.ToEnumString(),
				["Content"] = list
			};
		}
		if (value != null && value.GetType().IsGenericType && value.GetType().GetGenericTypeDefinition() == typeof(HashSet<>))
		{
			List<object> list2 = new List<object>();
			foreach (object item2 in (IEnumerable)value)
			{
				list2.Add(Replacer(item2));
			}
			return new Dictionary<string, object>
			{
				["___MetaType___"] = EMetaType.Set.ToEnumString(),
				["Content"] = list2
			};
		}
		if (value is IList list3)
		{
			List<object> list4 = new List<object>();
			{
				foreach (object item3 in list3)
				{
					list4.Add(Replacer(item3));
				}
				return list4;
			}
		}
		return value;
	}

	private static object? Reviver(object? key, object? value)
	{
		if (value == null)
		{
			return null;
		}
		if (value is string text)
		{
			if (text == ESpecialValue.Undefined.ToEnumString())
			{
				return null;
			}
			if (text == ESpecialValue.NaN.ToEnumString())
			{
				return double.NaN;
			}
			if (text == ESpecialValue.Infinity.ToEnumString())
			{
				return double.PositiveInfinity;
			}
			if (text == ESpecialValue.InfinityNegative.ToEnumString())
			{
				return double.NegativeInfinity;
			}
			if (text == ESpecialValue.BooleanTrue.ToEnumString())
			{
				return true;
			}
			if (text == ESpecialValue.BooleanFalse.ToEnumString())
			{
				return false;
			}
			string text2 = ESpecialValue.BigInt.ToEnumString();
			if (text.EndsWith(text2, StringComparison.Ordinal))
			{
				return long.Parse(text.Substring(0, text.Length - text2.Length));
			}
			return text;
		}
		if (value is Dictionary<string, object> dictionary && dictionary.TryGetValue("___MetaType___", out var value2) && value2 is string text3)
		{
			if (text3 == EMetaType.Map.ToEnumString() && dictionary.TryGetValue("Content", out var value3) && value3 is IList list)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				{
					foreach (object item in list)
					{
						if (item is IList { Count: >=2 } list2)
						{
							string key2 = Reviver(null, list2[0])?.ToString() ?? "";
							dictionary2[key2] = Reviver(list2[0], list2[1]);
						}
					}
					return dictionary2;
				}
			}
			if (text3 == EMetaType.Set.ToEnumString() && dictionary.TryGetValue("Content", out var value4) && value4 is IList list3)
			{
				HashSet<object> hashSet = new HashSet<object>();
				{
					foreach (object item2 in list3)
					{
						hashSet.Add(Reviver(null, item2));
					}
					return hashSet;
				}
			}
		}
		return value;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LauncherStorageLib? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LauncherStorageLib()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
