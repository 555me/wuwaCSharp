namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaEntranceShopItem : PayShopItem
{
	protected override void OnStart()
	{
		base.OnStart();
		SetRedDotState(state: false);
		SetResellShowState(state: true);
	}
}
