using CSharpScript.Typing;
using UnrealEngine;

public class LoadModeHandlerLoading : ILoadModeHandler
{
	public Stat StatEnterMode = Stat.Create("LoadModeHandler_Enter_Loading");

	public void EnterMode(UObject worldContext)
	{
		UKuroCollisionLibrary.SetFrameSlicedCreationEnabled(false);
		FKuroPerfSightHelper.BeginExtTag("InLoadingMode");
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "s.AsyncLoadingTimeLimit 50", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "s.LevelStreamingActorsUpdateTimeLimit 1000", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "wp.Runtime.MaxLoadingStreamingCells 40", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "wp.Runtime.BlockOnSlowStreaming 0", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "wp.Runtime.StreamingPortalPriority High", (APlayerController)null);
		ResourceSystem.Instance.SetCallbackTimeLimit(0);
		GameBudgetInterfaceController.UpdateMinUpdateFifoBudgetTime(9999f);
	}

	public void ExitMode(UObject worldContext)
	{
		UKuroCollisionLibrary.SetFrameSlicedCreationEnabled(true);
		FKuroPerfSightHelper.EndExtTag("InLoadingMode");
	}
}
