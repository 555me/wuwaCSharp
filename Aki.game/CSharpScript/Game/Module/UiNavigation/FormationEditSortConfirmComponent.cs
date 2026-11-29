using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class FormationEditSortConfirmComponent : FormationEditSortBaseComponent
{
	public FormationEditSortConfirmComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		FormationEditSortController.Confirm();
	}

	protected override bool IsVisibleSelf()
	{
		return FormationEditSortController.IsSortMode;
	}
}
