using System.Collections.Generic;

public class ImmutableMap<K, V> : Dictionary<K, V>
{
	public new V this[K key]
	{
		get
		{
			return base[key];
		}
		set
		{
			LogError("set");
		}
	}

	public ImmutableMap<K, V> set(K key, V value)
	{
		LogError("set");
		return this;
	}

	public bool delete(K key)
	{
		LogError("delete");
		return false;
	}

	public void clear()
	{
		LogError("clear");
	}

	public new void Add(K key, V value)
	{
		LogError("set");
	}

	public new bool TryAdd(K key, V value)
	{
		LogError("set");
		return false;
	}

	public new bool Remove(K key)
	{
		LogError("delete");
		return false;
	}

	public new bool Remove(K key, out V value)
	{
		LogError("delete");
		value = default;
		return false;
	}

	public new void Clear()
	{
		LogError("clear");
	}

	private void LogError(string funcName)
	{
		Log.Instance.Error((ELogModule)8, (ELogAuthor)63, "ImmutableMap 不允许修改", ("函数名", (object)funcName));
	}
}
