using System;
using Aki.Protocol;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

public class ActivityCache
{
	private ServerStorageMapMap ActivityServerCache;

	public void InitData()
	{
		ActivityServerCache = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)1) as ServerStorageMapMap;
	}

	public void SaveCacheData(ActivityBaseData activityData, int key1, int key2, int key3, int value)
	{
		int cacheKey = GetCacheKey(key1, key2, key3);
		ActivityServerCache.Set(activityData.Id, cacheKey, value);
	}

	public void SaveCacheDataByKey(ActivityBaseData activityData, int key, int value)
	{
		ActivityServerCache.Set(activityData.Id, key, value);
	}

	public int GetCacheData(ActivityBaseData activityData, int defaultValue, int key1, int key2, int key3)
	{
		int cacheKey = GetCacheKey(key1, key2, key3);
		int? num = ActivityServerCache.Get(activityData.Id, cacheKey);
		if (num.HasValue)
		{
			return num.Value;
		}
		return defaultValue;
	}

	public int GetCacheDataByKey(ActivityBaseData activityData, int defaultValue, int key)
	{
		int? num = ActivityServerCache.Get(activityData.Id, key);
		if (num.HasValue)
		{
			return num.Value;
		}
		return defaultValue;
	}

	private int GetCacheKey(int key1, int key2, int key3)
	{
		long num = (long)key1 * 100000L + (long)key2 * 1000L + (long)key3 * 100L;
		if (num < int.MinValue || num > int.MaxValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("key1", key1);
			buffer[1] = ("key2", key2);
			buffer[2] = ("key3", key3);
			buffer[3] = ("wideKey", num);
			buffer[4] = ("wrappedKey", (int)num);
			instance.Warn((ELogModule)199, (ELogAuthor)38, "GetCacheKey 结果超出int32范围，key会回绕并可能与其它key冲突，请检查key1/key2/key3的取值范围", (ReadOnlySpan<(string, object)>)buffer);
		}
		return key1 * 100000 + key2 * 1000 + key3 * 100;
	}
}
