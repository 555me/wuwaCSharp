using CSharpScript.Game;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.Render;
using UnrealEngine;

public abstract class GameBudgetHighSpeedMode : GameBudgetMode
{
	private BaseMovementSyncComponent? MovementSync;

	private float PreviousSendInterval = 1f;

	protected GameBudgetHighSpeedMode(string name, EGameBudgetMode mode, bool useOnceBuckets)
		: base(name, mode)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Active("centerRole", () =>
		{
			GameBudgetController.Instance.ApplyCenterRole((AActor?)(object)Global.BaseCharacter);
		}, () =>
		{
		});
		if (useOnceBuckets)
		{
			Active("onceHighSpeed", () =>
			{
				GameBudgetInterfaceController.Instance.UpdateOnceModeInputs(true);
			}, () =>
			{
				GameBudgetInterfaceController.Instance.UpdateOnceModeInputs(false);
			});
		}
		Active("eliteMaterial", () =>
		{
			RenderModuleModel.Instance.UpdateHighSpeedRenderBudget(active: true);
		}, () =>
		{
			RenderModuleModel.Instance.UpdateHighSpeedRenderBudget(active: false);
		});
		Active("positionSync", ApplyPositionSync, RestorePositionSync);
	}

	protected abstract BaseMovementSyncComponent? GetMovementSync();

	protected void ApplyPositionSync()
	{
		MovementSync = GetMovementSync();
		if (MovementSync != null)
		{
			PreviousSendInterval = MovementSync.SingleModeSendInterval;
			MovementSync.SingleModeSendInterval = 0.3f;
		}
	}

	protected void RestorePositionSync()
	{
		if (MovementSync != null)
		{
			MovementSync.SingleModeSendInterval = PreviousSendInterval;
			MovementSync = null;
		}
	}
}
