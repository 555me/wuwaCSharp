using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class AlterMark : UiPanelBase
{
	private enum EComponents
	{
		UIContainerRoot,
		UIContainerRight,
		UIContainerLeft
	}

	private enum EAlterLevel
	{
		Normal = 0,
		Warning = 50,
		Error = 80
	}

	private const float CENTER_Y = 62.5f;

	private const float MAX_A = 1176f;

	private const float MARGIN_A = 1008f;

	private const float MAX_B = 712.5f;

	private const float MARGIN_B = 495f;

	private const float RAD_2_DEG = 180f / (float)Math.PI;

	private const float MAX_ALERT = 100f;

	private const float START_FILL_AMOUNT = 0.5f;

	private const string NORMAL_COLOR = "B7E6E7FF";

	private const string WARNING_COLOR = "EDDC4DFF";

	private const string ERROR_COLOR = "F01D1BFF";

	[StaticVariableRuleIgnore]
	private static readonly Vector2D Center = Vector2D.Create(0.0, 62.5);

	private AActor? TrackingActor;

	private CharacterAiComponent? AiComp;

	private FVector2D ScreenPositionRef;

	private readonly float LimitA;

	private readonly float LimitB;

	private UUISprite? RightSprite;

	private UUISprite? LeftSprite;

	private UUIItem? Mark;

	private readonly AlertMarkScreenProjection ScreenProjection = new AlertMarkScreenProjection();

	private readonly Vector2D LguiScreenPosition = Vector2D.Create();

	private Vector? TargetLocation = Vector.Create();

	private Vector? PlayerLocation = Vector.Create();

	private readonly Vector CameraForward = Vector.Create();

	private EAlterLevel AlterLevel;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Mark = GetItem(0);
		RightSprite = GetSprite(1);
		LeftSprite = GetSprite(2);
		LeftSprite.SetFillAmount(0f);
		RightSprite.SetFillAmount(0f);
		((UUIItem)LeftSprite).SetColor(FColor.FromHex("B7E6E7FF"));
		((UUIItem)RightSprite).SetColor(FColor.FromHex("B7E6E7FF"));
		GetItem(0).SetUIActive(false);
		((UUIItem)GetSprite(1)).SetUIActive(false);
		((UUIItem)GetSprite(2)).SetUIActive(false);
	}

	public AlterMark(UUIItem parent, int entityId)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World != null)
		{
			Entity val = EntitySystem.Instance.Get(entityId);
			BaseActorComponent baseActorComponent = ((val != null) ? val.GetComponent<BaseActorComponent>() : null);
			CharacterAiComponent characterAiComponent = ((val != null) ? val.GetComponent<CharacterAiComponent>() : null);
			if (baseActorComponent != null && ((EntityComponent)baseActorComponent).Valid && characterAiComponent != null && ((EntityComponent)characterAiComponent).Valid)
			{
				TrackingActor = baseActorComponent.Owner;
				AiComp = characterAiComponent;
				UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_SneakItem_Prefab", parent));
				UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
				LimitA = Math.Min(1176f, (((uiRootItem != null) ? uiRootItem.GetWidth() : 0f) - 1008f) / 2f);
				LimitB = Math.Min(712.5f, (((uiRootItem != null) ? uiRootItem.GetHeight() : 0f) - 495f) / 2f);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		TrackingActor = null;
		AiComp = null;
		RightSprite = null;
		LeftSprite = null;
		Mark = null;
		TargetLocation = null;
		PlayerLocation = null;
	}

	public void Update()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World != null && RootItem != null)
		{
			Vector? playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
			AActor trackingActor = TrackingActor;
			CharacterAiComponent aiComp = AiComp;
			if (playerLocation == null || trackingActor == null || !((UnrealObject)trackingActor).IsValid() || aiComp == null || !((EntityComponent)aiComp).Valid)
			{
				RootItem.SetUIActive(false);
				return;
			}
			RootItem.SetUIActive(true);
			Mark.SetUIActive(true);
			((UUIItem)RightSprite).SetUIActive(true);
			((UUIItem)LeftSprite).SetUIActive(true);
			TsCharacterController characterController = Global.CharacterController;
			APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
			FVectorDouble monsterLocation = trackingActor.D_K2_GetActorLocation();
			FVector2D inEllipsePosition = GetInEllipsePosition(monsterLocation, (APlayerController)(object)characterController, characterCameraManager);
			UUIItem? rootItem = RootItem;
			FRotator val = new FRotator(0f, (float)(Math.Atan2(inEllipsePosition.Y, inEllipsePosition.X) * 57.2957763671875 - 90.0), 0f);
			rootItem.SetUIRelativeRotation(ref val);
			AlertValueUpdate(aiComp.AiController.AiAlert.AlertValue);
		}
	}

	private FVector2D GetInEllipsePosition(FVectorDouble monsterLocation, APlayerController playerController, APlayerCameraManager playerCameraManager)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (UGameplayStatics.D_ProjectWorldToScreen(playerController, ref monsterLocation, ref ScreenPositionRef, false))
		{
			return ScreenPositionToEllipsePosition(ScreenPositionRef, isInScreen: true, playerController);
		}
		Vector projectionToFrontPosition = GetProjectionToFrontPosition(monsterLocation, playerCameraManager);
		FVectorDouble val = projectionToFrontPosition.ToUeVector(false);
		UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val, ref ScreenPositionRef, false);
		return ScreenPositionToEllipsePosition(ScreenPositionRef, isInScreen: false, playerController);
	}

	private FVector2D ScreenPositionToEllipsePosition(FVector2D screenPosition, bool isInScreen, APlayerController playerController)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		ScreenProjection.Convert(screenPosition, playerController, LguiScreenPosition);
		AlertMarkScreenProjection.ClampToEllipse(LguiScreenPosition, LimitA, LimitB, isInScreen);
		LguiScreenPosition.AdditionEqual(Center);
		return LguiScreenPosition.ToUeVector2D(false);
	}

	private Vector? GetProjectionToFrontPosition(FVectorDouble targetLocation, APlayerCameraManager playerCameraManager)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		TargetLocation.Set(targetLocation.X, targetLocation.Y, targetLocation.Z);
		Vector playerLocation = GetPlayerLocation();
		FRotator cameraRotation = playerCameraManager.GetCameraRotation();
		FVectorDouble val = cameraRotation.VectorDouble();
		CameraForward.Set(val.X, val.Y, val.Z);
		ScreenProjection.ProjectTargetToCameraFront(TargetLocation, playerLocation, CameraForward, TargetLocation);
		return TargetLocation;
	}

	private Vector? GetPlayerLocation()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble actorLocation = ((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<BaseActorComponent>().ActorLocation;
		PlayerLocation.Set(actorLocation.X, actorLocation.Y, actorLocation.Z);
		return PlayerLocation;
	}

	private void AlertValueUpdate(float alertValue)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		LeftSprite.SetFillAmount(0.5f + alertValue / 100f / 2f);
		RightSprite.SetFillAmount(0.5f + alertValue / 100f / 2f);
		if (alertValue < 50f)
		{
			if (AlterLevel != EAlterLevel.Normal)
			{
				AlterLevel = EAlterLevel.Normal;
				((UUIItem)LeftSprite).SetColor(FColor.FromHex("B7E6E7FF"));
				((UUIItem)RightSprite).SetColor(FColor.FromHex("B7E6E7FF"));
			}
		}
		else if (alertValue < 80f)
		{
			if (AlterLevel != EAlterLevel.Warning)
			{
				AlterLevel = EAlterLevel.Warning;
				((UUIItem)LeftSprite).SetColor(FColor.FromHex("EDDC4DFF"));
				((UUIItem)RightSprite).SetColor(FColor.FromHex("EDDC4DFF"));
			}
		}
		else if (AlterLevel != EAlterLevel.Error)
		{
			AlterLevel = EAlterLevel.Error;
			((UUIItem)LeftSprite).SetColor(FColor.FromHex("F01D1BFF"));
			((UUIItem)RightSprite).SetColor(FColor.FromHex("F01D1BFF"));
		}
	}
}
