using CSharpScript.Game.Module.PayShop;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public interface IGiftDisplayItem
{
	UniTask CreateByActorAsync(AActor actor);

	UUIItem? GetOriginalItem();

	void SetActive(bool active);

	void Refresh(PayShopGoods? data, bool isSelected, int gridIndex);
}
