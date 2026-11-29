using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public interface IDockyardWareHouseInterface
{
	void WareHouseItemClick(DockyardItemBlockOriginalData itemData);

	void WareHouseItemDragBegin(DockyardItemBlockOriginalData itemData);

	UniTask<bool> TrySetSelectedItemBlockConfirm();

	bool IsWareHouseItemCanClick(int id);

	int GetSelectedId();
}
