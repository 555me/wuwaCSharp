using UnrealEngine;

public class LoadModeHandlerInGame : ILoadModeHandler
{
	public Stat StatEnterMode = Stat.Create("LoadModeHandler_Enter_InGame");

	public void EnterMode(UObject worldContext)
	{
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "s.AsyncLoadingTimeLimit 5", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "s.LevelStreamingActorsUpdateTimeLimit 5", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "wp.Runtime.MaxLoadingStreamingCells 4", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "wp.Runtime.BlockOnSlowStreaming 1", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "wp.Runtime.StreamingPortalPriority Normal", (APlayerController)null);
		ResourceSystem.Instance.SetCallbackTimeLimit(5);
		GameBudgetInterfaceController.UpdateMinUpdateFifoBudgetTime(3f);
	}

	public void ExitMode(UObject worldContext)
	{
	}
}
