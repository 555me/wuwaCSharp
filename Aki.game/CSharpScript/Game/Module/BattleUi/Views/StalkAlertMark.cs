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

	private const float CENTER_Y = 62.5f;

	private const float MAX_A = 1176f;

	private const float MARGIN_A = 1008f;

	private const float MAX_B = 712.5f;

	private const float MARGIN_B = 495f;

	private const string ADD_AUDIO_ID = "play_ui_fb_warn";

	[StaticVariableRuleIgnore]
	private static readonly Vector2D Center = Vector2D.Create(0.0, 62.5);

	private readonly CharacterActorComponent? ActorComp;

	private UUISprite? AlertBarItem;

	private UUISprite? AlertIconItem;

	private UUIItem? AlertArrowItem;

	private FVector2D ScreenPositionRef;

	private readonly Vector2D ScreenPosition = Vector2D.Create();

	private readonly AlertMarkScreenProjection ScreenProjection = new AlertMarkScreenProjection();

	private readonly Vector TrackPositionCache = Vector.Create();

	private readonly Vector CameraForwardCache = Vector.Create();

	private readonly Vector2D DistanceOffset = Vector2D.Create();

	private bool RequestStopUpdateAlertValue;

	private bool RequestRefreshAlertValue;

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly CharacterAiComponent? AiComponent;

	private readonly float LimitA;

	private readonly float LimitB;

	private float LastAlertValue;

	private string? AudioPath;

	private string? PendingAlertIcon;

	private bool RequestActivateFoundEffect;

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
		if (RequestRefreshAlertValue)
		{
			RefreshAlertValue();
		}
		SetActive(visibility: false);
		if (PendingAlertIcon != null)
		{
			SetAlertIcon(PendingAlertIcon);
		}
		if (RequestActivateFoundEffect)
		{
			ActivateFoundEffect();
		}
	}

	public StalkAlertMark(UUIItem parent, int entityId)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World == null)
		{
			return;
		}
		InitEntityId(entityId);
		Entity val = EntitySystem.Instance.Get(entityId);
		ActorComp = ((val != null) ? val.GetComponent<CharacterActorComponent>() : null);
		AiComponent = ((val != null) ? val.GetComponent<CharacterAiComponent>() : null);
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			CharacterAiComponent? aiComponent = AiComponent;
			if (aiComponent != null && ((EntityComponent)aiComponent).Valid)
			{
				UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_Alert", parent));
				UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
				LimitA = Math.Min(1176f, (((uiRootItem != null) ? uiRootItem.GetWidth() : 0f) - 1008f) / 2f);
				LimitB = Math.Min(712.5f, (((uiRootItem != null) ? uiRootItem.GetHeight() : 0f) - 495f) / 2f);
			}
		}
	}

	public override void Update()
	{
		if (GlobalData.World == null || RootItem == null)
		{
			return;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			CharacterAiComponent? aiComponent = AiComponent;
			if (aiComponent != null && ((EntityComponent)aiComponent).Valid)
			{
				AActor? owner = ActorComp.Owner;
				if (owner != null && ((UnrealObject)owner).IsValid())
				{
					PositionUpdate();
					if (!RequestStopUpdateAlertValue)
					{
						AlertValueUpdate();
					}
					base.Update();
					return;
				}
			}
		}
		SetActive(visibility: false);
	}

	private void PositionUpdate()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
		if (playerLocation != null)
		{
			TsCharacterController characterController = Global.CharacterController;
			FVectorDouble val;
			if (ActorComp?.SkeletalMesh != null)
			{
				Vector trackPositionCache = TrackPositionCache;
				val = ((USceneComponent)ActorComp.SkeletalMesh).D_K2_GetComponentLocation();
				trackPositionCache.DeepCopy(ref val);
				GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TrackPositionCache, ActorComp.HalfHeight);
			}
			else
			{
				Vector trackPositionCache2 = TrackPositionCache;
				val = ActorComp.Owner.D_K2_GetActorLocation();
				trackPositionCache2.DeepCopy(ref val);
			}
			val = TrackPositionCache.ToUeVector(false);
			bool flag = UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref ScreenPositionRef, false);
			if (!flag)
			{
				Rotator.Create((IRotator)(object)Global.CharacterCameraManager.GetCameraRotation()).Vector(CameraForwardCache);
				ScreenProjection.ProjectTargetToCameraFront(TrackPositionCache, playerLocation, CameraForwardCache, TrackPositionCache);
				val = TrackPositionCache.ToUeVector(false);
				UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref ScreenPositionRef, false);
			}
			ScreenProjection.Convert(ScreenPositionRef, (APlayerController)(object)characterController, ScreenPosition);
			bool flag2 = AlertMarkScreenProjection.ClampToEllipse(ScreenPosition, LimitA, LimitB, flag);
			Vector2D val2 = ScreenPosition.AdditionEqual(Center);
			if (flag2)
			{
				double x = Vector.Distance(playerLocation, TrackPositionCache);
				DistanceOffset.Set(0.0, (double)GetOffsetY(x));
				val2.AdditionEqual(DistanceOffset);
			}
			RootItem.SetAnchorOffset(val2.ToUeVector2D(false));
			UUIItem? alertArrowItem = AlertArrowItem;
			if (alertArrowItem != null)
			{
				alertArrowItem.SetUIActive(!flag2);
			}
			UUIItem? alertArrowItem2 = AlertArrowItem;
			if (alertArrowItem2 != null)
			{
				FRotator val3 = new FRotator(0f, (float)(Math.Atan2(val2.Y, val2.X) * 180.0 / Math.PI), 0f);
				alertArrowItem2.SetUIRelativeRotation(ref val3);
			}
		}
	}

	private void AlertValueUpdate()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		float num = AiComponent?.AiController.AiAlert.AlertValue ?? 0f;
		AlertBarItem.SetFillAmount(MathUtils.Instance.Clamp(num, 0f, 100f) / 100f);
		if (LastAlertValue == 0f && num > 0f)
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

	private float GetOffsetY(double x)
	{
		return (float)(367.327774667328 / (1.0 + Math.Pow(x / 537.430940553175, 1.11393060779131)) + 7.776280778151);
	}

	public void SetAlertIcon(string iconType)
	{
		PendingAlertIcon = iconType;
		if (AlertIconItem != null)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(iconType);
			SetSpriteByPath(resourcePath, AlertIconItem, setSize: false);
		}
	}

	public void StopUpdateAlertValue()
	{
		RequestStopUpdateAlertValue = true;
	}

	public void ResumeUpdateAlertValue()
	{
		RequestStopUpdateAlertValue = false;
	}

	public void RefreshAlertValue()
	{
		if (AlertBarItem == null)
		{
			RequestRefreshAlertValue = true;
			return;
		}
		RequestRefreshAlertValue = false;
		AlertValueUpdate();
	}

	public void ActivateFoundEffect()
	{
		RequestActivateFoundEffect = true;
		if (LevelSequencePlayer != null)
		{
			RequestActivateFoundEffect = false;
			LevelSequencePlayer.PlaySequencePurely("Show");
			PositionUpdate();
		}
	}

	public bool CheckShowUiCondition(bool forceShow = false)
	{
		AActor val = ActorComp?.Owner;
		CharacterActorComponent? actorComp = ActorComp;
		int num;
		if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			CharacterAiComponent? aiComponent = AiComponent;
			if (aiComponent != null && ((EntityComponent)aiComponent).Valid && val != null && ((UnrealObject)val).IsValid())
			{
				if (!forceShow && !val.WasRecentlyRenderedOnScreen(0.2f) && !AiComponent.AiController.AiAlert.CheckInAlertRange())
				{
					num = ((AiComponent.AiController.AiAlert.AlertValue > 0f) ? 1 : 0);
					if (num == 0)
					{
						goto IL_00f2;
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
				goto IL_00f2;
			}
		}
		Log.Instance.Error((ELogModule)97, (ELogAuthor)43, "警戒NPC不能正常获取AiComponent", default(ReadOnlySpan<(string, object)>));
		SetActive(visibility: false);
		return false;
		IL_00f2:
		if (num == 0 && GetActive())
		{
			SetActive(visibility: false);
		}
		return (byte)num != 0;
	}
}
