using System.Collections.Generic;
using UnrealEngine;

public class CommonAssetElement : AssetElement
{
	public CommonAssetElement(EntityAssetElement? entityAssetElement)
		: base(entityAssetElement)
	{
	}

	public override bool AddObject(string path, UObject @object)
	{
		if (!base.AddObject(path, @object))
		{
			return false;
		}
		AssetForIndexMap[path] = PreloadModelNew.Instance.HoldPreloadObject.CommonAssets.Num();
		PreloadModelNew.Instance.HoldPreloadObject.AddCommonAsset(@object);
		return true;
	}

	public override void PrintDebugInfo()
	{
		TArray<UObject> commonAssets = PreloadModelNew.Instance.HoldPreloadObject.CommonAssets;
		string text = $"\n预加载的公共资源列表如下(数量:{commonAssets.Num()}):\n";
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (KeyValuePair<string, int> item in AssetForIndexMap)
		{
			dictionary[item.Value] = item.Key;
		}
		for (int i = 0; i < commonAssets.Num(); i++)
		{
			UObject val = commonAssets.Get(i);
			string valueOrDefault = dictionary.GetValueOrDefault(i);
			text += $"    索引:{i}, Path:{valueOrDefault}, IsValid:{((val != null) ? new bool?(((UnrealObject)val).IsValid()) : ((bool?)null))}, Name:{((val != null && ((UnrealObject)val).IsValid()) ? ((UnrealUObject)val).GetName() : null)}\n";
		}
	}

	public override void Clear()
	{
		PreloadModelNew.Instance.HoldPreloadObject.ClearCommonAsset();
		base.Clear();
	}
}
