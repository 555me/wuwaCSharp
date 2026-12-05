namespace CSharpScript.Game.Module.Sheriff.View.Shop;

public class SheriffShopItem : PayShopItem
{
	protected override void OnStart()
	{
		base.OnStart();
		SetRedDotState(state: false);
	}
}
