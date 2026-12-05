using System;
using System.Collections.Generic;
using UnrealEngine;

public class BulletAssetManager
{
	public readonly FightAssetManager FightAssetManager;

	public Dictionary<long, int> BulletMapping = new Dictionary<long, int>();

	public Dictionary<int, long> IndexMapping = new Dictionary<int, long>();

	public Dictionary<int, AssetElement> BulletAssetMap = new Dictionary<int, AssetElement>();

	private UHoldPreloadObject? HoldAssetObject;

	private int Key = -1;

	public BulletAssetManager(FightAssetManager fightAssetManager)
	{
		FightAssetManager = fightAssetManager;
	}

	public bool AddBullet(long bulletId, AssetElement? assetElement)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		if (HoldAssetObject == null)
		{
			HoldAssetObject = new UHoldPreloadObject((UnrealUObject)(object)GlobalData.GameInstance, (string)null, (EObjectFlags)0);
		}
		if (BulletMapping.ContainsKey(bulletId))
		{
			Log.Instance.Error((ELogModule)81, (ELogAuthor)3, "[预加载] 重复添加子弹", new ReadOnlySpan<(string, object)>(("BulletId", (object)bulletId)));
			return false;
		}
		if (assetElement == null)
		{
			Log.Instance.Error((ELogModule)81, (ELogAuthor)3, "[预加载] assetElement无效，添加子弹失败", new ReadOnlySpan<(string, object)>(("bulletId", (object)bulletId)));
			return false;
		}
		int newKey = ++Key;
		BulletMapping[bulletId] = newKey;
		IndexMapping[newKey] = bulletId;
		BulletAssetMap[newKey] = assetElement;
		assetElement.AddObjectCallback = (UObject @object, string path) =>
		{
			ELoadResultType eLoadResultType = ELoadResultType.None;
			if (FightAssetManager.EntityAssetElement.IsT1)
			{
				eLoadResultType = FightAssetManager.EntityAssetElement.AsT1.LoadState;
			}
			else if (FightAssetManager.EntityAssetElement.IsT2)
			{
				eLoadResultType = FightAssetManager.EntityAssetElement.AsT2.LoadState;
			}
			if (eLoadResultType != ELoadResultType.Destroy)
			{
				HoldAssetObject.AddEntityAsset(newKey, @object);
			}
		};
		return true;
	}

	public AssetElement? GetBullet(long bulletId)
	{
		if (!BulletMapping.TryGetValue(bulletId, out var value))
		{
			return null;
		}
		return BulletAssetMap.GetValueOrDefault(value);
	}

	public bool RemoveBullet(long bulletId)
	{
		if (!BulletMapping.TryGetValue(bulletId, out var value))
		{
			return false;
		}
		if (BulletAssetMap.TryGetValue(value, out AssetElement value2))
		{
			value2.SetPromiseResult(ELoadResultType.Destroy);
		}
		IndexMapping.Remove(value);
		BulletMapping.Remove(bulletId);
		BulletAssetMap.Remove(value);
		UHoldPreloadObject? holdAssetObject = HoldAssetObject;
		if (holdAssetObject != null)
		{
			holdAssetObject.RemoveEntityAssets(value);
		}
		return true;
	}

	public void Clear()
	{
		foreach (KeyValuePair<int, AssetElement> item in BulletAssetMap)
		{
			item.Value.SetPromiseResult(ELoadResultType.Destroy);
		}
		Key = -1;
		BulletMapping.Clear();
		IndexMapping.Clear();
		BulletAssetMap.Clear();
		UHoldPreloadObject? holdAssetObject = HoldAssetObject;
		if (holdAssetObject != null)
		{
			holdAssetObject.Clear();
		}
	}
}
