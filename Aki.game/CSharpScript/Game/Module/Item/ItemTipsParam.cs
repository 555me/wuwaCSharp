using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Item;

public class ItemTipsParam : UiPopViewData
{
	public int ItemId;

	public int ItemUid;

	public object? ExtraParam;

	public bool CanSkip = true;

	public bool HideNum;
}
