using UnrealEngine;

public class GameBudgetStreamingSourceMode : GameBudgetMode
{
	public override bool AllowExternalCenter => false;

	public GameBudgetStreamingSourceMode()
		: base("EGameBudgetMode.StreamingSource", (EGameBudgetMode)3)
	{
		Active("disableAssistantCenterActor", () =>
		{
			UKuroGameBudgetAllocatorCSharpInterface.SetDisableAssistantCenterActor(true);
		}, () =>
		{
			UKuroGameBudgetAllocatorCSharpInterface.SetDisableAssistantCenterActor(false);
		});
		Active("centerRole", () =>
		{
			GameBudgetInterfaceController.Instance.SetCenterRole(GameModeModel.Instance.StreamingSource);
		}, () =>
		{
		});
	}
}
