using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class PhantomArenaBattleLayoutHoistComponent : PhantomArenaBattleComponentBase
{
	public PhantomArenaBattleLayoutHoistComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap _)
	{
		if (Proxy != null)
		{
			Proxy.GamepadLogic.SwitchCardLayoutHoist();
			UiNavigationModel.Instance.RepeatMove();
		}
	}

	protected override void OnRefreshSelfHotKeyStateIsMainInVisible()
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
	}
}
