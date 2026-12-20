using System;
using System.Collections.Generic;
using UnrealEngine;

public class ModelAssetBulletManager : IStaticVariableResetter
{
	public readonly ModelAssetElement ModelAssetElement;

	public Dictionary<long, int> ValueMapping = new Dictionary<long, int>();

	public Dictionary<int, long> IndexMapping = new Dictionary<int, long>();

	public Dictionary<int, AssetElement> AssetMap = new Dictionary<int, AssetElement>();

	private UHoldPreloadObject? HoldAssetObject;

	private int Key = -1;

	private static Stat? _addAssetStat1;

	private static Stat AddAssetStat1 => _addAssetStat1;

	static ModelAssetBulletManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public ModelAssetBulletManager(ModelAssetElement modelAssetElement)
	{
		ModelAssetElement = modelAssetElement;
	}

	public bool AddAsset(long id, AssetElement assetElement)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		if (HoldAssetObject == null)
		{
			HoldAssetObject = new UHoldPreloadObject((UnrealUObject)(object)GlobalData.GameInstance, (string)null, (EObjectFlags)0);
		}
		if (ValueMapping.ContainsKey(id))
		{
			return false;
		}
		if (assetElement == null)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)3, "[预加载] assetElement无效，添加失败", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
			return false;
		}
		int newKey = ++Key;
		ValueMapping[id] = newKey;
		IndexMapping[newKey] = id;
		AssetMap[newKey] = assetElement;
		assetElement.AddObjectCallback = (UObject @object, string path) =>
		{
			if (!ModelAssetElement.IsDestroy)
			{
				HoldAssetObject.AddEntityAsset(newKey, @object);
			}
		};
		return true;
	}

	public void Clear()
	{
		Key = -1;
		ValueMapping.Clear();
		IndexMapping.Clear();
		AssetMap.Clear();
		UHoldPreloadObject? holdAssetObject = HoldAssetObject;
		if (holdAssetObject != null)
		{
			holdAssetObject.Clear();
		}
	}

	public static void CreateStaticDefaultValue()
	{
		_addAssetStat1 = Stat.Create("Preload.AddStat1.NewObject", "", "");
	}

	public static void ResetStaticDefaultValue()
	{
		_addAssetStat1 = null;
	}
}
