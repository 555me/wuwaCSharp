using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Scene.Gacha.Blueprint;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DrawMainView(UiViewInfo viewInfo) : GachaSceneView(viewInfo)
{
	private enum EDrawMainViewDefine
	{
		DragArea,
		SkipBtn
	}

	private ALevelSequenceActor? ShowSequence;

	private readonly ULevelSequencePlayer? ShowSequencePlayer;

	private string ShowSequencePath = "";

	private AActor? OriginCameraActor;

	private BP_GachaArt_C? GachaArtBP;

	private float Value;

	private float PlaySequenceProcess;

	private float DefaultProcess;

	private float ChangeColorProcess;

	private Nullable BeginDragPosition;

	private float CompleteChangeColorProcess;

	private Nullable FinalColor;

	private FVector2D MousePosition = new FVector2D();

	private float ScreenX;

	private bool IsPlay;

	public UCurveFloat? SlideCurve;

	private float StartValue;

	private float BeginValue;

	private bool IsLoadComplete;

	private bool IsDone;

	private bool IsSkip;

	private float TipWaitTime;

	private bool IsDrag;

	private bool IsShowTips;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickSkipBtn));
		BtnBindInfo = list2;
	}

	private void OnClickSkipBtn()
	{
		IsSkip = true;
		if (IsLoadComplete)
		{
			ShowNextView();
		}
	}

	protected override void OnAfterOpenUiScene()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		OriginCameraActor = CameraController.Instance.MainModel.CurrentCameraActor;
		int times = GachaModel.Instance.CurGachaResult.Length;
		int num = 1;
		GachaResult[] curGachaResult = GachaModel.Instance.CurGachaResult;
		foreach (GachaResult gachaResult in curGachaResult)
		{
			int num2 = InventoryConfig.Instance.GetItemConfigData(gachaResult.Proto_GachaReward.ItemId)?.QualityId ?? 0;
			if (num2 > num)
			{
				num = num2;
			}
		}
		Nullable gachaEffectConfigByTimesAndQuality = GachaConfig.Instance.GetGachaEffectConfigByTimesAndQuality(times, num);
		int num3 = 0;
		int num4 = 0;
		((APlayerController)Global.CharacterController).GetViewportSize(ref num3, ref num4);
		GachaArtBP = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("GachaBP").Value, (ECollectActorType)0) as BP_GachaArt_C;
		int num5 = num3;
		int num6 = num4;
		CameraController.Instance.SetViewTarget((AActor?)(object)GachaArtBP.SceneCameraActor, "OnAfterOpenUi", 0f, (EViewTargetBlendFunction)0);
		GachaArtBP.Gacha_Result = TEnumAsByte<E_GachaResult>.op_Implicit((E_GachaResult)num);
		GachaEffectConfig value = gachaEffectConfigByTimesAndQuality.Value;
		DefaultProcess = value.DefaultProcess;
		Value = 0f;
		value = gachaEffectConfigByTimesAndQuality.Value;
		ChangeColorProcess = value.ChangeColorProcess;
		value = gachaEffectConfigByTimesAndQuality.Value;
		CompleteChangeColorProcess = value.CompleteChangeColorProcess;
		value = gachaEffectConfigByTimesAndQuality.Value;
		PlaySequenceProcess = value.PlaySequenceProcess;
		GachaArtBP.TSInitParameters(new FVector2D((float)num5, (float)num6), (float)num5 * DefaultProcess, FinalColor.Value, (E_GachaResult)num);
		ResourceSystem instance = ResourceSystem.Instance;
		value = gachaEffectConfigByTimesAndQuality.Value;
		instance.LoadAsync<UCurveFloat>(value.SlideCurveAssetPath, (Action<UCurveFloat, string>)((UCurveFloat? asset, string _) =>
		{
			SlideCurve = asset;
			UUIDraggableComponent? draggable = GetDraggable(0);
			draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragCallBack);
			draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBeginCallBack);
			draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEndCallBack);
		}), 100, MemoryTag);
		GachaController.Instance.PreloadGachaResultResource((EUiRoleLoadResult result) =>
		{
			IsLoadComplete = true;
			if (IsDone || IsSkip)
			{
				ShowNextView();
			}
		});
	}

	protected void InitLevelSequence()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		int times = GachaModel.Instance.CurGachaResult.Length;
		int num = 1;
		GachaResult[] curGachaResult = GachaModel.Instance.CurGachaResult;
		foreach (GachaResult gachaResult in curGachaResult)
		{
			int num2 = InventoryConfig.Instance.GetItemConfigData(gachaResult.Proto_GachaReward.ItemId)?.QualityId ?? 0;
			if (num2 > num)
			{
				num = num2;
			}
		}
		Nullable gachaEffectConfigByTimesAndQuality = GachaConfig.Instance.GetGachaEffectConfigByTimesAndQuality(times, num);
		GachaEffectConfig value = gachaEffectConfigByTimesAndQuality.Value;
		ShowSequencePath = value.FinalShowSequencePath;
		value = gachaEffectConfigByTimesAndQuality.Value;
		Color value2 = value.FinalColor.Value;
		float r = value2.R;
		value = gachaEffectConfigByTimesAndQuality.Value;
		value2 = value.FinalColor.Value;
		float g = value2.G;
		value = gachaEffectConfigByTimesAndQuality.Value;
		value2 = value.FinalColor.Value;
		float b = value2.B;
		value = gachaEffectConfigByTimesAndQuality.Value;
		value2 = value.FinalColor.Value;
		FinalColor = new FLinearColor(r, g, b, value2.A);
		ResourceSystem.Instance.LoadAsync<ULevelSequence>(ShowSequencePath, (Action<ULevelSequence, string>)((ULevelSequence? levelSequenceObject, string _) =>
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			if (ObjectUtils.IsValid((UObject)(object)levelSequenceObject))
			{
				FMovieSceneSequencePlaybackSettings val = new FMovieSceneSequencePlaybackSettings();
				val.bRestoreState = true;
				AActor val2 = ActorSystem.Instance.Get(ALevelSequenceActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, false);
				ShowSequence = (ALevelSequenceActor?)(object)((val2 is ALevelSequenceActor) ? val2 : null);
				ShowSequence.PlaybackSettings = val;
				ShowSequence.SetSequence(levelSequenceObject);
				((UMovieSceneSequencePlayer)ShowSequencePlayer).OnFinished.Add((Action)(() =>
				{
					IsDone = true;
					if (IsLoadComplete)
					{
						ShowNextView();
					}
				}));
			}
		}), 100, MemoryTag);
	}

	protected override void OnStart()
	{
		InitLevelSequence();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		int num = 0;
		int num2 = 0;
		((APlayerController)Global.CharacterController).GetViewportSize(ref num, ref num2);
		ScreenX = num;
	}

	protected override void OnBeforeDestroy()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			ActorSystem.Instance.Put("DrawMainView.OnBeforeDestroy", (AActor)(object)ShowSequence, (TClearFunction)null);
		}), (Stat)null, (string)null);
		ShowSequence = null;
		LevelSequencePlayer.Clear();
	}

	protected override void OnTick(float deltaTime)
	{
		BP_GachaArt_C? gachaArtBP = GachaArtBP;
		if (gachaArtBP != null && ((UnrealObject)gachaArtBP.SceneCameraActor).IsValid() && (object)CameraModel.Instance.MainModel.CurrentCameraActor != GachaArtBP.SceneCameraActor && !IsPlay)
		{
			CameraController.Instance.SetViewTarget((AActor?)(object)GachaArtBP.SceneCameraActor, "DrawMainView.OnTick", 0f, (EViewTargetBlendFunction)0);
		}
		if (!IsDrag && !IsShowTips && !IsPlay)
		{
			TipWaitTime += deltaTime;
			if (TipWaitTime >= 2000f)
			{
				LevelSequencePlayer.PlayLevelSequenceByName("DrawTipsShow");
				IsShowTips = true;
			}
		}
	}

	public void OnDragBeginCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		BeginDragPosition = eventData.pointerPosition;
		BeginValue = StartValue;
		IsDrag = true;
		TipWaitTime = 0f;
		LevelSequencePlayer.PlayLevelSequenceByName("DrawTipsHide");
		IsShowTips = false;
	}

	public void OnDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		MousePosition.X = eventData.pointerPosition.X;
		MousePosition.Y = eventData.pointerPosition.Y;
		float num = (eventData.pointerPosition.X - BeginDragPosition.Value.X) / ScreenX;
		Value = SlideCurve.GetFloatValue(num + BeginValue);
		StartValue = MathUtils.Instance.Clamp(num + BeginValue, 0f, 1f);
		if (Value > PlaySequenceProcess)
		{
			if (IsPlay)
			{
				return;
			}
			IsPlay = true;
			PlayShowSequence();
		}
		float colorChangeProcess = MathUtils.Instance.Clamp((Value - ChangeColorProcess) / (CompleteChangeColorProcess - ChangeColorProcess), 0f, 1f);
		GachaArtBP?.TSUpdateParameters(Value, colorChangeProcess, MousePosition);
	}

	public void OnDragEndCallBack(ULGUIPointerEventData? eventData)
	{
		IsDrag = false;
	}

	public void PlayShowSequence()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		((AActor)GachaArtBP).SetActorHiddenInGame(true);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(true);
		UActorComponent componentByClass = ((UActorComponent)GetDraggable(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		((UUIItem)((componentByClass is UUIItem) ? componentByClass : null)).SetUIActive(false);
		ALevelSequenceActor? showSequence = ShowSequence;
		if (showSequence != null)
		{
			((UMovieSceneSequencePlayer)showSequence.SequencePlayer).Play();
		}
	}

	public void ShowNextView()
	{
		ULevelSequencePlayer? showSequencePlayer = ShowSequencePlayer;
		if (showSequencePlayer != null)
		{
			((UMovieSceneSequencePlayer)showSequencePlayer).Stop();
		}
		CameraController.Instance.SetViewTarget(OriginCameraActor, "ShowNextView", 0f, (EViewTargetBlendFunction)0);
		CloseMe();
		UiManager.Instance.OpenView(EUiViewName.GachaScanView);
	}
}
