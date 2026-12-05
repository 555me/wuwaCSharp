namespace CSharpScript.Game.Module.UiNavigation;

public class DraggablePrevInsideComponent : DraggableInsideComponent
{
	public DraggablePrevInsideComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void TriggerEvent()
	{
		UiNavigationNewController.Instance.DraggableInsideComponentNavigate(GetBindButtonTag(), toNext: false);
	}
}
