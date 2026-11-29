using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemExhibitComponent : EntityComponent
{
	private const string EXHIBIT_ACTOR_REFERENCE_KEY = "Model";

	protected SceneItemActorComponent? ActorComp;

	protected CreatureDataComponent? CreatureDataComp;

	protected SceneItemStateComponent? StateComponent;

	protected ExhibitComponent? ExhibitData;

	private AActor? ExhibitActor;

	private int LoadHandleId = UiModelResourcesManager.Instance.InvalidValue;

	private int MeshStreamTaskId = -1;

	private int AnimHandleId = UiModelResourcesManager.Instance.InvalidValue;

	private int SecondAnimHandleId = UiModelResourcesManager.Instance.InvalidValue;

	public CharRenderingComponent? CharRenderingComponent;

	protected List<USkeletalMeshComponent> SkeletonComponentList = new List<USkeletalMeshComponent>();

	private bool CanSelfRotate;

	private float DeltaSecondRotate;

	private readonly Rotator Rotator = Rotator.Create();

	private string EffectPath = "";

	private readonly Transform EffectTransform = Transform.Create();

	private int EffectHandleId;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CreateEntityData p = args.GetP1<CreateEntityData>();
		object? param = p.GetParam<SceneItemExhibitComponent>();
		ExhibitData = (ExhibitComponent?)((param is ExhibitComponent) ? param : null);
		if (ExhibitData == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)59, "SceneItemExhibitComponent ExhibitData is undefined", default(ReadOnlySpan<(string, object)>));
		}
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		StateComponent = ((EntityComponent)this).Entity.GetComponent<SceneItemStateComponent>();
		return true;
	}

	protected override void OnActivate()
	{
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, OnSceneInteractionShowCompleted);
	}

	private void InitSkeletalMeshComponent()
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		AActor val = (ActorComp?.GetInteractionMainActor() as SceneInteractionActor)?.GetActorByKey("Model");
		if (val == null)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)59, "SceneItemExhibitComponent exhibitActor is undefined", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IExhibitEffect val2 = null;
		IExhibitItemType exhibitConfig = ExhibitData.ExhibitConfig;
		IWeaponExhibitConfig val3 = (IWeaponExhibitConfig)(object)((exhibitConfig is IWeaponExhibitConfig) ? exhibitConfig : null);
		if (val3 != null)
		{
			val2 = val3.ActiveEffect;
		}
		else
		{
			IExhibitItemType exhibitConfig2 = ExhibitData.ExhibitConfig;
			IPhantomExhibitConfig val4 = (IPhantomExhibitConfig)(object)((exhibitConfig2 is IPhantomExhibitConfig) ? exhibitConfig2 : null);
			if (val4 != null)
			{
				val2 = val4.ActiveEffect;
			}
		}
		if (val2 != null)
		{
			EffectPath = val2.Path;
			Vector val5 = Vector.Create((double)val2.Offset.X.GetValueOrDefault(), (double)val2.Offset.Y.GetValueOrDefault(), (double)val2.Offset.Z.GetValueOrDefault());
			EffectTransform.SetLocation((IVector)(object)ActorComp.Owner.D_K2_GetActorLocation());
			EffectTransform.GetLocation().Addition(val5, EffectTransform.GetLocation());
			EffectTransform.SetScale3D((IVector)(object)Vector.Create((double)val2.Scale, (double)val2.Scale, (double)val2.Scale));
		}
		val.SetActorTickEnabled(true);
		((FTickFunction)val.PrimaryActorTick).bCanEverTick = true;
		ExhibitActor = val;
		if (CreatureDataComp.ExhibitionItemId <= 0)
		{
			HideSkeletalMeshComponent();
		}
		else
		{
			RefreshSkeletalMeshComponent(CreatureDataComp.ExhibitionItemId, forceRefresh: true);
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (ExhibitActor != null && CanSelfRotate && DeltaSecondRotate != 0f)
		{
			float yaw = DeltaSecondRotate * delta;
			Rotator.Yaw = yaw;
			ExhibitActor.K2_AddActorLocalRotation(Rotator.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
		}
	}

	protected void OnDeactivate()
	{
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, OnSceneInteractionShowCompleted);
	}

	protected override bool OnEnd()
	{
		CancelPreLoad();
		DestroyMeshComponent(SkeletonComponentList, ExhibitActor);
		CharRenderingComponent? charRenderingComponent = CharRenderingComponent;
		if (charRenderingComponent != null)
		{
			((UActorComponent)charRenderingComponent).K2_DestroyComponent((UObject)(object)ExhibitActor);
		}
		ReleaseEffect();
		return true;
	}

	private void ReleaseEffect()
	{
		if (EffectSystem.Instance.IsValid(EffectHandleId))
		{
			EffectSystem.Instance.StopEffectById(EffectHandleId, "SceneItemExhibitComponent", immediately: true);
			Log.Instance.Info((ELogModule)76, (ELogAuthor)59, "SceneItemExhibitComponent ReleaseEffect EffectHandleId", new ReadOnlySpan<(string, object)>(("EffectHandleId", (object)EffectHandleId)));
			EffectHandleId = 0;
		}
	}

	public void RefreshSkeletalMeshComponent(int id, bool forceRefresh = false)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (ExhibitData != null && (CreatureDataComp.ExhibitionItemId != id || forceRefresh))
		{
			if (CharRenderingComponent == null)
			{
				CharRenderingComponent = CreateUiModelCharRenderingComponent();
			}
			CreatureDataComp.ExhibitionItemId = id;
			ReleaseEffect();
			if ((int)ExhibitData.ExhibitConfig.Type == 1)
			{
				LoadWeaponSkeletalMesh(id);
			}
			else if ((int)ExhibitData.ExhibitConfig.Type == 0)
			{
				LoadPhantomSkeletalMesh(id);
				SetExhibitShowEffect(isActive: true);
			}
		}
	}

	public void HideSkeletalMeshComponent()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)ExhibitData.ExhibitConfig.Type == 0)
		{
			SetExhibitShowEffect(isActive: false);
		}
		CreatureDataComp.ExhibitionItemId = 0;
		CanSelfRotate = false;
		StopAnimation();
		CancelPreLoad();
		if (SkeletonComponentList.Count == 0)
		{
			return;
		}
		foreach (USkeletalMeshComponent skeletonComponent in SkeletonComponentList)
		{
			((USceneComponent)skeletonComponent).SetHiddenInGame(true, false);
		}
	}

	private CharRenderingComponent CreateUiModelCharRenderingComponent()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		CharRenderingComponent charRenderingComponent = ExhibitActor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(global::CharRenderingComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) as CharRenderingComponent;
		charRenderingComponent.Init(ECharacterRenderingType.Npc);
		((UActorComponent)charRenderingComponent).SetComponentTickEnabled(true);
		return charRenderingComponent;
	}

	private void LoadWeaponSkeletalMesh(int id)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		CanSelfRotate = false;
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(id);
		List<int> modelIdList = new List<int>();
		List<string> list = new List<string>();
		switch (itemDataTypeByConfigId)
		{
		case InventoryDefine.EItemDataType.WeaponItem:
		{
			Nullable weaponItemConfig = InventoryConfig.Instance.GetWeaponItemConfig(id);
			if (!weaponItemConfig.HasValue)
			{
				Log.Instance.Error((ELogModule)76, (ELogAuthor)59, "WeaponConfig is undefined", new ReadOnlySpan<(string, object)>(("id", (object)id)));
				return;
			}
			WeaponConf value2 = weaponItemConfig.Value;
			modelIdList = new List<int>(value2.ModelsIter());
			value2 = weaponItemConfig.Value;
			list = new List<string>(value2.StandAnimIter());
			break;
		}
		case InventoryDefine.EItemDataType.WeaponSkinItem:
		{
			Nullable config = ConfigWeaponSkinById.GetConfig(id, true);
			if (!config.HasValue)
			{
				Log.Instance.Error((ELogModule)76, (ELogAuthor)59, "WeaponSkinConfig is undefined", new ReadOnlySpan<(string, object)>(("id", (object)id)));
				return;
			}
			WeaponSkin value = config.Value;
			modelIdList = new List<int>(value.ModelsIter());
			value = config.Value;
			list = new List<string>(value.StandAnimIter());
			break;
		}
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", id);
			buffer[1] = ("itemType", itemDataTypeByConfigId);
			instance.Error((ELogModule)76, (ELogAuthor)59, "Invalid ItemType", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		}
		ExhibitActor.SetActorHiddenInGame(true);
		CharRenderingComponent?.ResetAllRenderingState();
		StopAnimation();
		CancelPreLoad();
		if (modelIdList.Count <= 0)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)59, "ModelIdList is empty", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return;
		}
		if (list.Count <= 0)
		{
			LoadModelByModelId(modelIdList, () =>
			{
				ExhibitActor.SetActorHiddenInGame(false);
				AnimHandleId = UiModelResourcesManager.Instance.InvalidValue;
				LoadHandleId = UiModelResourcesManager.Instance.InvalidValue;
				MeshStreamTaskId = -1;
				WeaponLoadComplete(id, new List<UAnimationAsset>());
			});
			return;
		}
		LoadWeaponAnimList(list, (List<UAnimationAsset> animList) =>
		{
			LoadModelByModelId(modelIdList, () =>
			{
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				ExhibitActor.SetActorHiddenInGame(false);
				ExhibitActor.K2_SetActorRotation(FRotator.ZeroRotator, false);
				AnimHandleId = UiModelResourcesManager.Instance.InvalidValue;
				LoadHandleId = UiModelResourcesManager.Instance.InvalidValue;
				MeshStreamTaskId = -1;
				WeaponLoadComplete(id, animList);
			});
		});
	}

	private void LoadWeaponAnimList(List<string> standAnimList, Action<List<UAnimationAsset>> callback)
	{
		List<UAnimationAsset> animList = new List<UAnimationAsset>();
		if (standAnimList.Count <= 0)
		{
			callback(animList);
		}
		LoadAnimByAnimPath(standAnimList[0], (UAnimationAsset animAsset) =>
		{
			animList.Add(animAsset);
			if (standAnimList.Count == animList.Count)
			{
				callback(animList);
			}
		});
		if (standAnimList.Count <= 1)
		{
			return;
		}
		LoadSecondAnimByAnimPath(standAnimList[1], (UAnimationAsset animAsset) =>
		{
			animList.Add(animAsset);
			if (standAnimList.Count == animList.Count)
			{
				callback(animList);
			}
		});
	}

	private void WeaponLoadComplete(int itemId, List<UAnimationAsset> animList)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		if (SkeletonComponentList.Count == 0)
		{
			return;
		}
		WeaponConf value = WeaponConfig.Instance.GetWeaponConfigByItemId(itemId).Value;
		Nullable config = ConfigExhibitWeaponTransformById.GetConfig(value.TransformId, true);
		List<Transform> weaponExhibitTransform = GetWeaponExhibitTransform(config.Value, SkeletonComponentList.Count > 1);
		if (weaponExhibitTransform.Count != SkeletonComponentList.Count)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)59, "WeaponLoadComplete transformList length not equal SkeletonComponentList length", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
			return;
		}
		for (int i = 0; i < SkeletonComponentList.Count; i++)
		{
			USkeletalMeshComponent val = SkeletonComponentList[i];
			FTransform val2 = weaponExhibitTransform[i].ToUeTransformOld();
			((USceneComponent)val).K2_SetRelativeTransform(ref val2, false, ref WorldGlobal.SweepHitResult, false);
			val.SetAnimationMode((EAnimationMode)1);
			if (animList.Count > i)
			{
				val.PlayAnimation(animList[i], true);
			}
		}
		CanSelfRotate = true;
		ExhibitWeaponTransform value2 = config.Value;
		float deltaSecondRotate;
		if (value2.RotateTime == 0)
		{
			deltaSecondRotate = 0f;
		}
		else
		{
			value2 = config.Value;
			deltaSecondRotate = 360f / (float)value2.RotateTime;
		}
		DeltaSecondRotate = deltaSecondRotate;
	}

	private void LoadPhantomSkeletalMesh(int id)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (ExhibitData == null)
		{
			return;
		}
		ExhibitActor.SetActorHiddenInGame(true);
		Nullable config = PhantomBattleConfig.Instance.GetPhantomItemById(id);
		StopAnimation();
		CancelPreLoad();
		PhantomItem value = config.Value;
		LoadAnimByAnimPath(value.StandAnim, (UAnimationAsset animAsset) =>
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			SceneItemExhibitComponent sceneItemExhibitComponent = this;
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			ref int reference = ref span[index];
			PhantomItem value2 = config.Value;
			reference = value2.MeshId;
			sceneItemExhibitComponent.LoadModelByModelId(list, () =>
			{
				ExhibitActor.SetActorHiddenInGame(false);
				AnimHandleId = UiModelResourcesManager.Instance.InvalidValue;
				LoadHandleId = UiModelResourcesManager.Instance.InvalidValue;
				MeshStreamTaskId = -1;
				PhantomLoadComplete(animAsset);
			});
		});
	}

	private void PhantomLoadComplete(UAnimationAsset animAsset)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (SkeletonComponentList.Count != 0)
		{
			USkeletalMeshComponent val = SkeletonComponentList[0];
			Transform phantomSkeletalMeshTransform = GetPhantomSkeletalMeshTransform(CreatureDataComp.ExhibitionItemId);
			FTransform val2 = phantomSkeletalMeshTransform.ToUeTransformOld();
			((USceneComponent)val).K2_SetRelativeTransform(ref val2, false, ref WorldGlobal.SweepHitResult, false);
			val.SetAnimationMode((EAnimationMode)1);
			val.PlayAnimation(animAsset, true);
		}
	}

	private void LoadModelByModelId(List<int> modelIdList, Action finishCallBack)
	{
		List<string> meshPathList = new List<string>();
		foreach (int modelId in modelIdList)
		{
			string text = ((FSoftObjectPtr)ModelUtil.GetModelConfig(modelId).网格体).ToAssetPathName();
			if (string.IsNullOrEmpty(text))
			{
				Log.Instance.Error((ELogModule)76, (ELogAuthor)59, "SceneItemExhibitComponent meshPath is empty", new ReadOnlySpan<(string, object)>(("modelId", (object)modelId)));
			}
			else
			{
				meshPathList.Add(text);
			}
		}
		CancelPreLoad();
		LoadHandleId = UiModelResourcesManager.Instance.LoadUiModelResources(meshPathList, (EUiRoleLoadResult result, Dictionary<string, UObject>? resultMap) =>
		{
			List<USkeletalMesh> list = new List<USkeletalMesh>();
			foreach (string item in meshPathList)
			{
				UObject obj = resultMap?[item];
				USkeletalMesh val = (USkeletalMesh)(object)((obj is USkeletalMesh) ? obj : null);
				if (val == null)
				{
					Log.Instance.Error((ELogModule)76, (ELogAuthor)59, "SceneItemExhibitComponent LoadUiModelResources mesh is undefined", new ReadOnlySpan<(string, object)>(("meshPath", (object)item)));
				}
				else
				{
					list.Add(val);
				}
			}
			CancelPreMeshStreaming();
			DestroyMeshComponent(SkeletonComponentList, ExhibitActor);
			CreateSkeletalMeshComponentList(ExhibitActor, list);
			MeshStreamTaskContext meshStreamTaskContext = new MeshStreamTaskContext();
			TArray<USkeletalMesh> val2 = new TArray<USkeletalMesh>();
			foreach (USkeletalMesh item2 in list)
			{
				val2.Add(item2);
			}
			meshStreamTaskContext.SkeletalMeshes = val2;
			meshStreamTaskContext.OnTaskFinish = finishCallBack;
			MeshStreamTaskId = MeshStreamController.Instance.AddMeshStreamTask(meshStreamTaskContext);
		}, (EResourceLoadPriority)100);
	}

	private void CreateSkeletalMeshComponentList(AActor actor, List<USkeletalMesh> meshList)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		foreach (USkeletalMesh mesh in meshList)
		{
			UActorComponent val = actor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
			USkeletalMeshComponent val2 = (USkeletalMeshComponent)(object)((val is USkeletalMeshComponent) ? val : null);
			((USkinnedMeshComponent)val2).SetSkeletalMesh(mesh, true);
			((USkinnedMeshComponent)val2).bConsiderAllBodiesForBounds = true;
			val2.KuroMaterialControllerUpdateGroupMode = (EKuroMaterialControllerUpdateGroupMode)1;
			((USceneComponent)val2).SetHiddenInGame(false, false);
			((UActorComponent)val2).SetComponentTickEnabled(true);
			AttachToCharRenderingComponent(val2);
			SkeletonComponentList.Add(val2);
		}
	}

	private void AttachToCharRenderingComponent(USkeletalMeshComponent skeletalComponent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if ((int)ExhibitData.ExhibitConfig.Type == 1)
		{
			CharRenderingComponent.AddComponent("WeaponCase0", (UMeshComponent)(object)skeletalComponent);
		}
		else if ((int)ExhibitData.ExhibitConfig.Type == 0)
		{
			CharRenderingComponent.AddComponent("CharacterMesh0", (UMeshComponent)(object)skeletalComponent);
		}
	}

	private void DestroyMeshComponent(List<USkeletalMeshComponent> meshCompList, AActor actor)
	{
		foreach (USkeletalMeshComponent meshComp in meshCompList)
		{
			((UActorComponent)meshComp).K2_DestroyComponent((UObject)(object)actor);
		}
		meshCompList.Clear();
	}

	private void CancelPreLoad()
	{
		if (AnimHandleId != UiModelResourcesManager.Instance.InvalidValue)
		{
			ResourceSystem.Instance.CancelAsyncLoad(AnimHandleId);
			AnimHandleId = UiModelResourcesManager.Instance.InvalidValue;
		}
		if (SecondAnimHandleId != UiModelResourcesManager.Instance.InvalidValue)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SecondAnimHandleId);
			SecondAnimHandleId = UiModelResourcesManager.Instance.InvalidValue;
		}
		if (LoadHandleId != UiModelResourcesManager.Instance.InvalidValue)
		{
			UiModelResourcesManager.Instance.CancelUiModelResourceLoad(LoadHandleId);
			LoadHandleId = UiModelResourcesManager.Instance.InvalidValue;
		}
		CancelPreMeshStreaming();
	}

	private void StopAnimation()
	{
		foreach (USkeletalMeshComponent skeletonComponent in SkeletonComponentList)
		{
			skeletonComponent.Stop();
		}
	}

	private void CancelPreMeshStreaming()
	{
		if (MeshStreamTaskId != -1)
		{
			MeshStreamController.Instance.RemoveMeshStreamTask(MeshStreamTaskId);
			MeshStreamTaskId = -1;
		}
	}

	private void LoadAnimByAnimPath(string standAnim, Action<UAnimationAsset> finishCallBack)
	{
		AnimHandleId = ResourceSystem.Instance.LoadAsync<UAnimationAsset>(standAnim, (Action<UAnimationAsset, string>)((UAnimationAsset? animAsset, string path) =>
		{
			if (animAsset == null)
			{
				Log.Instance.Error((ELogModule)76, (ELogAuthor)59, "SceneItemExhibitComponent LoadAnimByModelId animAsset is undefined", new ReadOnlySpan<(string, object)>(("standAnim", (object)standAnim)));
			}
			else
			{
				finishCallBack(animAsset);
			}
		}), (EResourceLoadPriority)100, "Ui.PhantomUi");
	}

	private void LoadSecondAnimByAnimPath(string secondAnim, Action<UAnimationAsset> finishCallBack)
	{
		SecondAnimHandleId = ResourceSystem.Instance.LoadAsync<UAnimationAsset>(secondAnim, (Action<UAnimationAsset, string>)((UAnimationAsset? animAsset, string path) =>
		{
			if (animAsset == null)
			{
				Log.Instance.Error((ELogModule)76, (ELogAuthor)59, "SceneItemExhibitComponent LoadSecondAnimByModelId animAsset is undefined", new ReadOnlySpan<(string, object)>(("secondAnim", (object)secondAnim)));
			}
			else
			{
				finishCallBack(animAsset);
			}
		}), (EResourceLoadPriority)100, "Ui.PhantomUi");
	}

	private List<Transform> GetWeaponExhibitTransform(ExhibitWeaponTransform transformConfig, bool hasSubMesh)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		List<Transform> list = new List<Transform>();
		Vector value = transformConfig.Location.Value;
		double num = value.X;
		value = transformConfig.Location.Value;
		double num2 = value.Y;
		value = transformConfig.Location.Value;
		Vector val = Vector.Create(num, num2, (double)value.Z);
		value = transformConfig.Rotation.Value;
		float y = value.Y;
		value = transformConfig.Rotation.Value;
		float z = value.Z;
		value = transformConfig.Rotation.Value;
		Rotator val2 = Rotator.Create(y, z, value.X);
		Vector val3 = Vector.Create((double)transformConfig.Size, (double)transformConfig.Size, (double)transformConfig.Size);
		Transform item = Transform.Create((IQuat)(object)val2.Quaternion((Quat)null), (IVector)(object)val, (IVector)(object)val3);
		list.Add(item);
		if (!hasSubMesh)
		{
			return list;
		}
		value = transformConfig.ScabbardOffset.Value;
		double num3 = value.X;
		value = transformConfig.ScabbardOffset.Value;
		double num4 = value.Y;
		value = transformConfig.ScabbardOffset.Value;
		Vector val4 = Vector.Create(num3, num4, (double)value.Z);
		value = transformConfig.ScabbardRotationOffset.Value;
		float y2 = value.Y;
		value = transformConfig.ScabbardRotationOffset.Value;
		float z2 = value.Z;
		value = transformConfig.ScabbardRotationOffset.Value;
		Transform item2 = Transform.Create((IQuat)(object)Rotator.Create(y2, z2, value.X).Quaternion((Quat)null), (IVector)(object)val4, (IVector)(object)val3);
		list.Add(item2);
		return list;
	}

	private Transform GetPhantomSkeletalMeshTransform(int itemId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem value = InventoryConfig.Instance.GetPhantomItemConfig(itemId).Value;
		Nullable config = ConfigExhibitPhantomById.GetConfig(value.MonsterId, true);
		ExhibitPhantom value2 = config.Value;
		float[] locationArray = value2.GetLocationArray();
		Vector val = Vector.Create((double)locationArray[0], (double)locationArray[1], (double)locationArray[2]);
		value2 = config.Value;
		float[] rotatorArray = value2.GetRotatorArray();
		Rotator val2 = Rotator.Create(rotatorArray[0], rotatorArray[1], rotatorArray[2]);
		value2 = config.Value;
		float[] zoomArray = value2.GetZoomArray();
		Vector val3 = Vector.Create((double)zoomArray[0], (double)zoomArray[1], (double)zoomArray[2]);
		return Transform.Create((IQuat)(object)val2.Quaternion((Quat)null), (IVector)(object)val, (IVector)(object)val3);
	}

	public void SetExhibitShowEffect(bool isActive)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (isActive)
		{
			if (!EffectSystem.Instance.IsValid(EffectHandleId) && !string.IsNullOrEmpty(EffectPath))
			{
				EffectHandleId = EffectSystem.Instance.SpawnEffect((UObject?)(object)ActorComp.Owner, new Nullable(EffectTransform.ToUeTransform()), EffectPath, "SceneItemExhibitComponent");
				Log.Instance.Info((ELogModule)76, (ELogAuthor)59, "SceneItemExhibitComponent SetExhibitShowEffect EffectHandleId", new ReadOnlySpan<(string, object)>(("EffectHandleId", (object)EffectHandleId)));
			}
		}
		else
		{
			ReleaseEffect();
		}
	}

	private void OnSceneInteractionShowCompleted()
	{
		InitSkeletalMeshComponent();
	}

	public IExhibitItemType? GetExhibitConfig()
	{
		if (ExhibitData == null)
		{
			return null;
		}
		return ExhibitData.ExhibitConfig;
	}

	public int GetItemId()
	{
		return CreatureDataComp.ExhibitionItemId;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemExhibitComponent sceneItemExhibitComponent = (SceneItemExhibitComponent)(object)componentTemplate;
		if (sceneItemExhibitComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemExhibitComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (sceneItemExhibitComponent.StateComponent == null)
		{
			StateComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComponent), "StateComponent"))
		{
			return false;
		}
		if (sceneItemExhibitComponent.ExhibitData == null)
		{
			ExhibitData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ExhibitData), "ExhibitData"))
		{
			return false;
		}
		if (sceneItemExhibitComponent.ExhibitActor == null)
		{
			ExhibitActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ExhibitActor), "ExhibitActor"))
		{
			return false;
		}
		LoadHandleId = sceneItemExhibitComponent.LoadHandleId;
		MeshStreamTaskId = sceneItemExhibitComponent.MeshStreamTaskId;
		AnimHandleId = sceneItemExhibitComponent.AnimHandleId;
		SecondAnimHandleId = sceneItemExhibitComponent.SecondAnimHandleId;
		CharRenderingComponent = sceneItemExhibitComponent.CharRenderingComponent;
		if (sceneItemExhibitComponent.SkeletonComponentList == null)
		{
			SkeletonComponentList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkeletonComponentList), "SkeletonComponentList"))
		{
			return false;
		}
		CanSelfRotate = sceneItemExhibitComponent.CanSelfRotate;
		DeltaSecondRotate = sceneItemExhibitComponent.DeltaSecondRotate;
		if (sceneItemExhibitComponent.Rotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Rotator), "Rotator"))
		{
			return false;
		}
		EffectPath = sceneItemExhibitComponent.EffectPath;
		if (sceneItemExhibitComponent.EffectTransform != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EffectTransform), "EffectTransform"))
		{
			return false;
		}
		EffectHandleId = sceneItemExhibitComponent.EffectHandleId;
		return true;
	}
}
