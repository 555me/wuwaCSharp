using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeUnlockTipView : UiViewBase
{
	public RoverlikeUnlockTipView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnAfterShow()
	{
		CloseMe();
	}
}
