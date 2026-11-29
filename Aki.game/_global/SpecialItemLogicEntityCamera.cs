using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Ui;

public class SpecialItemLogicEntityCamera : SpecialItemLogicBase
{
	public SpecialItemLogicEntityCamera(int configId)
		: base(configId)
	{
	}

	public override bool CheckUseCondition()
	{
		return true;
	}

	public override void OnUse()
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.PhotographView) && PhotographController.Instance.TryOpenPhotograph(ECameraCaptureType.EntityCamera))
		{
			TsInteractionUtils.RegisterOpenViewName(EUiViewName.PhotographView);
		}
	}
}
