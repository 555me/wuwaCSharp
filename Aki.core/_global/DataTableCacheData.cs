using System;
using System.Collections.Generic;
using UnrealEngine;

public class DataTableCacheData : Singleton
{
	private sealed class DataTableRowCache
	{
		public readonly Dictionary<string, WeakReference<UnrealProxyObject>> Rows = new Dictionary<string, WeakReference<UnrealProxyObject>>(StringComparer.OrdinalIgnoreCase);
	}

	private readonly WeakMap<UDataTable, DataTableRowCache> Cache = new WeakMap<UDataTable, DataTableRowCache>();

	private static DataTableCacheData? _instance;

	public static DataTableCacheData Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new DataTableCacheData();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public T? GetOrCreate<T>(UDataTable table, string rowName, Func<T?> factory) where T : UnrealProxyObject
	{
		if (!Cache.TryGetValue(table, out DataTableRowCache value))
		{
			value = new DataTableRowCache();
			Cache.Set(table, value);
		}
		if (value.Rows.TryGetValue(rowName, out WeakReference<UnrealProxyObject> value2) && value2.TryGetTarget(out var target))
		{
			T val = (T)(object)((target is T) ? target : null);
			if (val != null)
			{
				return val;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("RowName", rowName);
			buffer[1] = ("CachedType", ((object)target).GetType().Name);
			buffer[2] = ("RequestedType", typeof(T).Name);
			instance.Warn((ELogModule)195, (ELogAuthor)37, "DataTable 行被不同类型查询，拒绝覆盖", buffer);
			return default;
		}
		T val2 = factory();
		if (val2 == null)
		{
			return default;
		}
		T val3 = val2;
		value.Rows[rowName] = new WeakReference<UnrealProxyObject>((UnrealProxyObject)(object)val3);
		return val3;
	}

	protected override bool OnClear()
	{
		Cache.Clear();
		return ((Singleton)this).OnClear();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		DataTableCacheData? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static DataTableCacheData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
