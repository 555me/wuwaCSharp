namespace CSharpScript.Game.Common;

public class LocalStorageCache
{
	private const int CACHE_CAPACITY = 50;

	private readonly TrimLru<string, CacheObj> Lru = new TrimLru<string, CacheObj>(50, false);

	public void Set(string key, string encodedValue)
	{
		CacheObj cacheObj = Lru.Get(key);
		if (cacheObj != null)
		{
			cacheObj.EncodeValue = encodedValue;
			return;
		}
		Lru.Put(key, new CacheObj
		{
			EncodeValue = encodedValue
		}, 1);
	}

	public string? Get(string key)
	{
		return Lru.Get(key)?.EncodeValue;
	}

	public void Clear()
	{
		Lru.Clear();
	}
}
