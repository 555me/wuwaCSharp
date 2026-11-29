using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Common.LocalStorageJson;
using UnrealEngine;

namespace CSharpScript.Game.Common;

public class LocalStorage : IStaticVariableResetter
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

	private const bool ISUSEDB = true;

	private const bool USE_THREAD = true;

	private const bool USE_CACHE = true;

	private const int SQLITE_ERR = -1;

	private const int SQLITE_NO_DATA = 1;

	private const int CHECK_COMPLEX_THRESHOLD = 600;

	private const EJournalMode USE_JOURNAL_MODE = EJournalMode.Persist;

	private static string? DbPath;

	private static string? DeviceDbPath;

	private static int? PlayerId;

	private static LocalStorageCache? Cache;

	private static bool IsInited;

	[StaticVariableRuleIgnore]
	private static readonly Stat StatOpenOrCreateDb;

	[StaticVariableRuleIgnore]
	private static readonly Stat StatCreateTable;

	static LocalStorage()
	{
		IsInited = false;
		StatOpenOrCreateDb = Stat.Create("LocalStorage_OpenOrCreateDb", "", "");
		StatCreateTable = Stat.Create("LocalStorage_CreateTable", "", "");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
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
			_ => "", 
		};
	}

	public static void Initialize()
	{
		if (!IsInited)
		{
			IsInited = true;
			InitDbPath();
			OpenOrCreateDb();
			AddEventListener();
		}
	}

	public static void Destroy()
	{
		PlayerId = null;
		Cache?.Clear();
		RemoveEventListener();
	}

	public static bool HasPlayerId()
	{
		return PlayerId.HasValue;
	}

	public static T? GetGlobal<T>(ELocalStorageGlobalKey key, T? defaultValue = default(T?))
	{
		if (!IsInited)
		{
			Log.Instance.Error((ELogModule)184, (ELogAuthor)16, "GetGlobal LocalStorage未初始化", new ReadOnlySpan<(string, object)>(("key", (object)key)));
			return defaultValue;
		}
		string text = CheckAndGetGlobalKeyName(key);
		if (text == null)
		{
			return defaultValue;
		}
		string cacheEncodeValue = GetCacheEncodeValue(text);
		if (!string.IsNullOrEmpty(cacheEncodeValue))
		{
			using (LocalStorageJsonContext.EnterScope(key))
			{
				return LocalStorageSerializer.Decode<T>(cacheEncodeValue);
			}
		}
		(bool, string) value = GetValue(text, bIsDeviceDb: false);
		if (!value.Item1)
		{
			return defaultValue;
		}
		string item = value.Item2;
		if (string.IsNullOrEmpty(item))
		{
			return defaultValue;
		}
		using (LocalStorageJsonContext.EnterScope(key))
		{
			T? result = LocalStorageSerializer.Decode<T>(item);
			SetCacheValue(text, item);
			return result;
		}
	}

	public static bool SetGlobal<T>(ELocalStorageGlobalKey key, T? value)
	{
		if (!IsInited)
		{
			Log.Instance.Error((ELogModule)184, (ELogAuthor)16, "GetGlobal LocalStorage未初始化", new ReadOnlySpan<(string, object)>(("key", (object)key)));
			return false;
		}
		string text = CheckAndGetGlobalKeyName(key);
		if (text == null)
		{
			return false;
		}
		if (value == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("keyName", text);
			buffer[1] = ("value", value);
			instance.Error((ELogModule)184, (ELogAuthor)31, "value值非法", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		using (LocalStorageJsonContext.EnterScope(key))
		{
			string text2 = LocalStorageSerializer.Encode(value);
			if (text2 == null)
			{
				return false;
			}
			if (GetCacheEncodeValue(text) == text2)
			{
				return true;
			}
			SetCacheValue(text, text2);
			return SetValue(text, text2, bIsDeviceDb: false);
		}
	}

	public static bool DeleteGlobal(ELocalStorageGlobalKey key)
	{
		string text = CheckAndGetGlobalKeyName(key);
		if (text == null)
		{
			return false;
		}
		return DeleteKey(text, bIsDeviceDb: false);
	}

	public static T? GetDeviceSaved<T>(ELocalStorageDeviceKey key, T? defaultValue = null) where T : class
	{
		string text = CheckAndGetDeviceKeyName(key);
		if (text == null)
		{
			return defaultValue;
		}
		string cacheEncodeValue = GetCacheEncodeValue(text);
		if (!string.IsNullOrEmpty(cacheEncodeValue))
		{
			using (LocalStorageJsonContext.EnterScope(key))
			{
				return LocalStorageSerializer.Decode<T>(cacheEncodeValue);
			}
		}
		(bool, string) value = GetValue(text, bIsDeviceDb: true);
		if (!value.Item1)
		{
			return defaultValue;
		}
		string item = value.Item2;
		if (string.IsNullOrEmpty(item))
		{
			return defaultValue;
		}
		using (LocalStorageJsonContext.EnterScope(key))
		{
			T? result = LocalStorageSerializer.Decode<T>(item);
			SetCacheValue(text, item);
			return result;
		}
	}

	public static bool SetDeviceSaved<T>(ELocalStorageDeviceKey key, T? value)
	{
		string text = CheckAndGetDeviceKeyName(key);
		if (text == null)
		{
			return false;
		}
		if (value == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("keyName", text);
			buffer[1] = ("value", value);
			instance.Error((ELogModule)184, (ELogAuthor)31, "value值非法", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		using (LocalStorageJsonContext.EnterScope(key))
		{
			string text2 = LocalStorageSerializer.Encode(value);
			if (text2 == null)
			{
				return false;
			}
			if (GetCacheEncodeValue(text) == text2)
			{
				return true;
			}
			SetCacheValue(text, text2);
			return SetValue(text, text2, bIsDeviceDb: true);
		}
	}

	public static bool DeleteDeviceSaved(ELocalStorageDeviceKey key)
	{
		string text = CheckAndGetDeviceKeyName(key);
		if (text == null)
		{
			return false;
		}
		return DeleteKey(text, bIsDeviceDb: true);
	}

	public static T? GetPlayer<T>(ELocalStoragePlayerKey key, T? defaultValue = default(T?))
	{
		string text = CheckAndGetPlayerKeyName(key);
		if (text == null)
		{
			return defaultValue;
		}
		string cacheEncodeValue = GetCacheEncodeValue(text);
		if (!string.IsNullOrEmpty(cacheEncodeValue))
		{
			using (LocalStorageJsonContext.EnterScope(key))
			{
				return LocalStorageSerializer.Decode<T>(cacheEncodeValue);
			}
		}
		(bool, string) value = GetValue(text, bIsDeviceDb: false);
		if (!value.Item1)
		{
			return defaultValue;
		}
		string item = value.Item2;
		if (string.IsNullOrEmpty(item))
		{
			return defaultValue;
		}
		using (LocalStorageJsonContext.EnterScope(key))
		{
			T? result = LocalStorageSerializer.Decode<T>(item);
			SetCacheValue(text, item);
			return result;
		}
	}

	public static bool SetPlayer<T>(ELocalStoragePlayerKey key, T value)
	{
		string text = CheckAndGetPlayerKeyName(key);
		if (text == null)
		{
			return false;
		}
		if (value == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("keyName", text);
			buffer[1] = ("value", value);
			instance.Error((ELogModule)184, (ELogAuthor)31, "value值非法", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		using (LocalStorageJsonContext.EnterScope(key))
		{
			string text2 = LocalStorageSerializer.Encode(value);
			if (text2 == null)
			{
				return false;
			}
			if (GetCacheEncodeValue(text) == text2)
			{
				return true;
			}
			SetCacheValue(text, text2);
			return SetValue(text, text2, bIsDeviceDb: false);
		}
	}

	public static bool DeletePlayer(ELocalStoragePlayerKey key)
	{
		string text = CheckAndGetPlayerKeyName(key);
		if (text == null)
		{
			return false;
		}
		return DeleteKey(text, bIsDeviceDb: false);
	}

	private static void InitDbPath()
	{
		if (string.IsNullOrEmpty(DbPath))
		{
			string text = UKuroLauncherLibrary.GameSavedDir();
			DbPath = text + "LocalStorage/LocalStorage.db";
			DeviceDbPath = text + "DeviceSaved/DeviceStorage.db";
		}
	}

	private static bool OpenOrCreateDb()
	{
		string text = DbPath;
		bool flag = UKuroSqliteLibrary.OpenCreateDB(text, true);
		if (!flag)
		{
			Log.Instance.Error((ELogModule)184, (ELogAuthor)31, "打开DB失败！", new ReadOnlySpan<(string, object)>(("dbFilePath", (object)text)));
			for (int i = 2; i <= 10; i++)
			{
				text = UKuroLauncherLibrary.GameSavedDir() + "LocalStorage/LocalStorage" + i + ".db";
				flag = UKuroSqliteLibrary.OpenCreateDB(text, true);
				if (flag)
				{
					DbPath = text;
					break;
				}
			}
			if (!flag)
			{
				Log.Instance.Error((ELogModule)184, (ELogAuthor)31, "创建10次DB都失败！", new ReadOnlySpan<(string, object)>(("dbFilePath", (object)text)));
				return false;
			}
		}
		UKuroSqliteLibrary.Execute(text, GetJournalMode(EJournalMode.Persist));
		string text2 = DeviceDbPath;
		flag = UKuroSqliteLibrary.OpenCreateDB(text2, true);
		if (!flag)
		{
			Log.Instance.Error((ELogModule)184, (ELogAuthor)2, "打开DB失败！", new ReadOnlySpan<(string, object)>(("deviceDbPath", (object)text2)));
			for (int j = 2; j <= 10; j++)
			{
				text2 = UKuroLauncherLibrary.GameSavedDir() + "DeviceSaved/DeviceStorage" + j + ".db";
				flag = UKuroSqliteLibrary.OpenCreateDB(text2, true);
				if (flag)
				{
					DeviceDbPath = text2;
					break;
				}
			}
			if (!flag)
			{
				Log.Instance.Error((ELogModule)184, (ELogAuthor)2, "创建10次DB都失败！", new ReadOnlySpan<(string, object)>(("deviceDbPath", (object)text2)));
				return false;
			}
		}
		UKuroSqliteLibrary.Execute(text2, GetJournalMode(EJournalMode.Persist));
		return CreateTable();
	}

	private static bool CreateTable()
	{
		string? dbPath = DbPath;
		string text = "create table if not exists LocalStorage(key text primary key not null , value text not null)";
		if (!UKuroSqliteLibrary.Execute(dbPath, text))
		{
			Log.Instance.Error((ELogModule)184, (ELogAuthor)31, "创建DbTable失败！", new ReadOnlySpan<(string, object)>(("command", (object)text)));
		}
		bool flag = UKuroSqliteLibrary.Execute(DeviceDbPath, text);
		if (!flag)
		{
			Log.Instance.Error((ELogModule)184, (ELogAuthor)2, "创建DeviceDbTable失败！", new ReadOnlySpan<(string, object)>(("command", (object)text)));
		}
		return flag;
	}

	private static (bool, string?) GetValue(string keyName, bool bIsDeviceDb)
	{
		string? text = (bIsDeviceDb ? DeviceDbPath : DbPath);
		string text2 = $"SELECT value FROM {"LocalStorage"} WHERE key ='{keyName}'";
		string empty = string.Empty;
		return UKuroSqliteLibrary.QueryValue(text, text2, ref empty) switch
		{
			-1 => (false, null), 
			1 => (true, null), 
			_ => (true, empty), 
		};
	}

	private static bool SetValue(string keyName, string value, bool bIsDeviceDb)
	{
		string text = (bIsDeviceDb ? DeviceDbPath : DbPath);
		string text2 = $"insert into {"LocalStorage"} (key,value) values('{keyName}' , '{value}') on CONFLICT(key) do update set value = '{value}'";
		UKuroSqliteLibrary.ExecuteAsync(text, text2);
		return true;
	}

	private static string? GetCacheEncodeValue(string keyName)
	{
		return Cache.Get(keyName);
	}

	private static void SetCacheValue(string keyName, string encodeValue)
	{
		Cache.Set(keyName, encodeValue);
	}

	private static bool DeleteKey(string key, bool bIsDeviceDb)
	{
		string text = (bIsDeviceDb ? DeviceDbPath : DbPath);
		string text2 = $"delete from {"LocalStorage"} where key = '{key}'";
		UKuroSqliteLibrary.ExecuteAsync(text, text2);
		return true;
	}

	private static void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ChangePlayerInfoId, (Delegate)new Action<int>(SetPlayerId));
	}

	private static void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ChangePlayerInfoId, (Delegate)new Action<int>(SetPlayerId));
	}

	private static void SetPlayerId(int id)
	{
		PlayerId = id;
		EventSystem.Instance.Emit(EEventName.LocalStorageInitPlayerId);
	}

	private static string? CheckAndGetGlobalKeyName(ELocalStorageGlobalKey key)
	{
		string text = key.ToString();
		if (string.IsNullOrEmpty(text))
		{
			Log.Instance.Error((ELogModule)184, (ELogAuthor)31, "keyName值非法", new ReadOnlySpan<(string, object)>(("key", (object)key)));
			return null;
		}
		return text;
	}

	private static string? CheckAndGetDeviceKeyName(ELocalStorageDeviceKey key)
	{
		string text = key.ToString();
		if (string.IsNullOrEmpty(text))
		{
			Log.Instance.Error((ELogModule)184, (ELogAuthor)31, "keyName值非法", new ReadOnlySpan<(string, object)>(("key", (object)key)));
			return null;
		}
		return text;
	}

	private static string? CheckAndGetPlayerKeyName(ELocalStoragePlayerKey key)
	{
		string text = key.ToString();
		if (string.IsNullOrEmpty(text))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", key);
			buffer[1] = ("keyName", text);
			instance.Error((ELogModule)184, (ELogAuthor)31, "keyName值非法！", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		if (!PlayerId.HasValue)
		{
			Log.Instance.Error((ELogModule)184, (ELogAuthor)31, "尚未获取到playerId，无法操作Player相关的存储值！", new ReadOnlySpan<(string, object)>(("keyName", (object)text)));
			return null;
		}
		return $"{text}_{PlayerId}";
	}

	public static void CreateStaticDefaultValue()
	{
		Cache = new LocalStorageCache();
	}

	public static void ResetStaticDefaultValue()
	{
		DbPath = null;
		Cache = null;
		DeviceDbPath = null;
		PlayerId = null;
		IsInited = false;
	}
}
