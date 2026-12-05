namespace CSharpScript.Game.Module.UiNavigation;

public class DraggableNextInsideComponent : DraggableInsideComponent
{
	public DraggableNextInsideComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void TriggerEvent()
	{
		UiNavigationNewController.Instance.DraggableInsideComponentNavigate(GetBindButtonTag(), toNext: true);
	}
}
