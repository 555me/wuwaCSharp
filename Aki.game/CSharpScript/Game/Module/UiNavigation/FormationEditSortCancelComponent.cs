using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class FormationEditSortCancelComponent : FormationEditSortBaseComponent
{
	public FormationEditSortCancelComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		FormationEditSortController.Cancel();
	}

	protected override bool IsVisibleSelf()
	{
		return FormationEditSortController.IsSortMode;
	}
}
