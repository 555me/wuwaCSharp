using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class StalkAlertMark : EntityHeadIconItem
{
	private enum EComponents
	{
		AlertBar,
		AlertIcon,
		AlertArrow
	}

	private const string ADD_AUDIO_ID = "play_ui_fb_warn";

	private readonly AActor? TrackingActor;

	private UUISprite? AlertBarItem;

	private UUISprite? AlertIconItem;

	private UUIItem? AlertArrowItem;

	private FVector2D ScreenPositionRef = new FVector2D();

	private readonly Vector2D ScreenPosition = Vector2D.Create();

	private readonly Vector2D ViewportSize = Vector2D.Create();

	private readonly Vector2D PointTransport = new Vector2D(1.0, -1.0);

	private readonly Vector TrackPositionCache = Vector.Create();

	private readonly Vector OffsetCache = Vector.Create();

	private readonly Vector CameraForwardCache = Vector.Create();

	private readonly Vector ProjectResult = Vector.Create();

	private bool RequestStopUpdateAlertValue;

	private LevelSequencePlayer? LevelSequencePlayer;

	private CharacterAiComponent? AiComp;

	private readonly float LimitA;

	private readonly float LimitB;

	private double LastAlertValue;

	private string? AudioPath;

	public CharacterAiComponent? AiComponent
	{
		get
		{
			if (AiComp == null)
			{
				EntityHandle entityByActor = ActorUtils.GetEntityByActor(TrackingActor);
				AiComp = ((Entity)entityByActor.Entity).GetComponent<CharacterAiComponent>();
			}
			return AiComp;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		AlertBarItem = GetSprite(0);
		AlertIconItem = GetSprite(1);
		AlertArrowItem = GetItem(2);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		SetActive(visibility: false);
	}

	public StalkAlertMark(UUIItem parent, AActor trackActor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World != null)
		{
			UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_Alert", parent));
			TrackingActor = trackActor;
			UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
			LimitA = Math.Min(1176f, (((uiRootItem != null) ? uiRootItem.GetWidth() : 0f) - 1008f) / 2f);
			LimitB = Math.Min(712.5f, (((uiRootItem != null) ? uiRootItem.GetHeight() : 0f) - 495f) / 2f);
		}
	}

	public override void Update()
	{
		if (GlobalData.World != null && RootItem != null)
		{
			PositionUpdate();
			if (!RequestStopUpdateAlertValue)
			{
				AlertValueUpdate();
			}
			base.Update();
		}
	}

	private void PositionUpdate()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Expected Obj, but got Unknown
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
		if (playerLocation != null)
		{
			TsCharacterController characterController = Global.CharacterController;
			FVectorDouble val;
			if (AiComp?.AiController.CharActorComp?.SkeletalMesh != null)
			{
				Vector trackPositionCache = TrackPositionCache;
				val = ((USceneComponent)AiComp.AiController.CharActorComp.SkeletalMesh).D_K2_GetComponentLocation();
				trackPositionCache.DeepCopy(ref val);
				GravityUtils.Instance.AddZnInGravityForActor(AiComp.AiController.CharActorComp, TrackPositionCache, AiComp.AiController.CharActorComp.HalfHeight);
			}
			else
			{
				Vector trackPositionCache2 = TrackPositionCache;
				val = TrackingActor.D_K2_GetActorLocation();
				trackPositionCache2.DeepCopy(ref val);
			}
			val = TrackPositionCache.ToUeVector(false);
			bool flag = UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref ScreenPositionRef, false);
			if (!flag)
			{
				TrackPositionCache.Subtraction(playerLocation, OffsetCache);
				Rotator.Create((IRotator)(object)Global.CharacterCameraManager.GetCameraRotation()).Vector(CameraForwardCache);
				val = OffsetCache.ToUeVector(false);
				FVector val2 = FVectorDouble.op_Implicit(ref val);
				FVectorDouble val3 = CameraForwardCache.ToUeVector(false);
				FVector val4 = UKismetMathLibrary.ProjectVectorOnToVector(val2, FVectorDouble.op_Implicit(ref val3));
				FVector val5 = (ref val4) * 2f;
				ProjectResult.Set((double)val5.X, (double)val5.Y, (double)val5.Z);
				OffsetCache.SubtractionEqual(ProjectResult);
				playerLocation.Addition(OffsetCache, TrackPositionCache);
				val = TrackPositionCache.ToUeVector(false);
				UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref ScreenPositionRef, false);
			}
			FVector2D screenPositionRef = ScreenPositionRef;
			int num = 0;
			int num2 = 0;
			((APlayerController)characterController).GetViewportSize(ref num, ref num2);
			ScreenPosition.Set((double)screenPositionRef.X, (double)screenPositionRef.Y);
			ViewportSize.Set((double)(uiRootItem.GetWidth() * 0.5f), (double)(uiRootItem.GetHeight() * 0.5f));
			ScreenPosition.MultiplyEqual((double)(uiRootItem.GetWidth() / (float)num)).SubtractionEqual(ViewportSize).MultiplyEqual(PointTransport);
			bool flag2 = ClampToEllipse(ScreenPosition, flag);
			Vector2D val6 = ScreenPosition.AdditionEqual(TrackDefine.center);
			if (flag2)
			{
				double x = Vector.Distance(playerLocation, TrackPositionCache);
				val6.AdditionEqual(new Vector2D(0.0, GetOffsetY(x)));
			}
			RootItem.SetAnchorOffset(val6.ToUeVector2D(false));
			UUIItem? alertArrowItem = AlertArrowItem;
			if (alertArrowItem != null)
			{
				alertArrowItem.SetUIActive(!flag2);
			}
			UUIItem? alertArrowItem2 = AlertArrowItem;
			if (alertArrowItem2 != null)
			{
				FRotator val7 = new FRotator(0f, (float)(Math.Atan2(val6.Y, val6.X) * 180.0 / Math.PI), 0f);
				alertArrowItem2.SetUIRelativeRotation(ref val7);
			}
		}
	}

	private bool ClampToEllipse(Vector2D vector, bool inFront)
	{
		double x = vector.X;
		double y = vector.Y;
		float limitA = LimitA;
		float limitB = LimitB;
		if (inFront && x * x / (double)(limitA * limitA) + y * y / (double)(limitB * limitB) <= 1.0)
		{
			return true;
		}
		float num = limitA * limitB / (float)Math.Sqrt((double)(limitB * limitB) * x * x + (double)(limitA * limitA) * y * y);
		vector.MultiplyEqual((double)num);
		return false;
	}

	private void AlertValueUpdate()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		float num = AiComponent?.AiController.AiAlert.AlertValue ?? 0f;
		AlertBarItem.SetFillAmount(Math.Clamp(num, 0f, 100f) / 100f);
		if (LastAlertValue == 0.0 && num > 0f)
		{
			if (AudioPath == null)
			{
				Nullable audioPath = AudioConfig.Instance.GetAudioPath("play_ui_fb_warn");
				object audioPath2;
				if (!audioPath.HasValue)
				{
					audioPath2 = null;
				}
				else
				{
					Audio valueOrDefault = audioPath.GetValueOrDefault();
					audioPath2 = valueOrDefault.Path;
				}
				AudioPath = (string?)audioPath2;
			}
			if (!string.IsNullOrEmpty(AudioPath))
			{
				AudioController.Instance.PostEvent(AudioPath, (AActor)null, (PlayResult)null, (int?)null, (FOnAkPostEventCallback)null, (bool?)null, true, "");
			}
		}
		LastAlertValue = num;
	}

	private double GetOffsetY(double x)
	{
		return 367.327774667328 / (1.0 + Math.Pow(x / 537.430940553175, 1.11393060779131)) + 7.776280778151;
	}

	public void SetAlertIcon(string iconType)
	{
		ResourceSystem.Instance.LoadAsync<ULGUISpriteData_BaseObject>(iconType, (Action<ULGUISpriteData_BaseObject, string>)((ULGUISpriteData_BaseObject? sprite, string _) =>
		{
			if (sprite != null && ((UnrealObject)sprite).IsValid())
			{
				UUIItem? rootItem = RootItem;
				if (rootItem != null && ((UnrealObject)rootItem).IsValid())
				{
					UUISprite? alertIconItem = AlertIconItem;
					if (alertIconItem != null && ((UnrealObject)alertIconItem).IsValid())
					{
						((UUISpriteBase)AlertIconItem).SetSprite(sprite, true);
					}
				}
			}
		}), 100, "js_undefined");
	}

	public void StopUpdateAlertValue()
	{
		RequestStopUpdateAlertValue = true;
	}

	public void ActivateAlertEffect()
	{
		LevelSequencePlayer?.PlaySequencePurely("Show");
		PositionUpdate();
	}

	public bool CheckShowUiCondition()
	{
		if (AiComponent == null)
		{
			Log.Instance.Error((ELogModule)95, (ELogAuthor)43, "警戒NPC不能正常获取AiComponent", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int num;
		if (!TrackingActor.WasRecentlyRenderedOnScreen(0.2f) && !AiComponent.AiController.AiAlert.CheckInAlertRange())
		{
			num = ((AiComponent.AiController.AiAlert.AlertValue > 0f) ? 1 : 0);
			if (num == 0)
			{
				goto IL_00a3;
			}
		}
		else
		{
			num = 1;
		}
		if (!GetActive())
		{
			SetActive(visibility: true);
			LevelSequencePlayer?.PlaySequencePurely("Start");
		}
		goto IL_00a3;
		IL_00a3:
		if (num == 0 && GetActive())
		{
			SetActive(visibility: false);
		}
		return (byte)num != 0;
	}
}
