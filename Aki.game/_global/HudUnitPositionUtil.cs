using CSharpScript.Game;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HudUnitPositionUtil
{
	private FVector2D ScreenPositionRef = new FVector2D();

	public bool ProjectWorldToScreen(FVectorDouble worldLocation, Vector2D outScreenPosition)
	{
		if (!UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)Global.CharacterController, ref worldLocation, ref ScreenPositionRef, false))
		{
			return false;
		}
		outScreenPosition.Set((double)ScreenPositionRef.X, (double)ScreenPositionRef.Y);
		BattleUiModel instance = BattleUiModel.Instance;
		outScreenPosition.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset);
		outScreenPosition.Y = 0.0 - outScreenPosition.Y;
		return true;
	}

	public void LogViewPortInfo()
	{
		_ = UiLayer.Instance.UiRootItem;
		BattleUiModel.Instance.UpdateViewPortSize();
	}

	public HudUnitPositionUtil()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
