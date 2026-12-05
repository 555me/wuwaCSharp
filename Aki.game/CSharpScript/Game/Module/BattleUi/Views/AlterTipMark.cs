using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class AlterTipMark : UiPanelBase
{
	private enum EComponents
	{
		UITipsWarning,
		UITipError
	}

	private readonly AActor? TrackingActor;

	private readonly Vector TempTrackPosition = Vector.Create();

	private readonly Vector Offset = Vector.Create();

	private readonly Vector CameraForward = Vector.Create();

	private readonly Vector ProjectResult = Vector.Create();

	private readonly Vector2D ScreenPosition = Vector2D.Create();

	private readonly Vector2D ViewportSize = Vector2D.Create();

	private readonly Vector2D PointTransport = Vector2D.Create(1.0, -1.0);

	private double AlterLevel;

	private UUIItem? ErrorItem;

	private UUIItem? WarningItem;

	private readonly bool IsBattle;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		WarningItem = GetItem(0);
		ErrorItem = GetItem(1);
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(false);
	}

	public AlterTipMark(UUIItem parent, AActor trackActor, bool isBattle)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World != null)
		{
			UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_SneakTip", parent));
			TrackingActor = trackActor;
			IsBattle = isBattle;
		}
	}

	public void Update()
	{
		if (GlobalData.World != null && RootItem != null)
		{
			PositionUpdate();
			if (!IsBattle)
			{
				AlertValueUpdate();
			}
		}
	}

	private void PositionUpdate()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		if (TrackingActor != null)
		{
			UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
			Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
			TsCharacterController characterController = Global.CharacterController;
			FVectorDouble val = TrackingActor.D_K2_GetActorLocation();
			TempTrackPosition.Set(val.X, val.Y, val.Z);
			FVector2D val2 = new FVector2D();
			if (!UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref val2, false))
			{
				TempTrackPosition.Subtraction(playerLocation, Offset);
				Rotator.Create((IRotator)(object)Global.CharacterCameraManager.GetCameraRotation()).Vector(CameraForward);
				FVectorDouble val3 = UKismetMathLibrary.D_ProjectVectorOnToVector(Offset.ToUeVector(false), CameraForward.ToUeVector(false));
				FVectorDouble val4 = (ref val3) * 2.0;
				ProjectResult.Set(val4.X, val4.Y, val4.Z);
				Offset.SubtractionEqual(ProjectResult);
				playerLocation.Addition(Offset, TempTrackPosition);
				val3 = TempTrackPosition.ToUeVector(false);
				UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val3, ref val2, false);
			}
			int num = 0;
			int num2 = 0;
			((APlayerController)characterController).GetViewportSize(ref num, ref num2);
			ScreenPosition.Set((double)val2.X, (double)val2.Y);
			ViewportSize.Set((double)(uiRootItem.GetWidth() * 0.5f), (double)(uiRootItem.GetHeight() * 0.5f));
			ScreenPosition.MultiplyEqual((double)(uiRootItem.GetWidth() / (float)num)).SubtractionEqual(ViewportSize).MultiplyEqual(PointTransport);
			Vector2D val5 = ScreenPosition.AdditionEqual(TrackDefine.center);
			float x = (float)Vector.Distance(playerLocation, TempTrackPosition);
			val5.AdditionEqual(Vector2D.Create(0.0, (double)GetOffsetY(x)));
			RootItem.SetAnchorOffset(val5.ToUeVector2D(false));
		}
	}

	private void AlertValueUpdate()
	{
		float alertValue = ((Entity)ActorUtils.GetEntityByActor(TrackingActor).Entity).GetComponent<CharacterAiComponent>().AiController.AiAlert.AlertValue;
		if (alertValue > 0f)
		{
			if (AlterLevel > 0.0)
			{
				return;
			}
			WarningItem.SetUIActive(true);
			ErrorItem.SetUIActive(false);
		}
		else
		{
			WarningItem.SetUIActive(false);
			ErrorItem.SetUIActive(false);
		}
		AlterLevel = alertValue;
	}

	private float GetOffsetY(float x)
	{
		return 6E-05f * x * x - 0.2f * x + 275f;
	}

	public void ChangeToError()
	{
		UUIItem? warningItem = WarningItem;
		if (warningItem != null)
		{
			warningItem.SetUIActive(false);
		}
		UUIItem? errorItem = ErrorItem;
		if (errorItem != null)
		{
			errorItem.SetUIActive(true);
		}
	}
}
