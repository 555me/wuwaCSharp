using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class FormationEditSortComponent : FormationEditSortBaseComponent
{
	public FormationEditSortComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		FormationEditSortController.EnterSortMode();
	}

	protected override bool IsVisibleSelf()
	{
		return FormationEditSortController.CanEnterSortMode();
	}
}
