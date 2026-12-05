using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollGrabMachineEndView : UiViewBase
{
	public DollGrabMachineEndView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAfterPlayStartSequence()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		UiManager.Instance.OpenView(EUiViewName.DollGrabMachineSeltView);
	}
}
