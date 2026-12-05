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

	private const int MAX_ALERT = 100;

	private const float START_FILL_AMOUNT = 0.5f;

	private const string NORMAL_COLOR = "B7E6E7FF";

	private const string WARNING_COLOR = "EDDC4DFF";

	private const string ERROR_COLOR = "F01D1BFF";

	private Nullable OriginalPosition;

	private AActor? TrackingActor;

	private readonly float LimitA;

	private readonly float LimitB;

	private readonly Vector TempTrackPosition = Vector.Create();

	private UUISprite? RightSprite;

	private UUISprite? LeftSprite;

	private UUIItem? Mark;

	private APlayerController? PlayerController;

	private readonly Vector TargetLocation = Vector.Create();

	private readonly Vector PlayerLocation = Vector.Create();

	private readonly Vector MonsterToPlayerVector = Vector.Create();

	private APlayerCameraManager? PlayerCameraManager;

	private Vector? ProjectScreenLocation = Vector.Create();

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

	public AlterMark(UUIItem parent, Vector? originPosition = null, AActor? trackActor = null)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World != null)
		{
			UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_SneakItem_Prefab", parent));
			OriginalPosition = (FVectorDouble)((originPosition != null) ? originPosition.ToUeVector(false) : new FVectorDouble());
			TrackingActor = trackActor;
			UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
			LimitA = Math.Min(1176f, (((uiRootItem != null) ? uiRootItem.GetWidth() : 0f) - 1008f) / 2f);
			LimitB = Math.Min(712.5f, (((uiRootItem != null) ? uiRootItem.GetHeight() : 0f) - 495f) / 2f);
			PlayerController = (APlayerController?)(object)Global.CharacterController;
			PlayerCameraManager = Global.CharacterCameraManager;
		}
	}

	protected override void OnBeforeDestroy()
	{
		OriginalPosition = null;
		TrackingActor = null;
		RightSprite = null;
		LeftSprite = null;
		Mark = null;
		PlayerController = null;
		PlayerCameraManager = null;
		ProjectScreenLocation = null;
	}

	public void Update()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World != null && RootItem != null)
		{
			if (GeneralLogicTreeUtil.Instance.GetPlayerLocation() == null)
			{
				RootItem.SetUIActive(false);
			}
			FVectorDouble value = GetCurTrackPosition().Value;
			TempTrackPosition.Set(value.X, value.Y, value.Z);
			RootItem.SetUIActive(true);
			Mark.SetUIActive(true);
			((UUIItem)RightSprite).SetUIActive(true);
			((UUIItem)LeftSprite).SetUIActive(true);
			FVector2D inEllipsePosition = GetInEllipsePosition(GetMonsterLocation(TrackingActor));
			UUIItem? rootItem = RootItem;
			FRotator val = new FRotator(0f, (float)(Math.Atan2(inEllipsePosition.Y, inEllipsePosition.X) * 57.2957763671875 - 90.0), 0f);
			rootItem.SetUIRelativeRotation(ref val);
			AlertValueUpdate();
		}
	}

	private Nullable GetCurTrackPosition()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!ObjectUtils.IsValid((UObject)(object)TrackingActor))
		{
			return OriginalPosition;
		}
		return TrackingActor.D_K2_GetActorLocation();
	}

	private FVectorDouble GetMonsterLocation(AActor monsterActor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return monsterActor.D_K2_GetActorLocation();
	}

	private FVector2D GetInEllipsePosition(in FVectorDouble monsterLocation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		FVector2D screenPosition = new FVector2D();
		if (UGameplayStatics.D_ProjectWorldToScreen(PlayerController, ref monsterLocation, ref screenPosition, false))
		{
			return ScreenPositionToEllipsePosition(screenPosition, isInScreen: true);
		}
		Vector projectionToFrontPosition = GetProjectionToFrontPosition(in monsterLocation);
		APlayerController? playerController = PlayerController;
		FVectorDouble val = projectionToFrontPosition.ToUeVector(false);
		UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val, ref screenPosition, false);
		return ScreenPositionToEllipsePosition(screenPosition, isInScreen: false);
	}

	private FVector2D ScreenPositionToEllipsePosition(FVector2D screenPosition, bool isInScreen)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		float viewportSizeX = GetViewportSizeX();
		FVector2D uiRootItemSize = GetUiRootItemSize();
		FVector2D val = (ref screenPosition) * (uiRootItemSize.X / viewportSizeX);
		FVector2D val2 = (ref uiRootItemSize) * 0.5f;
		FVector2D val3 = (ref val) - (ref val2);
		FVector2D val4 = new FVector2D(1f, -1f);
		FVector2D vector = (ref val3) * (ref val4);
		FVector2D val5 = ClampToEllipse(vector, LimitA, LimitB, isInScreen);
		val = TrackDefine.center.ToUeVector2D(false);
		return (ref val5) + (ref val);
	}

	private float GetViewportSizeX()
	{
		int num = 0;
		int num2 = 0;
		PlayerController.GetViewportSize(ref num, ref num2);
		return num;
	}

	private FVector2D GetUiRootItemSize()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		return new FVector2D(uiRootItem.GetWidth(), uiRootItem.GetHeight());
	}

	private FVector2D ClampToEllipse(FVector2D vector, float majorAxis, float minorAxis, bool isInScreen)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		float x = vector.X;
		float y = vector.Y;
		if (isInScreen && x * x / (majorAxis * majorAxis) + y * y / (minorAxis * minorAxis) <= 1f)
		{
			return vector;
		}
		double num = (double)(majorAxis * minorAxis) / Math.Sqrt(minorAxis * minorAxis * x * x + majorAxis * majorAxis * y * y);
		return (ref vector) * (float)num;
	}

	private Vector GetProjectionToFrontPosition(in FVectorDouble targetLocation)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		TargetLocation.Set(targetLocation.X, targetLocation.Y, targetLocation.Z);
		Vector playerLocation = GetPlayerLocation();
		Vector monsterToPlayerVector = GetMonsterToPlayerVector(TargetLocation);
		FVectorDouble cameraForwardVector = GetCameraForwardVector();
		FVectorDouble val = UKismetMathLibrary.D_ProjectVectorOnToVector(monsterToPlayerVector.ToUeVector(false), cameraForwardVector);
		FVectorDouble val2 = (ref val) * 2.0;
		ProjectScreenLocation.Set(val2.X, val2.Y, val2.Z);
		monsterToPlayerVector.SubtractionEqual(ProjectScreenLocation);
		playerLocation.Addition(monsterToPlayerVector, TargetLocation);
		return TargetLocation;
	}

	private Vector GetPlayerLocation()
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

	private Vector GetMonsterToPlayerVector(Vector monsterLocation)
	{
		Vector playerLocation = GetPlayerLocation();
		monsterLocation.Subtraction(playerLocation, MonsterToPlayerVector);
		return MonsterToPlayerVector;
	}

	private FVectorDouble GetCameraForwardVector()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		FRotator cameraRotation = PlayerCameraManager.GetCameraRotation();
		return cameraRotation.VectorDouble();
	}

	private void AlertValueUpdate()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		float alertValue = ((Entity)ActorUtils.GetEntityByActor(TrackingActor).Entity).GetComponent<CharacterAiComponent>().AiController.AiAlert.AlertValue;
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
