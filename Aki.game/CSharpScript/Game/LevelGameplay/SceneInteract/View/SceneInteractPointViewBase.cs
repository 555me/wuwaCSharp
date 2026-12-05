using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract.View;

public abstract class SceneInteractPointViewBase : UiPanelBase
{
	protected Vector TargetLocation = Vector.Create();

	protected Vector TempVector = Vector.Create();

	public void UpdateTargetLocation(Vector targetLocation)
	{
		TargetLocation = targetLocation;
	}

	public void RefreshPosition()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.ConvertWorldPositionToLguiPosition(TargetLocation.ToUeVector(false), TempVector);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			FVector val = TempVector.ToUeVectorOld();
			rootItem.SetUIWorldLocation(ref val);
		}
	}
}
