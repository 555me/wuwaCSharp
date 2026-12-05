using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public interface IDockyardBackpackInterface
{
	void CloseClick();

	bool CheckCurrencyItemClick(int itemId);

	void ItemBlockClick(int id);

	void HandleDragBegin();

	void HandleDragResult();

	void DeleteClick();

	void RotateClick();

	void ConfirmClick();

	void TrawlClick(bool isSelected);

	void AllSellClick();

	void BackpackTick(float deltaTime);

	bool IsTrawlInteractive();

	void SetInSelectState(bool inSelectState);

	void NotifyItemBlockToWareHouse(DockyardItemBlockOriginalData data);

	UUIItem? GetQuicklySellPanelParentItem();

	void NotifyQuicklySellActive(bool isActive);

	UniTask<bool> TrySetSelectedItemBlockToWareHouse();

	UniTask<bool> TrySetSelectedItemBlockToBackpack();
}
