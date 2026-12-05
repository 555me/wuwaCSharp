using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using UnrealEngine;

public class GameBudgetPlotMode : GameBudgetMode
{
	public GameBudgetPlotMode()
		: base("EGameBudgetMode.Plot", (EGameBudgetMode)2)
	{
		Active("centerRole", () =>
		{
			GameBudgetController.Instance.ApplyCenterRole((AActor?)(object)Global.BaseCharacter);
		}, () =>
		{
		});
		Active("sequenceCameraAssistant", () =>
		{
			BP_CineCamera_C bP_CineCamera_C = CameraModel.Instance.MainModel.SequenceCamera?.DisplayComponent?.CineCamera;
			if (bP_CineCamera_C != null)
			{
				GameBudgetInterfaceController.Instance.SequenceCamera = (AActor)(object)bP_CineCamera_C;
				UKuroGameBudgetAllocatorCSharpInterface.AddAssistantActor((AActor)(object)bP_CineCamera_C);
			}
		}, () =>
		{
			AActor sequenceCamera = GameBudgetInterfaceController.Instance.SequenceCamera;
			if (sequenceCamera != null && ((UnrealObject)sequenceCamera).IsValid())
			{
				UKuroGameBudgetAllocatorCSharpInterface.RemoveAssistantActor(sequenceCamera);
			}
			GameBudgetInterfaceController.Instance.SequenceCamera = null;
		});
	}
}
