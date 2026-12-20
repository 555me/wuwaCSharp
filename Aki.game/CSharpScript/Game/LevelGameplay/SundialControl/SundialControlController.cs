using System;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SundialControl;

public class SundialControlController : UiControllerBase
{
	public const string SEQ_PATH = "/Game/Aki/Scene/InteractionLevel/Animation/Sundial/TPrefab_SM_Sundial_Finish.TPrefab_SM_Sundial_Finish";

	public readonly FName leftTag = new FName("Left");

	public readonly FName rightTag = new FName("Right");

	public readonly FName rollTag = new FName("Roll");

	public readonly FName decalTag = new FName("Decal");

	private SceneInteractionLevel? SceneInteractionInfo;

	private bool IsRotating;

	private Action? StopRotationCallback;

	private Action? OnFinish;

	private static SundialControlController? _Instance;

	public static SundialControlController Instance => _Instance;

	public void GenerateModel(Action loadedCallback)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		UWorld? world = GlobalData.World;
		string text = ((object)SundialControlModel.Instance.ModelConfig.场景交互物.AssetPathName/*cast due to constrained. prefix*/).ToString();
		if (text != null && text.Contains('.'))
		{
			text = text.Split('.')[0];
		}
		bool flag = false;
		ULevelStreamingDynamic val = ULevelStreamingDynamic.LoadLevelInstance((UObject)(object)world, text, Vector.ZeroVector, Rotator.ZeroRotator, ref flag, "", default(TSubclassOf<ULevelStreamingDynamic>));
		if (flag && val != null)
		{
			SceneInteractionInfo = new SceneInteractionLevel();
			SceneInteractionInfo.Init(val, text, Vector.ZeroVectorDouble, Rotator.ZeroRotator, -1, (EKuroSceneInteractionState)0, () =>
			{
				SetupSceneInteractionWhenLoadCompleted(loadedCallback);
			}, afterLoadVisible: true);
		}
	}

	private void SetupSceneInteractionWhenLoadCompleted(Action loadedCallback)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		SceneInteractionInfo.MainActor.D_K2_SetActorLocation(SundialControlModel.Instance.TargetLocation, false, ref WorldGlobal.SweepHitResult, false);
		SceneInteractionInfo.MainActor.K2_SetActorRotation(SundialControlModel.Instance.TargetRotation, false);
		SundialControlModel.Instance.InitRingActors(SceneInteractionInfo);
		loadedCallback();
		SceneInteractionInfo.PlaySceneEffect(ESceneInteractionEffect.Effect3);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnSundialRingChangeShine, (Delegate)new Action<int, bool>(OnSundialRingChangeShine));
		EventSystem.Instance.Add(EEventName.OnSundialRingSwitch, (Delegate)new Action<int>(OnSundialRingSwitch));
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnSundialRingChangeShine, (Delegate)new Action<int, bool>(OnSundialRingChangeShine));
		EventSystem.Instance.Remove(EEventName.OnSundialRingSwitch, (Delegate)new Action<int>(OnSundialRingSwitch));
	}

	private void OnSundialRingChangeShine(int ring, bool isShine)
	{
		ESceneInteractionEffect? eSceneInteractionEffect = null;
		switch (ring)
		{
		case 0:
			eSceneInteractionEffect = ESceneInteractionEffect.Effect0;
			break;
		case 1:
			eSceneInteractionEffect = ESceneInteractionEffect.Effect1;
			break;
		}
		if (eSceneInteractionEffect.HasValue)
		{
			if (isShine)
			{
				SceneInteractionInfo.PlaySceneEffect(eSceneInteractionEffect.Value);
			}
			else
			{
				SceneInteractionInfo.EndSceneEffect(eSceneInteractionEffect.Value);
			}
		}
	}

	private void OnSundialRingSwitch(int ring)
	{
		SceneInteractionInfo.EndSceneEffect((ring == 0) ? ESceneInteractionEffect.Effect4 : ESceneInteractionEffect.Effect3);
		SceneInteractionInfo.PlaySceneEffect((ring == 0) ? ESceneInteractionEffect.Effect3 : ESceneInteractionEffect.Effect4);
	}

	public void DestroyModel()
	{
		if (SceneInteractionInfo != null)
		{
			SceneInteractionInfo.Destroy();
			SceneInteractionInfo = null;
			SundialControlModel.Instance.ClearCacheActor();
		}
	}

	public void SwitchCurrentRing()
	{
		if (!IsRotating)
		{
			SundialControlModel.Instance.ChangeCurrentRingIndex();
		}
	}

	public void SetOnFinishCallback(Action? callback)
	{
		OnFinish = callback;
	}

	public void StartRotate(Action? callback)
	{
		if (!IsRotating)
		{
			IsRotating = true;
			StopRotationCallback = callback;
			SundialControlModel.Instance.SimpleAddCurRingSocket();
		}
	}

	protected override void OnTick(float delta)
	{
		if (IsRotating && SundialControlModel.Instance.RotateCurrentRing(delta))
		{
			IsRotating = false;
			if (StopRotationCallback != null)
			{
				SundialControlModel.Instance.UpdateTips();
				StopRotationCallback();
				StopRotationCallback = null;
			}
		}
	}

	public void ResetAll()
	{
		SundialControlModel.Instance.ResetAll();
	}

	public void PlayFinishAnimation()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (OnFinish != null)
		{
			OnFinish();
		}
		SceneInteractionInfo.EndSceneEffect(ESceneInteractionEffect.Effect3);
		SceneInteractionInfo.EndSceneEffect(ESceneInteractionEffect.Effect4);
		SceneInteractionInfo.PlaySceneEffect(ESceneInteractionEffect.Effect2);
		AActor val = ActorSystem.Instance.Get(ALevelSequenceActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, false);
		ALevelSequenceActor directorActor = (ALevelSequenceActor)(object)((val is ALevelSequenceActor) ? val : null);
		TTimerAction val3 = default;
		ResourceSystem.Instance.LoadAsync<ULevelSequence>("/Game/Aki/Scene/InteractionLevel/Animation/Sundial/TPrefab_SM_Sundial_Finish.TPrefab_SM_Sundial_Finish", (Action<ULevelSequence, string>)((ULevelSequence? result, string _) =>
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			if (result == null || !((UnrealObject)result).IsValid())
			{
				RequestFinish();
			}
			else
			{
				((AActor)directorActor).SetActorTickEnabled(true);
				directorActor.SetSequence(result);
				AActor actorByKey = SceneInteractionInfo.GetActorByKey("Left");
				directorActor.AddBindingByTag(leftTag, actorByKey, false, false);
				AActor actorByKey2 = SceneInteractionInfo.GetActorByKey("Right");
				directorActor.AddBindingByTag(rightTag, actorByKey2, false, false);
				AActor actorByKey3 = SceneInteractionInfo.GetActorByKey("Roll");
				directorActor.AddBindingByTag(rollTag, actorByKey3, false, false);
				AActor actorByKey4 = SceneInteractionInfo.GetActorByKey("Decal");
				directorActor.AddBindingByTag(decalTag, actorByKey4, false, false);
				((UMovieSceneSequencePlayer)directorActor.SequencePlayer).SetPlayRate(1f);
				((UMovieSceneSequencePlayer)directorActor.SequencePlayer).OnFinished.Add((Action)(() =>
				{
					//IL_0017: Unknown result type (might be due to invalid IL or missing references)
					//IL_001c: Unknown result type (might be due to invalid IL or missing references)
					//IL_001e: Expected Obj, but got Unknown
					//IL_0023: Expected Obj, but got Unknown
					TimerSystemInstance instance = TimerSystem.Instance;
					TTimerAction val2 = val3;
					if (val2 == null)
					{
						val3 = (float num) =>
						{
							Instance.RequestFinish();
							ActorSystem.Instance.Put("PlayFinishAnimation", (AActor)(object)directorActor, (TClearFunction)null);
						};
						TTimerAction val4 = val3;
						val3 = val3;
						val2 = val4;
					}
					instance.Delay(val2, 500f, (Stat)null, (string)null, true, 1f);
				}));
				((UMovieSceneSequencePlayer)directorActor.SequencePlayer).Play();
			}
		}), 100, "js_undefined");
	}

	private void RequestFinish(string key = "MainQuest")
	{
		UiGamePlayRequest val = UiGamePlayRequest.Create();
		val.GamePlayKey = key;
		val.Type = (UiGamePlayType)2;
		Net.Instance.Call((ERequestMessageId)15059, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if ((int)((UiGamePlayResponse)msg).ErrorId == 0)
			{
				UiManager.Instance.CloseView(EUiViewName.SundialControlView);
			}
		}), 0);
	}

	public void UpdateViewTips()
	{
		SundialControlModel.Instance.UpdateTips();
	}

	public AActor? GetMainActor()
	{
		return SceneInteractionInfo?.MainActor;
	}

	public static SundialControlController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new SundialControlController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SundialControlController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public SundialControlController()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
	}
}
