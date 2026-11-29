using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.GenericPrompt.View;

public class PrepareCountdownFloatTips : UiViewBase
{
	public PrepareCountdownFloatTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAfterPlayStartSequence()
	{
		CustomPromise? closePromise = ClosePromise;
		if (closePromise == null || !closePromise.IsPending)
		{
			CloseMe();
		}
	}
}
