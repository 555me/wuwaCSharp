namespace CSharpScript.Game.Module.UiNavigation;

public class DraggableNextComponent : DraggableComponent
{
	public DraggableNextComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void TriggerEvent()
	{
		UiNavigationNewController.Instance.DraggableComponentNavigate(GetBindButtonTag(), toNext: true);
	}
}
