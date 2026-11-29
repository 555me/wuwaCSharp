using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Camera;
using UnrealEngine;

public class UiLoginSceneManager : Singleton
{
	private readonly Dictionary<int, TsUiSceneRoleActor> Observers = new Dictionary<int, TsUiSceneRoleActor>();

	private BP_Cinematics_Tick_C CinematicTick;

	private ASpotLight Spotlight1;

	private ASpotLight Spotlight2;

	private int BurstEyeMaterialId;

	private readonly List<int> RoleLoadingFinishList = new List<int>();

	private readonly List<int> HuluHandleList = new List<int>();

	private Action InitRoleFinishDelegate;

	private ALevelSequenceActor? LoginLoopSequence;

	private readonly FName SEQUENCE_CAMERA_TAG = new FName("SequenceCamera");

	private readonly FName CINEMATIC_TICK_TAG = new FName("CinematicTick");

	private readonly FName SPOT_LIGHT1_TAG = new FName("SpotLight1");

	private readonly FName SPOT_LIGHT2_TAG = new FName("SpotLight2");

	private static UiLoginSceneManager? _instance;

	public static UiLoginSceneManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiLoginSceneManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public TsUiSceneRoleActor GetRoleObserver(int roleId)
	{
		if (!Observers.TryGetValue(roleId, out TsUiSceneRoleActor value) && GlobalData.World != null)
		{
			value = UiSceneRoleActorManager.Instance.CreateUiSceneRoleActor(EUiModelUseWay.RoleInLogin);
			Observers[roleId] = value;
		}
		return value;
	}

	private void DestroyCreateCharacterObservers()
	{
		foreach (int huluHandle in HuluHandleList)
		{
			MeshStreamController.Instance.RemoveMeshStreamTask(huluHandle);
		}
		foreach (TsUiSceneRoleActor value in Observers.Values)
		{
			int roleActorIndex = value.GetRoleActorIndex();
			UiSceneRoleActorManager.Instance.DestroyUiSceneRoleActor(roleActorIndex);
		}
		RoleLoadingFinishList.Clear();
		Observers.Clear();
	}

	public void InitCinematicTick()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		CinematicTick = ActorSystem.Instance.Get<BP_Cinematics_Tick_C>(BP_Cinematics_Tick_C.StaticClass(), new FTransformDouble(), (AActor)null, true);
		Spotlight1 = ActorSystem.Instance.Get<ASpotLight>(ASpotLight.StaticClass(), new FTransformDouble(), (AActor)null, true);
		Spotlight2 = ActorSystem.Instance.Get<ASpotLight>(ASpotLight.StaticClass(), new FTransformDouble(), (AActor)null, true);
	}

	private void BindCinematicTick()
	{
		IReadOnlyList<int> initialRoles = CreateCharacterConfig.Instance.GetInitialRoles();
		int roleId = initialRoles[0];
		int roleId2 = initialRoles[1];
		CinematicTick.UISceneRole_2 = GetActorMeshComponent(roleId2);
		CinematicTick.UISceneRole = GetActorMeshComponent(roleId);
		CinematicTick.Is_Tick = 1;
	}

	private USkeletalMeshComponent GetActorMeshComponent(int roleId)
	{
		return (Observers[roleId].Model?.CheckGetComponent<UiModelActorComponent>())?.MainMeshComponent;
	}

	private void DestroyCinematicTick()
	{
		if (CinematicTick != null)
		{
			ActorSystem.Instance.Put("UiLoginSceneManager.DestroyCinematicTick1", (AActor)(object)CinematicTick, (TClearFunction)null);
			CinematicTick = null;
		}
		if (Spotlight1 != null)
		{
			ActorSystem.Instance.Put("UiLoginSceneManager.DestroyCinematicTick2", (AActor)(object)Spotlight1, (TClearFunction)null);
			Spotlight1 = null;
		}
		if (Spotlight2 != null)
		{
			ActorSystem.Instance.Put("UiLoginSceneManager.DestroyCinematicTick3", (AActor)(object)Spotlight2, (TClearFunction)null);
			Spotlight2 = null;
		}
	}

	public void InitRoleObservers(Action delegateAction = null)
	{
		InitRoleFinishDelegate = delegateAction;
		DestroyCreateCharacterObservers();
		IReadOnlyList<int> initialRoles = CreateCharacterConfig.Instance.GetInitialRoles();
		int roleId = initialRoles[0];
		CreateRoleObserver(roleId, "GirlCase");
		int roleId2 = initialRoles[1];
		CreateRoleObserver(roleId2, "BoyCase");
	}

	private void CreateRoleObserver(int roleId, string tag)
	{
		TsUiSceneRoleActor observer = GetRoleObserver(roleId);
		UiModelBase model = observer.Model;
		(model?.CheckGetComponent<UiRoleLoadComponent>())?.LoadModelByRoleConfigId(roleId, -1, waitMeshStreaming: false, () =>
		{
			TArray<USkeletalMesh> val = ((model.CheckGetComponent<UiRoleHuluComponent>()?.GetHuluHandle()?.Model)?.CheckGetComponent<UiModelLoadComponent>())?.GetModelAllMesh();
			if (val != null)
			{
				MeshStreamTaskContext context = new MeshStreamTaskContext
				{
					SkeletalMeshes = val,
					OnTaskFinish = () =>
					{
						model.CheckGetComponent<UiRoleHuluComponent>()?.SetActive(isActive: true);
					}
				};
				int item = MeshStreamController.Instance.AddMeshStreamTask(context);
				HuluHandleList.Add(item);
			}
			UiModelUtil.Instance.SetVisible(model, visible: true);
			model.CheckGetComponent<UiRoleStateMachineComponent>()?.SetState(EPerformanceRoleState.CreateRole_Idle);
			UiModelActorComponent uiModelActorComponent = observer.Model?.CheckGetComponent<UiModelActorComponent>();
			uiModelActorComponent?.SetTransformByTag(tag);
			if (uiModelActorComponent?.MainMeshComponent != null)
			{
				uiModelActorComponent.MainMeshComponent.KuroLodMask = 1;
				uiModelActorComponent.MainMeshComponent.KuroAnimInstanceLod = 1;
			}
			RoleLoadingFinishList.Add(roleId);
			if (RoleLoadingFinishList.Count >= 2)
			{
				BindCinematicTick();
				InitRoleFinishDelegate?.Invoke();
				InitRoleFinishDelegate = null;
			}
		});
	}

	public void PlayRoleMontage(int roleId, EPerformanceRoleState roleState)
	{
		(GetRoleObserver(roleId).Model?.CheckGetComponent<UiRoleStateMachineComponent>())?.SetState(roleState);
	}

	public int SetRoleRenderingMaterial(int roleId, string effectId)
	{
		TsUiSceneRoleActor roleObserver = GetRoleObserver(roleId);
		return UiModelUtil.Instance.SetRenderingMaterial(roleObserver.Model, effectId);
	}

	public void RemoveRoleRenderingMaterial(int roleId, int materialId)
	{
		TsUiSceneRoleActor roleObserver = GetRoleObserver(roleId);
		UiModelUtil.Instance.RemoveRenderingMaterial(roleObserver.Model, materialId);
	}

	public void RemoveRoleRenderingMaterialWithEnding(int roleId, int materialId)
	{
		(GetRoleObserver(roleId).Model?.CheckGetComponent<UiModelRenderingMaterialComponent>())?.RemoveRenderingMaterialWithEnding(materialId);
	}

	public int SetHuluRenderingMaterial(int roleId, string materialId)
	{
		SkeletalObserverHandle huluHandle = GetRoleObserver(roleId).Model.CheckGetComponent<UiRoleHuluComponent>().GetHuluHandle();
		return UiModelUtil.Instance.SetRenderingMaterial(huluHandle.Model, materialId);
	}

	public void RemoveHuluRenderingMaterialWithEnding(int roleId, int materialId)
	{
		GetRoleObserver(roleId).Model.CheckGetComponent<UiRoleHuluComponent>().GetHuluHandle().Model.CheckGetComponent<UiModelRenderingMaterialComponent>().RemoveRenderingMaterialWithEnding(materialId);
	}

	public void SetBurstEyeMaterialId(int materialId)
	{
		BurstEyeMaterialId = materialId;
	}

	public int GetBurstEyeMaterialId()
	{
		return BurstEyeMaterialId;
	}

	public void LoadSequenceAsync(string resourceId, Action callBack = null, bool playReverse = false, Action startCallBack = null)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		ResourceSystem.Instance.LoadAsync<ULevelSequence>(resourcePath, (Action<ULevelSequence, string>)((ULevelSequence? levelSequenceObject, string path) =>
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected Obj, but got Unknown
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Expected Obj, but got Unknown
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			if (levelSequenceObject == null || !((UnrealObject)levelSequenceObject).IsValid())
			{
				Log.Instance.Error((ELogModule)181, (ELogAuthor)10, "登录场景Sequence异步加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
				startCallBack?.Invoke();
				callBack?.Invoke();
			}
			else
			{
				startCallBack?.Invoke();
				ALevelSequenceActor val = new ALevelSequenceActor();
				ULevelSequencePlayer.CreateLevelSequencePlayer((UObject)(object)GlobalData.World, levelSequenceObject, new FMovieSceneSequencePlaybackSettings(), ref val);
				ALevelSequenceActor val2 = val;
				val2.ResetBindings();
				ULevelSequence sequence = val2.GetSequence();
				if (((UMovieSceneSequence)sequence).HasBindingTag(SEQUENCE_CAMERA_TAG, true))
				{
					BP_CineCamera_C cineCamera = ((Entity)CameraController.Instance.MainModel.WidgetCamera).GetComponent<WidgetCameraDisplayComponent>().CineCamera;
					val2.AddBindingByTag(SEQUENCE_CAMERA_TAG, (AActor)(object)cineCamera, false, false);
				}
				if (CinematicTick != null && ((UMovieSceneSequence)sequence).HasBindingTag(CINEMATIC_TICK_TAG, true))
				{
					val2.AddBindingByTag(CINEMATIC_TICK_TAG, (AActor)(object)CinematicTick, false, false);
				}
				if (Spotlight1 != null && ((UMovieSceneSequence)sequence).HasBindingTag(SPOT_LIGHT1_TAG, true))
				{
					val2.AddBindingByTag(SPOT_LIGHT1_TAG, (AActor)(object)Spotlight1, false, false);
				}
				if (Spotlight2 != null && ((UMovieSceneSequence)sequence).HasBindingTag(SPOT_LIGHT2_TAG, true))
				{
					val2.AddBindingByTag(SPOT_LIGHT2_TAG, (AActor)(object)Spotlight2, false, false);
				}
				if (callBack != null)
				{
					((UMovieSceneSequencePlayer)val2.SequencePlayer).OnFinished.Add(callBack);
				}
				if (playReverse)
				{
					((UMovieSceneSequencePlayer)val2.SequencePlayer).PlayReverse();
				}
				else
				{
					((UMovieSceneSequencePlayer)val2.SequencePlayer).Play();
				}
				if (LoginLoopSequence != null)
				{
					((UMovieSceneSequencePlayer)LoginLoopSequence.SequencePlayer).StopAtCurrentTime();
					BlendCameraSequence();
				}
			}
		}), 100, "js_undefined");
	}

	public void PlayLoginLoopSequence()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("LevelSequence_Login");
		ResourceSystem.Instance.LoadAsync<ULevelSequence>(resourcePath, (Action<ULevelSequence, string>)((ULevelSequence? levelSequenceObject, string path) =>
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected Obj, but got Unknown
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected Obj, but got Unknown
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			if (levelSequenceObject == null || !((UnrealObject)levelSequenceObject).IsValid())
			{
				Log.Instance.Error((ELogModule)181, (ELogAuthor)10, "登录场景Sequence异步加载失败", new ReadOnlySpan<(string, object)>(("path", (object)path)));
			}
			else
			{
				ALevelSequenceActor loginLoopSequence = new ALevelSequenceActor();
				ULevelSequencePlayer.CreateLevelSequencePlayer((UObject)(object)GlobalData.World, levelSequenceObject, new FMovieSceneSequencePlaybackSettings(), ref loginLoopSequence);
				LoginLoopSequence = loginLoopSequence;
				LoginLoopSequence.ResetBindings();
				BP_CineCamera_C cineCamera = ((Entity)CameraController.Instance.MainModel.WidgetCamera).GetComponent<WidgetCameraDisplayComponent>().CineCamera;
				LoginLoopSequence.AddBindingByTag(SEQUENCE_CAMERA_TAG, (AActor)(object)cineCamera, false, false);
				((UMovieSceneSequencePlayer)LoginLoopSequence.SequencePlayer).PlayLooping(-1);
				CameraController.Instance.EnterCameraMode(ECustomCameraMode.Widget, 0f, (EViewTargetBlendFunction)0);
				Log.Instance.Info((ELogModule)181, (ELogAuthor)10, "播放进入循环缓动镜头", default(ReadOnlySpan<(string, object)>));
			}
		}), 100, "js_undefined");
	}

	private void BlendCameraSequence()
	{
		APlayerController playerController = UGameplayStatics.GetPlayerController((UObject)(object)GlobalData.World, 0);
		if (playerController == null)
		{
			Log.Instance.Error((ELogModule)181, (ELogAuthor)10, "[BlendCameraSequence]混合相机动画失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BP_CineCamera_C cineCamera = ((Entity)CameraController.Instance.MainModel.WidgetCamera).GetComponent<WidgetCameraDisplayComponent>().CineCamera;
		playerController.SetViewTargetWithBlend((AActor)(object)cineCamera, 0.5f, (EViewTargetBlendFunction)0, 0f, true, true);
	}

	public void Destroy()
	{
		DestroyCreateCharacterObservers();
		DestroyCinematicTick();
		if (LoginLoopSequence != null)
		{
			((AActor)LoginLoopSequence).K2_DestroyActor();
			LoginLoopSequence = null;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiLoginSceneManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiLoginSceneManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public UiLoginSceneManager()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
	}
}
