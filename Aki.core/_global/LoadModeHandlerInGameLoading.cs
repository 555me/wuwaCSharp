using CSharpScript.Typing;
using UnrealEngine;

public class LoadModeHandlerInGameLoading : ILoadModeHandler
{
	public Stat StatEnterMode = Stat.Create("LoadModeHandler_Enter_InGameLoading");

	public void EnterMode(UObject worldContext)
	{
		FKuroPerfSightHelper.BeginExtTag("InGameLoadingMode");
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "s.AsyncLoadingTimeLimit 10", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "s.LevelStreamingActorsUpdateTimeLimit 10", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "wp.Runtime.MaxLoadingStreamingCells 8", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "wp.Runtime.BlockOnSlowStreaming 1", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "wp.Runtime.StreamingPortalPriority Normal", (APlayerController)null);
		ResourceSystem.Instance.SetCallbackTimeLimit(5);
		GameBudgetInterfaceController.UpdateMinUpdateFifoBudgetTime(3f);
	}

	public void ExitMode(UObject worldContext)
	{
		FKuroPerfSightHelper.EndExtTag("InGameLoadingMode");
	}
}
