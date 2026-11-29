namespace CSharpScript.Game.Module.UiNavigation;

public abstract class FormationEditSortBaseComponent : HotKeyComponent
{
	protected FormationEditSortBaseComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
		FormationEditSortController.AddCustomShieldHotKeyComponentSetData(HotKeyMapIndex);
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, IsVisibleSelf());
	}

	protected abstract bool IsVisibleSelf();
}
