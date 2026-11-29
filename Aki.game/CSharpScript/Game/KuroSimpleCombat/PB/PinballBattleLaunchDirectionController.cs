using System;
using UnrealEngine;

namespace CSharpScript.Game.KuroSimpleCombat.PB;

public class PinballBattleLaunchDirectionController
{
	private PinballBattleLaunchDirectionItem? DirectionItem;

	private AActor? DirectionActor;

	private bool IsShowLaunchDirection;

	private readonly Rotator Rotation = Rotator.Create(0f, 0f, 0f);

	[StaticVariableRuleIgnore]
	private static readonly Stat UpdateStat = Stat.Create("PinballBattleLaunchDirectionController.Update", "", "");

	public void Init(PinballBattleLaunchDirectionItem directionItem)
	{
		DirectionItem = directionItem;
		DirectionActor = directionItem.GetRootActor();
	}

	public void Destroy()
	{
		DirectionItem = null;
		DirectionActor = null;
	}

	public void Update(AKSC_Shape2D_Entity_Bar? leftBar, AKSC_Shape2D_Entity_Bar? rightBar)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		AKSC_Shape2D_Entity_Bar val = null;
		if (leftBar != null && leftBar.IsShowLaunchDirection)
		{
			val = leftBar;
		}
		else if (rightBar != null && rightBar.IsShowLaunchDirection)
		{
			val = rightBar;
		}
		if (val == null)
		{
			ShowLaunchDirection(isShow: false);
		}
		else
		{
			ShowLaunchDirection(isShow: true, val.LaunchStartPoint, val.LaunchRotation);
		}
	}

	private void ShowLaunchDirection(bool isShow, Nullable location = null, float rotation = 0f)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (isShow && location.HasValue)
		{
			Rotation.Yaw = rotation;
			AActor? directionActor = DirectionActor;
			if (directionActor != null)
			{
				FVector value = location.Value;
				directionActor.D_K2_SetActorLocationAndRotation(FVectorDouble.op_Implicit(ref value), Rotation.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, true);
			}
		}
		if (IsShowLaunchDirection != isShow)
		{
			IsShowLaunchDirection = isShow;
			if (isShow)
			{
				DirectionItem?.Show();
			}
			else
			{
				DirectionItem?.Hide();
			}
		}
	}
}
