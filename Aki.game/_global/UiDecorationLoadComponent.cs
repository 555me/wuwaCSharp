using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Prop.Shipin.Common;
using AkiClient.Game.Aki.Data.Entity.Struct;
using UnrealEngine;

public class UiDecorationLoadComponent : UiModelComponentBase
{
	protected UiModelActorComponent? UiModelActorComponent;

	protected UiModelDataComponent? UiModelDataComponent;

	protected UiModelActorComponent? UiAttachActorComponent;

	private int LoadAnimClassHandle = -1;

	protected int LoadHandleId = UiModelResourcesManager.Instance.InvalidValue;

	protected Dictionary<string, UObject>? ResourceLoadCache;

	protected TArray<USkeletalMesh> MeshArray = new TArray<USkeletalMesh>();

	protected int MeshStreamTaskId = -1;

	protected int PartIndex;

	private int AttachSkinId;

	protected Action? LoadFinishCallBack;

	protected bool SkipAttachOnLoadComplete;

	protected override void OnInit()
	{
		UiModelActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		UiModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
	}

	protected override void OnEnd()
	{
		CancelLoad();
		DestroyLoadMesh();
		AttachSkinId = 0;
	}

	protected SDecorationConfig GetDecorationConfig(int configId)
	{
		return DataTableUtil.GetDataTableRowFromName<SDecorationConfig>(EDataTable.DecorationConfig, configId.ToString());
	}

	protected string GetMainMeshPath()
	{
		return ((FSoftObjectPtr)GetDecorationConfig(UiModelDataComponent.ModelConfigId).SkeletalMesh).ToAssetPathName();
	}

	protected string GetAnimClassPath()
	{
		return ((FSoftObjectPtr)GetDecorationConfig(UiModelDataComponent.ModelConfigId).AnimBlueprint).ToAssetPathName();
	}

	protected string GetUiAnimClassPath()
	{
		return ((FSoftObjectPtr)GetDecorationConfig(UiModelDataComponent.ModelConfigId).UIAnimBlueprint).ToAssetPathName();
	}

	public bool IsSetMasterFollow()
	{
		return GetDecorationConfig(UiModelDataComponent.ModelConfigId).SetMasterFollow;
	}

	public FName GetAttachSocketName(int? index = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return GetDecorationConfig(UiModelDataComponent.ModelConfigId).AttachSocket.Get(index.GetValueOrDefault());
	}

	public FTransform GetAttachTransform(int? index = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return GetDecorationConfig(UiModelDataComponent.ModelConfigId).AttachTrans.Get(index.GetValueOrDefault());
	}

	public void SetAttachSkinId(int skinId)
	{
		AttachSkinId = skinId;
	}

	private int GetAttachTransformIndex(SDecorationConfig config)
	{
		int result = PartIndex;
		int num = default;
		if (AttachSkinId > 0 && config.SkinAttachTrans != null && config.SkinAttachTrans.TryGetValue(AttachSkinId, ref num) && num >= 0 && num < config.AttachTrans.Num())
		{
			result = num;
		}
		return result;
	}

	public string GetSubMeshName()
	{
		return GetDecorationConfig(UiModelDataComponent.ModelConfigId).SubMeshName;
	}

	public UiModelActorComponent? GetAttachActorComponent()
	{
		return UiAttachActorComponent;
	}

	public void SetAttachActorComponent(UiModelActorComponent actorComponent)
	{
		UiAttachActorComponent = actorComponent;
	}

	public void LoadModelByModelId(int modelId, int partIndex, bool waitMeshStreaming = false, Action? loadFinishCallBack = null, List<string>? extraResourceList = null, bool skipAttachOnLoadComplete = false)
	{
		_ = UiModelDataComponent.ModelConfigId;
		SkipAttachOnLoadComplete = skipAttachOnLoadComplete;
		UiModelDataComponent.ModelConfigId = modelId;
		PartIndex = partIndex;
		LoadFinishCallBack = loadFinishCallBack;
		LoadModel(waitMeshStreaming, extraResourceList);
	}

	protected void LoadModel(bool waitMeshStreaming, List<string>? extraResourceList = null, int levelOfDetail = 0)
	{
		UiModelDataComponent? uiModelDataComponent = UiModelDataComponent;
		if (uiModelDataComponent != null && uiModelDataComponent.GetModelLoadState() == EUiModelLoadState.IsLoading)
		{
			CancelLoad();
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)44, "取消上一个模型加载", default(ReadOnlySpan<(string, object)>));
		}
		UiModelDataComponent?.ClearLoadingVisible();
		if (waitMeshStreaming)
		{
			UiModelDataComponent?.SetVisible(visible: false);
		}
		UiModelDataComponent?.SetModelLoadState(EUiModelLoadState.IsLoading);
		string animInstanceClassPath = GetUiAnimClassPath();
		if (StringUtils.IsEmpty(animInstanceClassPath))
		{
			animInstanceClassPath = GetAnimClassPath();
		}
		if (!StringUtils.IsEmpty(animInstanceClassPath))
		{
			LoadAnimClassHandle = ResourceSystem.Instance.LoadAsync<UClass>(animInstanceClassPath, (Action<UClass, string>)((UClass? asset, string _) =>
			{
				LoadAnimClassHandle = -1;
				OnPostLoadAnimClass(asset, animInstanceClassPath, waitMeshStreaming, extraResourceList, levelOfDetail);
			}), 100, "Ui.UiSceneModel");
		}
		else
		{
			OnPostLoadAnimClass(null, animInstanceClassPath, waitMeshStreaming, extraResourceList, levelOfDetail);
		}
	}

	protected void OnPostLoadAnimClass(UClass? asset, string path, bool waitMeshStreaming, List<string>? extraResourceList = null, int levelOfDetail = 0)
	{
		string mainMeshPath = GetMainMeshPath();
		List<string> list = new List<string>();
		if (mainMeshPath != null && !StringUtils.IsEmpty(mainMeshPath))
		{
			list.Add(mainMeshPath);
		}
		UiModelUtil.Instance.CheckPathListAndAdd(list, extraResourceList);
		LoadHandleId = UiModelResourcesManager.Instance.LoadUiModelResources(list, (EUiRoleLoadResult result, Dictionary<string, UObject>? resultMap) =>
		{
			DestroyLoadMesh();
			ResourceLoadCache = resultMap;
			TArray<USkeletalMesh> val = new TArray<USkeletalMesh>();
			UObject? loadedResource = GetLoadedResource(mainMeshPath);
			USkeletalMesh val2 = (USkeletalMesh)(object)((loadedResource is USkeletalMesh) ? loadedResource : null);
			val.Add(val2);
			UiModelActorComponent?.ChangeMesh(val2, asset, null, null, levelOfDetail);
			if (!waitMeshStreaming)
			{
				FinishLoad();
				MeshArray.Empty(true);
			}
			else
			{
				MeshStreamTaskContext context = new MeshStreamTaskContext
				{
					SkeletalMeshes = val,
					OnTaskFinish = () =>
					{
						FinishLoad();
						bool visible = UiModelDataComponent?.GetLoadingVisible() ?? true;
						UiModelDataComponent?.SetVisible(visible);
						UiModelDataComponent?.ClearLoadingVisible();
					}
				};
				MeshStreamTaskId = MeshStreamController.Instance.AddMeshStreamTask(context);
			}
		}, (EResourceLoadPriority)100);
	}

	private void TrySetExtraFollowOwner(USkeletalMeshComponent ownerMesh)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		UiModelActorComponent? uiModelActorComponent = UiModelActorComponent;
		object obj;
		if (uiModelActorComponent == null)
		{
			obj = null;
		}
		else
		{
			USkeletalMeshComponent? mainMeshComponent = uiModelActorComponent.MainMeshComponent;
			obj = ((mainMeshComponent != null) ? mainMeshComponent.GetAnimInstance() : null);
		}
		if (((obj != null) ? ((UAnimInstance)obj).GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE) : null) is ABP_BaseDecoration_C aBP_BaseDecoration_C)
		{
			UAnimInstance animInstance = ownerMesh.GetAnimInstance();
			if (animInstance != null)
			{
				aBP_BaseDecoration_C.SetExtraFollowOwner(animInstance);
			}
		}
	}

	protected void FinishLoad()
	{
		_ = UiModelDataComponent?.ModelConfigId;
		UiModelDataComponent?.SetModelLoadState(EUiModelLoadState.LoadComplete);
		float ditherEffect = UiModelDataComponent?.GetDitherEffectValue() ?? 1f;
		UiModelDataComponent?.SetDitherEffect(ditherEffect);
		UiModelDataComponent uiModelDataComponent = UiModelDataComponent;
		bool? flag = uiModelDataComponent?.GetPlanarReflectionRenderOffsetEnabled();
		if (uiModelDataComponent != null && flag.HasValue)
		{
			uiModelDataComponent.SetPlanarReflectionRenderOffset(flag.Value, uiModelDataComponent.GetPlanarReflectionRenderOffset());
		}
		if (!SkipAttachOnLoadComplete)
		{
			AttachToTarget();
		}
		LoadFinishCallBack?.Invoke();
	}

	public void AttachToTarget()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		int modelConfigId = UiModelDataComponent.ModelConfigId;
		USkeletalMeshComponent val = UiAttachActorComponent?.MainMeshComponent;
		if (val == null)
		{
			return;
		}
		TrySetExtraFollowOwner(val);
		USkeletalMeshComponent val2 = UiModelActorComponent?.MainMeshComponent;
		if (IsSetMasterFollow())
		{
			((UnrealObject)val).IsValid();
			_ = ((USkinnedMeshComponent)val).SkeletalMesh;
			if (val2 != null)
			{
				((UnrealObject)val2).IsValid();
			}
			if (val2 != null)
			{
				_ = ((USkinnedMeshComponent)val2).SkeletalMesh;
			}
			if (val2 != null)
			{
				((USkinnedMeshComponent)val2).SetMasterPoseComponent((USkinnedMeshComponent)(object)val, true);
			}
			UiModelActorComponent.Actor.K2_AttachToComponent((USceneComponent)(object)val, FName.NAME_None, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
		}
		else
		{
			FName attachSocketName = GetAttachSocketName(PartIndex);
			UiModelActorComponent.Actor.K2_AttachToComponent((USceneComponent)(object)val, attachSocketName, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
			FHitResult val3 = new FHitResult();
			SDecorationConfig decorationConfig = GetDecorationConfig(modelConfigId);
			int attachTransformIndex = GetAttachTransformIndex(decorationConfig);
			AActor? actor = UiModelActorComponent.Actor;
			FTransform val4 = decorationConfig.AttachTrans.Get(attachTransformIndex);
			actor.K2_SetActorRelativeTransform(ref val4, false, ref val3, false);
		}
	}

	private USkeletalMeshComponent GetSubMeshComponent(USkeletalMeshComponent parentMesh, string mesh)
	{
		if (((UActorComponent)parentMesh).GetOwner() == null || string.IsNullOrEmpty(mesh))
		{
			return parentMesh;
		}
		TArray<USceneComponent> val = new TArray<USceneComponent>();
		((USceneComponent)parentMesh).GetChildrenComponents(true, ref val);
		for (int i = 0; i < val.Count; i++)
		{
			USceneComponent val2 = val[i];
			USkeletalMeshComponent val3 = (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
			if (val3 != null && ((UnrealUObject)val2).GetName() == mesh)
			{
				return val3;
			}
		}
		return parentMesh;
	}

	public void CancelLoad()
	{
		UiModelDataComponent? uiModelDataComponent = UiModelDataComponent;
		if (uiModelDataComponent != null && uiModelDataComponent.GetModelLoadState() == EUiModelLoadState.IsLoading)
		{
			UiModelResourcesManager.Instance.CancelUiModelResourceLoad(LoadHandleId);
			LoadHandleId = UiModelResourcesManager.Instance.InvalidValue;
			DestroyLoadMesh();
			if (LoadAnimClassHandle != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(LoadAnimClassHandle);
				LoadAnimClassHandle = -1;
			}
		}
		ResourceLoadCache = null;
		SkipAttachOnLoadComplete = false;
		UiModelDataComponent?.SetModelLoadState(EUiModelLoadState.None);
	}

	public UObject? GetLoadedResource(string path)
	{
		if (ResourceLoadCache != null)
		{
			return ResourceLoadCache.GetValueOrDefault(path);
		}
		return null;
	}

	protected void DestroyLoadMesh()
	{
		if (MeshStreamTaskId != -1)
		{
			MeshStreamController.Instance.RemoveMeshStreamTask(MeshStreamTaskId);
			MeshStreamTaskId = -1;
		}
	}
}
