using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardInteractFinishTipsView : UiViewBase
{
	private DockyardInteractFinishTipsViewModel Vm;

	public DockyardInteractFinishTipsView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		Vm = OpenParam as DockyardInteractFinishTipsViewModel;
	}

	protected override void OnAfterPlayStartSequence()
	{
		Vm.CloseCallback?.Invoke();
		CloseMe();
	}
}
