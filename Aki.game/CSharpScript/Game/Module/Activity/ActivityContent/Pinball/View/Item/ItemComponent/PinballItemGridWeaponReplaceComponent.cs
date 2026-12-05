namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item.ItemComponent;

public class PinballItemGridWeaponReplaceComponent : PinballItemGridComponentBase
{
	protected override string? OnGetResourceId()
	{
		return "UiItem_ItemBaseWeaponLift";
	}

	protected override void OnRefresh(params object[] args)
	{
		bool active = (bool)args[0];
		SetActive(active);
	}
}
