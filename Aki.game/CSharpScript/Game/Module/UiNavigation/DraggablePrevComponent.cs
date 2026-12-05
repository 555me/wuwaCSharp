namespace CSharpScript.Game.Module.UiNavigation;

public class DraggablePrevComponent : DraggableComponent
{
	public DraggablePrevComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void TriggerEvent()
	{
		UiNavigationNewController.Instance.DraggableComponentNavigate(GetBindButtonTag(), toNext: false);
	}
}
