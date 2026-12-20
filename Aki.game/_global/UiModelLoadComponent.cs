using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Entity.Struct;
using UnrealEngine;

public class UiModelLoadComponent : UiModelComponentBase
{
	protected UiModelActorComponent? UiModelActorComponent;

	protected UiModelDataComponent? UiModelDataComponent;

	protected UiModelMorphComponent? UiModelMorphComponent;

	protected int LoadHandleId = UiModelResourcesManager.Instance.InvalidValue;

	private Dictionary<string, string>? ReplaceEffectMap;

	protected Dictionary<string, UObject>? ResourceLoadCache;

	protected TArray<USkeletalMesh> MeshArray = new TArray<USkeletalMesh>();

	protected int StreamingHandleId;

	protected Action? LoadFinishCallBack;

	private int LoadAnimClassHandle = -1;

	private TSet<UAnimationAsset> AnimationAssetSet = new TSet<UAnimationAsset>();

	private TArray<FAnimNotifyEvent> AnimNotifyEvents = new TArray<FAnimNotifyEvent>();

	private int LoadRequestId;

	private bool HasStreamingStrategyRequest;

	private TimerHandle? MeshStreamingTimeoutTimer;

	private UiModelResourcePreload? ParallelResourcePreload;

	protected virtual bool UseStreamingLoadStrategy => false;

	protected virtual bool UseParallelResourceLoading => false;

	protected override void OnInit()
	{
		UiModelActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		UiModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		UiModelMorphComponent = Owner.GetComponentByCtor<UiModelMorphComponent>();
	}

	protected override void OnEnd()
	{
		CancelLoad();
		DestroyLoadMesh();
		ReplaceEffectMap = null;
	}

	protected string GetMainMeshPath()
	{
		return ((FSoftObjectPtr)ModelUtil.GetModelConfig(UiModelDataComponent.ModelConfigId).网格体).ToAssetPathName();
	}

	protected string? GetLevelMaterialDaPath()
	{
		FSoftObjectPath dA = ModelUtil.GetModelConfig(UiModelDataComponent.ModelConfigId).DA;
		string text = ((dA != null) ? dA.GetAssetPathString() : null);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	protected virtual string GetAnimClassPath()
	{
		return ((FSoftObjectPtr)ModelUtil.GetModelConfig(UiModelDataComponent.ModelConfigId).动画蓝图).ToAssetPathName();
	}

	protected virtual List<UiModelChildMeshInfo>? GetChildMeshInfoList()
	{
		TArray<SModelChildMeshConfig> uI用子网格体 = ModelUtil.GetModelConfig(UiModelDataComponent.ModelConfigId).UI用子网格体;
		if (uI用子网格体 == null)
		{
			return null;
		}
		int num = uI用子网格体.Num();
		if (num <= 0)
		{
			return null;
		}
		List<UiModelChildMeshInfo> list = new List<UiModelChildMeshInfo>(num);
		for (int i = 0; i < num; i++)
		{
			SModelChildMeshConfig sModelChildMeshConfig = uI用子网格体.Get(i);
			string componentName = sModelChildMeshConfig.ComponentName;
			list.Add(new UiModelChildMeshInfo
			{
				SlotKey = ((!string.IsNullOrEmpty(componentName)) ? componentName : $"ChildMesh{i}"),
				MeshPath = ((FSoftObjectPtr)sModelChildMeshConfig.SkeletalMesh).ToAssetPathName(),
				ComponentName = componentName,
				DefaultVisible = sModelChildMeshConfig.DefaultVisible
			});
		}
		return list;
	}

	protected List<string>? GetChildMeshPathList(List<UiModelChildMeshInfo>? infoList)
	{
		if (infoList == null || infoList.Count == 0)
		{
			return null;
		}
		List<string> list = new List<string>(infoList.Count);
		foreach (UiModelChildMeshInfo info in infoList)
		{
			list.Add(info.MeshPath);
		}
		return list;
	}

	protected virtual List<string>? GetAllMorphPathList()
	{
		return UiModelMorphComponent?.GetAllMorphPathList();
	}

	protected List<IUiMorphId>? GetSpecialMorphIdList()
	{
		return UiModelMorphComponent?.GetSpecialMorphIdList();
	}

	protected TArray<SModelDecorationConfig> GetModelDecorationArray()
	{
		return ModelUtil.GetModelConfig(UiModelDataComponent.ModelConfigId).UiModelDecorationArray;
	}

	protected List<string>? GetDecorationMeshPathList()
	{
		TArray<SModelDecorationConfig> modelDecorationArray = GetModelDecorationArray();
		if (modelDecorationArray == null)
		{
			return null;
		}
		int num = modelDecorationArray.Num();
		if (num <= 0)
		{
			return null;
		}
		List<string> list = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(((FSoftObjectPtr)modelDecorationArray.Get(i).SkeletalMesh).ToAssetPathName());
		}
		return list;
	}

	public void LoadModelByModelId(int modelId, bool waitMeshStreaming = false, Action? loadFinishCallBack = null, List<string>? extraResourceList = null)
	{
		_ = UiModelDataComponent.ModelConfigId;
		UiModelDataComponent.ModelConfigId = modelId;
		LoadFinishCallBack = loadFinishCallBack;
		LoadModel(waitMeshStreaming, extraResourceList);
	}

	protected void LoadModel(bool waitMeshStreaming, List<string>? extraResourceList = null, int levelOfDetail = 0, int? meshStreamingTimeoutMs = null)
	{
		if (UseStreamingLoadStrategy)
		{
			LoadModelWithStreamingStrategy(waitMeshStreaming, extraResourceList, levelOfDetail, meshStreamingTimeoutMs);
			return;
		}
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
		UiModelMorphComponent?.ClearData();
		SetupReplaceEffectFromModelConfig();
		UiModelDataComponent?.SetModelLoadState(EUiModelLoadState.IsLoading);
		string animClassPath = GetAnimClassPath();
		if (!StringUtils.IsEmpty(animClassPath))
		{
			LoadAnimClassHandle = ResourceSystem.Instance.LoadAsync<UClass>(animClassPath, (Action<UClass, string>)((UClass? asset, string path) =>
			{
				LoadAnimClassHandle = -1;
				OnPostLoadAnimClass(asset, path, waitMeshStreaming, extraResourceList, levelOfDetail);
			}), 100, "js_undefined");
		}
		else
		{
			OnPostLoadAnimClass(null, animClassPath, waitMeshStreaming, extraResourceList, levelOfDetail);
		}
	}

	protected void OnPostLoadAnimClass(UClass? asset, string path, bool waitMeshStreaming, List<string>? extraResourceList = null, int levelOfDetail = 0)
	{
		string mainMeshPath = GetMainMeshPath();
		string levelMaterialDaPath = GetLevelMaterialDaPath();
		List<UiModelChildMeshInfo> childMeshInfoList = GetChildMeshInfoList();
		List<string> childMeshPathList = GetChildMeshPathList(childMeshInfoList);
		List<string> allMorphPathList = GetAllMorphPathList();
		List<string> effectAssetByAssetClass = GetEffectAssetByAssetClass(asset);
		List<string> decorationMeshPathList = GetDecorationMeshPathList();
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(mainMeshPath))
		{
			list.Add(mainMeshPath);
		}
		UiModelUtil.Instance.CheckPathListAndAdd(list, childMeshPathList);
		UiModelUtil.Instance.CheckPathListAndAdd(list, allMorphPathList);
		UiModelUtil.Instance.CheckPathListAndAdd(list, extraResourceList);
		UiModelUtil.Instance.CheckPathListAndAdd(list, effectAssetByAssetClass);
		UiModelUtil.Instance.CheckPathListAndAdd(list, decorationMeshPathList);
		if (!string.IsNullOrEmpty(levelMaterialDaPath))
		{
			list.Add(levelMaterialDaPath);
		}
		LoadHandleId = UiModelResourcesManager.Instance.LoadUiModelResources(list, (EUiRoleLoadResult result, Dictionary<string, UObject>? resultMap) =>
		{
			DestroyLoadMesh();
			ResourceLoadCache = resultMap;
			TArray<USkeletalMesh> val = new TArray<USkeletalMesh>();
			UObject? loadedResource = GetLoadedResource(mainMeshPath);
			USkeletalMesh val2 = (USkeletalMesh)(object)((loadedResource is USkeletalMesh) ? loadedResource : null);
			val.Add(val2);
			List<UiModelChildMeshParam> list2 = null;
			if (childMeshInfoList != null)
			{
				list2 = new List<UiModelChildMeshParam>(childMeshInfoList.Count);
				foreach (UiModelChildMeshInfo item in childMeshInfoList)
				{
					UObject? loadedResource2 = GetLoadedResource(item.MeshPath);
					USkeletalMesh val3 = (USkeletalMesh)(object)((loadedResource2 is USkeletalMesh) ? loadedResource2 : null);
					list2.Add(new UiModelChildMeshParam
					{
						SlotKey = item.SlotKey,
						SkeletalMesh = val3,
						ComponentName = item.ComponentName,
						DefaultVisible = item.DefaultVisible
					});
					val.Add(val3);
				}
			}
			TArray<SModelDecorationConfig> modelDecorationArray = GetModelDecorationArray();
			List<UiModelDecorationParam> modelMeshDecorationList = GetModelMeshDecorationList(modelDecorationArray);
			foreach (UiModelDecorationParam item2 in modelMeshDecorationList)
			{
				val.Add(item2.SkeletalMesh);
			}
			USkeletalMesh val4 = null;
			UClass val5 = null;
			List<UiModelChildMeshParam> list3 = new List<UiModelChildMeshParam>();
			List<IUiMorphId> specialMorphIdList = GetSpecialMorphIdList();
			List<UiModelDecorationParam> list4 = new List<UiModelDecorationParam>();
			if (specialMorphIdList != null)
			{
				foreach (IUiMorphId item3 in specialMorphIdList)
				{
					if (!string.IsNullOrEmpty(item3.MainMeshPath))
					{
						UObject? loadedResource3 = GetLoadedResource(item3.MainMeshPath);
						USkeletalMesh val6 = (USkeletalMesh)(object)((loadedResource3 is USkeletalMesh) ? loadedResource3 : null);
						val.Add(val6);
						val4 = val6;
					}
					if (!string.IsNullOrEmpty(item3.AnimPath))
					{
						UObject? loadedResource4 = GetLoadedResource(item3.AnimPath);
						val5 = (UClass)(object)((loadedResource4 is UClass) ? loadedResource4 : null);
					}
					if (item3.ChildMeshPathList != null)
					{
						foreach (string childMeshPath in item3.ChildMeshPathList)
						{
							UObject? loadedResource5 = GetLoadedResource(childMeshPath);
							USkeletalMesh val7 = (USkeletalMesh)(object)((loadedResource5 is USkeletalMesh) ? loadedResource5 : null);
							val.Add(val7);
							list3.Add(new UiModelChildMeshParam
							{
								SlotKey = $"MorphChildMesh{list3.Count}",
								SkeletalMesh = val7
							});
						}
					}
					if (item3.DecorationMeshConfigArray != null)
					{
						foreach (UiModelDecorationParam modelMeshDecoration in GetModelMeshDecorationList(item3.DecorationMeshConfigArray))
						{
							val.Add(modelMeshDecoration.SkeletalMesh);
							list4.Add(modelMeshDecoration);
						}
					}
				}
			}
			UiModelMorphComponent? uiModelMorphComponent = UiModelMorphComponent;
			if (uiModelMorphComponent != null && uiModelMorphComponent.GetMorphType() != EUiModelMorphType.默认形态)
			{
				if (val4 == null)
				{
					Log.Instance.Error((ELogModule)29, (ELogAuthor)79, "形态mainMesh为空", default(ReadOnlySpan<(string, object)>));
				}
				if (val5 == null)
				{
					Log.Instance.Error((ELogModule)29, (ELogAuthor)79, "形态animClass为空", default(ReadOnlySpan<(string, object)>));
				}
				UiModelActorComponent?.ChangeMesh(val4, val5, list3, list4, levelOfDetail);
			}
			else
			{
				UiModelActorComponent?.ChangeMesh(val2, asset, list2, modelMeshDecorationList, levelOfDetail);
			}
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
				StreamingHandleId = MeshStreamController.Instance.AddMeshStreamTask(context);
			}
		}, (EResourceLoadPriority)100);
	}

	protected virtual void OnMeshReadyForStreamingPrediction(int loadRequestId, TArray<USkeletalMesh> bundleMeshes)
	{
	}

	protected virtual void ConfigureMeshStreamTask(MeshStreamTaskContext context, int loadRequestId)
	{
	}

	protected virtual List<string>? GetEffectAssetByAssetClass(UClass? asset)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (asset == null)
		{
			return null;
		}
		AnimationAssetSet.Empty(0);
		TSubclassOf<UAnimInstance> val = TSubclassOf<UAnimInstance>.op_Implicit(asset);
		UKuroStaticLibrary.GetAnimAssetsByAnimBlueprintClass(ref val, ref AnimationAssetSet);
		if (AnimationAssetSet.Num() == 0)
		{
			return null;
		}
		List<string> list = new List<string>();
		int num = AnimationAssetSet.Num();
		for (int i = 0; i < num; i++)
		{
			UAnimationAsset element = AnimationAssetSet.GetElement(i);
			UAnimSequence val2 = (UAnimSequence)(object)((element is UAnimSequence) ? element : null);
			if (val2 == null)
			{
				continue;
			}
			AnimNotifyEvents.Empty(true);
			UKuroStaticLibrary.GetAnimSequenceNotifies((UAnimSequenceBase)(object)val2, ref AnimNotifyEvents);
			int num2 = AnimNotifyEvents.Num();
			if (num2 == 0)
			{
				continue;
			}
			for (int j = 0; j < num2; j++)
			{
				FAnimNotifyEvent val3 = AnimNotifyEvents.Get(j);
				UAnimNotifyState notifyStateClass = val3.NotifyStateClass;
				if (notifyStateClass != null && ((UnrealObject)notifyStateClass).IsValid() && val3.NotifyStateClass is AnimNotifyStateEffect animNotifyStateEffect && !FNameUtil.IsNothing(animNotifyStateEffect.EffectSlotName))
				{
					string animationNotifyEffectPath = GetAnimationNotifyEffectPath(animNotifyStateEffect, (UObject?)(object)UiModelActorComponent?.Actor);
					if (!string.IsNullOrEmpty(animationNotifyEffectPath) && !(animationNotifyEffectPath == "None"))
					{
						string text = ((ReplaceEffectMap != null && ReplaceEffectMap.TryGetValue(animationNotifyEffectPath, out string value)) ? value : animationNotifyEffectPath);
						_ = text != animationNotifyEffectPath;
						list.Add(text);
					}
				}
			}
		}
		return list;
	}

	protected virtual void FinishLoad()
	{
		bool hasStreamingStrategyRequest = HasStreamingStrategyRequest;
		int loadRequestId = LoadRequestId;
		UiModelDataComponent?.SetModelLoadState(EUiModelLoadState.LoadComplete);
		if (hasStreamingStrategyRequest && loadRequestId != LoadRequestId)
		{
			return;
		}
		float ditherEffect = UiModelDataComponent?.GetDitherEffectValue() ?? 1f;
		UiModelDataComponent?.SetDitherEffect(ditherEffect);
		if (hasStreamingStrategyRequest && loadRequestId != LoadRequestId)
		{
			return;
		}
		UiModelDataComponent uiModelDataComponent = UiModelDataComponent;
		bool? flag = uiModelDataComponent?.GetPlanarReflectionRenderOffsetEnabled();
		if (uiModelDataComponent != null && flag.HasValue)
		{
			uiModelDataComponent.SetPlanarReflectionRenderOffset(flag.Value, uiModelDataComponent.GetPlanarReflectionRenderOffset());
		}
		if (!hasStreamingStrategyRequest || loadRequestId == LoadRequestId)
		{
			UiModelMorphComponent?.PreloadMorphData();
			if (!hasStreamingStrategyRequest || loadRequestId == LoadRequestId)
			{
				LoadFinishCallBack?.Invoke();
			}
		}
	}

	public virtual void CancelLoad()
	{
		if (HasStreamingStrategyRequest)
		{
			CancelStreamingStrategyLoad();
			return;
		}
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
		UiModelDataComponent?.SetModelLoadState(EUiModelLoadState.None);
		UiModelMorphComponent?.ClearData();
	}

	public UObject? GetLoadedResource(string path)
	{
		if (ResourceLoadCache != null && ResourceLoadCache.TryGetValue(path, out UObject value))
		{
			return value;
		}
		return null;
	}

	public List<UiModelDecorationParam> GetModelMeshDecorationList(TArray<SModelDecorationConfig> configArray)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		int num = configArray.Num();
		List<UiModelDecorationParam> list = new List<UiModelDecorationParam>();
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				SModelDecorationConfig sModelDecorationConfig = configArray.Get(i);
				string path = ((FSoftObjectPtr)sModelDecorationConfig.SkeletalMesh).ToAssetPathName();
				UObject? loadedResource = GetLoadedResource(path);
				USkeletalMesh skeletalMesh = (USkeletalMesh)(object)((loadedResource is USkeletalMesh) ? loadedResource : null);
				UiModelDecorationParam item = new UiModelDecorationParam
				{
					SocketName = sModelDecorationConfig.SocketName,
					Transform = sModelDecorationConfig.Transform,
					SkeletalMesh = skeletalMesh
				};
				list.Add(item);
			}
		}
		return list;
	}

	public TArray<USkeletalMesh> GetModelAllMesh()
	{
		TArray<USkeletalMesh> val = new TArray<USkeletalMesh>();
		string mainMeshPath = GetMainMeshPath();
		if (!string.IsNullOrEmpty(mainMeshPath))
		{
			UObject? loadedResource = GetLoadedResource(mainMeshPath);
			USkeletalMesh val2 = (USkeletalMesh)(object)((loadedResource is USkeletalMesh) ? loadedResource : null);
			val.Add(val2);
		}
		List<string> childMeshPathList = GetChildMeshPathList(GetChildMeshInfoList());
		if (childMeshPathList != null && childMeshPathList.Count > 0)
		{
			foreach (string item in childMeshPathList)
			{
				if (!string.IsNullOrEmpty(item))
				{
					UObject? loadedResource2 = GetLoadedResource(item);
					USkeletalMesh val3 = (USkeletalMesh)(object)((loadedResource2 is USkeletalMesh) ? loadedResource2 : null);
					val.Add(val3);
				}
			}
		}
		return val;
	}

	protected void DestroyLoadMesh()
	{
		if (HasStreamingStrategyRequest)
		{
			DestroyStreamingStrategyMesh();
		}
		else if (StreamingHandleId != 0)
		{
			MeshStreamController.Instance.RemoveMeshStreamTask(StreamingHandleId);
			StreamingHandleId = 0;
		}
	}

	public Dictionary<string, string>? GetReplaceEffectMap()
	{
		return ReplaceEffectMap;
	}

	protected void SetupReplaceEffectFromModelConfig()
	{
		ReplaceEffectMap = null;
		SModelConfig? modelConfig = ModelUtil.GetModelConfig(UiModelDataComponent.ModelConfigId);
		object obj;
		if (modelConfig == null)
		{
			obj = null;
		}
		else
		{
			TSoftObjectPtr<UDataTable> 特效替换表 = modelConfig.特效替换表;
			obj = ((特效替换表 != null) ? ((FSoftObjectPtr)特效替换表).ToAssetPathName() : null);
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text) && text != "None")
		{
			SetupReplaceEffect(text);
		}
	}

	protected void SetupReplaceEffect(string replaceTablePath)
	{
		UDataTable val = ResourceSystem.Instance.Load<UDataTable>(replaceTablePath, "js_undefined");
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)36, (ELogAuthor)98, "特效替换表加载失败", new ReadOnlySpan<(string, object)>(("tablePath", (object)replaceTablePath)));
			return;
		}
		List<SReplaceEffect> dataTableAllRowFromTable = DataTableUtil.GetDataTableAllRowFromTable<SReplaceEffect>(val);
		if (dataTableAllRowFromTable.Count == 0)
		{
			return;
		}
		ReplaceEffectMap = new Dictionary<string, string>();
		foreach (SReplaceEffect item in dataTableAllRowFromTable)
		{
			string text = ((FSoftObjectPtr)item.NewEffect).ToAssetPathName();
			if (!string.IsNullOrEmpty(text) && !(text == "None"))
			{
				string text2 = ((FSoftObjectPtr)item.OldEffect).ToAssetPathName();
				if (text.Contains("GA_"))
				{
					text += "_C";
					text2 += "_C";
				}
				ReplaceEffectMap[text2] = text;
			}
		}
	}

	private static string GetAnimationNotifyEffectPath(AnimNotifyStateEffect ans, UObject? worldContext)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		TSoftObjectPtr<UEffectModelBase> effectDataAssetRef = ans.EffectDataAssetRef;
		string result = ((FSoftObjectPtr)effectDataAssetRef).ToAssetPathName();
		UObject val = (UObject)((worldContext != null && ((UnrealObject)worldContext).IsValid()) ? ((object)worldContext) : ((object)GlobalData.World));
		if (val == null || !((UnrealObject)val).IsValid() || (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldFeatureLevel(val) != 0)
		{
			return result;
		}
		TSoftObjectPtr<UEffectModelBase> mobileEffectDataAssetRef = ans.MobileEffectDataAssetRef;
		string text = ((mobileEffectDataAssetRef != null) ? ((FSoftObjectPtr)mobileEffectDataAssetRef).ToAssetPathName() : null);
		if (!string.IsNullOrEmpty(text) && text != "None")
		{
			return text;
		}
		TMap<TSoftObjectPtr<UEffectModelBase>, TSoftObjectPtr<UEffectModelBase>> mobileEffectDataAssetOverrides = ans.MobileEffectDataAssetOverrides;
		TSoftObjectPtr<UEffectModelBase> val2 = default;
		string text2;
		if (effectDataAssetRef == null || mobileEffectDataAssetOverrides == null || !mobileEffectDataAssetOverrides.TryGetValue(effectDataAssetRef, ref val2))
		{
			text2 = null;
		}
		else
		{
			text2 = ((val2 != null) ? ((FSoftObjectPtr)val2).ToAssetPathName() : null);
		}
		if (string.IsNullOrEmpty(text2) || !(text2 != "None"))
		{
			return result;
		}
		return text2;
	}

	protected void MarkStreamingStrategyRequest()
	{
		HasStreamingStrategyRequest = true;
	}

	private void LoadModelWithStreamingStrategy(bool waitMeshStreaming, List<string>? extraResourceList = null, int levelOfDetail = 0, int? meshStreamingTimeoutMs = null)
	{
		UiModelDataComponent? uiModelDataComponent = UiModelDataComponent;
		if (uiModelDataComponent != null && uiModelDataComponent.GetModelLoadState() == EUiModelLoadState.IsLoading)
		{
			CancelLoad();
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)44, "取消上一个模型加载", default(ReadOnlySpan<(string, object)>));
		}
		HasStreamingStrategyRequest = true;
		ClearMeshStreamingTimeout();
		int loadRequestId = ++LoadRequestId;
		UiModelDataComponent?.ClearLoadingVisible();
		if (waitMeshStreaming)
		{
			UiModelDataComponent?.SetVisible(visible: false);
		}
		if (loadRequestId != LoadRequestId)
		{
			return;
		}
		UiModelMorphComponent?.ClearData();
		SetupReplaceEffectFromModelConfig();
		UiModelDataComponent?.SetModelLoadState(EUiModelLoadState.IsLoading);
		if (loadRequestId != LoadRequestId)
		{
			return;
		}
		if (UseParallelResourceLoading)
		{
			ParallelResourcePreload?.Clear();
			ParallelResourcePreload = new UiModelResourcePreload(102);
			List<string> list = new List<string> { GetMainMeshPath() };
			UiModelUtil.Instance.CheckPathListAndAdd(list, GetChildMeshPathList(GetChildMeshInfoList()));
			UiModelUtil.Instance.CheckPathListAndAdd(list, GetAllMorphPathList());
			UiModelUtil.Instance.CheckPathListAndAdd(list, GetDecorationMeshPathList());
			UiModelUtil.Instance.CheckPathListAndAdd(list, extraResourceList);
			string levelMaterialDaPath = GetLevelMaterialDaPath();
			if (levelMaterialDaPath != null)
			{
				list.Add(levelMaterialDaPath);
			}
			ParallelResourcePreload.Add(list);
			ParallelResourcePreload.LoadAll();
			if (loadRequestId != LoadRequestId)
			{
				return;
			}
		}
		string animClassPath = GetAnimClassPath();
		if (!StringUtils.IsEmpty(animClassPath))
		{
			bool animCompleted = false;
			int num = ResourceSystem.Instance.LoadAsync<UClass>(animClassPath, (Action<UClass, string>)((UClass? asset, string path) =>
			{
				animCompleted = true;
				if (loadRequestId == LoadRequestId)
				{
					LoadAnimClassHandle = -1;
					OnPostLoadAnimClassWithStreamingStrategy(asset, path, waitMeshStreaming, extraResourceList, levelOfDetail, meshStreamingTimeoutMs);
				}
			}), (EResourceLoadPriority)(UseParallelResourceLoading ? 102 : 100), "js_undefined");
			if (!animCompleted && loadRequestId == LoadRequestId)
			{
				LoadAnimClassHandle = num;
			}
			else if (!animCompleted && num != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(num);
			}
		}
		else
		{
			OnPostLoadAnimClassWithStreamingStrategy(null, animClassPath, waitMeshStreaming, extraResourceList, levelOfDetail, meshStreamingTimeoutMs);
		}
	}

	private void OnPostLoadAnimClassWithStreamingStrategy(UClass? asset, string path, bool waitMeshStreaming, List<string>? extraResourceList = null, int levelOfDetail = 0, int? meshStreamingTimeoutMs = null)
	{
		int loadRequestId = LoadRequestId;
		string mainMeshPath = GetMainMeshPath();
		string levelMaterialDaPath = GetLevelMaterialDaPath();
		List<UiModelChildMeshInfo> childMeshInfoList = GetChildMeshInfoList();
		List<string> childMeshPathList = GetChildMeshPathList(childMeshInfoList);
		List<string> allMorphPathList = GetAllMorphPathList();
		List<string> effectAssetByAssetClass = GetEffectAssetByAssetClass(asset);
		if (loadRequestId != LoadRequestId)
		{
			return;
		}
		List<string> decorationMeshPathList = GetDecorationMeshPathList();
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(mainMeshPath))
		{
			list.Add(mainMeshPath);
		}
		UiModelUtil.Instance.CheckPathListAndAdd(list, childMeshPathList);
		UiModelUtil.Instance.CheckPathListAndAdd(list, allMorphPathList);
		UiModelUtil.Instance.CheckPathListAndAdd(list, extraResourceList);
		UiModelUtil.Instance.CheckPathListAndAdd(list, effectAssetByAssetClass);
		UiModelUtil.Instance.CheckPathListAndAdd(list, decorationMeshPathList);
		if (!string.IsNullOrEmpty(levelMaterialDaPath))
		{
			list.Add(levelMaterialDaPath);
		}
		bool resourcesCompleted = false;
		int num = UiModelResourcesManager.Instance.LoadUiModelResources(list, (EUiRoleLoadResult result, Dictionary<string, UObject>? resultMap) =>
		{
			//IL_057b: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a9: Expected Obj, but got Unknown
			resourcesCompleted = true;
			bool loadFinished;
			if (loadRequestId == LoadRequestId)
			{
				LoadHandleId = UiModelResourcesManager.Instance.InvalidValue;
				ParallelResourcePreload?.Clear();
				ParallelResourcePreload = null;
				DestroyLoadMesh();
				if (loadRequestId == LoadRequestId)
				{
					ResourceLoadCache = resultMap;
					TArray<USkeletalMesh> val = new TArray<USkeletalMesh>();
					UObject? loadedResource = GetLoadedResource(mainMeshPath);
					USkeletalMesh val2 = (USkeletalMesh)(object)((loadedResource is USkeletalMesh) ? loadedResource : null);
					val.Add(val2);
					List<UiModelChildMeshParam> list2 = null;
					if (childMeshInfoList != null)
					{
						list2 = new List<UiModelChildMeshParam>(childMeshInfoList.Count);
						foreach (UiModelChildMeshInfo item in childMeshInfoList)
						{
							UObject? loadedResource2 = GetLoadedResource(item.MeshPath);
							USkeletalMesh val3 = (USkeletalMesh)(object)((loadedResource2 is USkeletalMesh) ? loadedResource2 : null);
							list2.Add(new UiModelChildMeshParam
							{
								SlotKey = item.SlotKey,
								SkeletalMesh = val3,
								ComponentName = item.ComponentName,
								DefaultVisible = item.DefaultVisible
							});
							val.Add(val3);
						}
					}
					TArray<SModelDecorationConfig> modelDecorationArray = GetModelDecorationArray();
					List<UiModelDecorationParam> modelMeshDecorationList = GetModelMeshDecorationList(modelDecorationArray);
					foreach (UiModelDecorationParam item2 in modelMeshDecorationList)
					{
						val.Add(item2.SkeletalMesh);
					}
					USkeletalMesh val4 = null;
					UClass val5 = null;
					List<UiModelChildMeshParam> list3 = new List<UiModelChildMeshParam>();
					List<IUiMorphId> specialMorphIdList = GetSpecialMorphIdList();
					List<UiModelDecorationParam> list4 = new List<UiModelDecorationParam>();
					if (specialMorphIdList != null)
					{
						foreach (IUiMorphId item3 in specialMorphIdList)
						{
							if (!string.IsNullOrEmpty(item3.MainMeshPath))
							{
								UObject? loadedResource3 = GetLoadedResource(item3.MainMeshPath);
								USkeletalMesh val6 = (USkeletalMesh)(object)((loadedResource3 is USkeletalMesh) ? loadedResource3 : null);
								val.Add(val6);
								val4 = val6;
							}
							if (!string.IsNullOrEmpty(item3.AnimPath))
							{
								UObject? loadedResource4 = GetLoadedResource(item3.AnimPath);
								val5 = (UClass)(object)((loadedResource4 is UClass) ? loadedResource4 : null);
							}
							if (item3.ChildMeshPathList != null)
							{
								foreach (string childMeshPath in item3.ChildMeshPathList)
								{
									UObject? loadedResource5 = GetLoadedResource(childMeshPath);
									USkeletalMesh val7 = (USkeletalMesh)(object)((loadedResource5 is USkeletalMesh) ? loadedResource5 : null);
									val.Add(val7);
									list3.Add(new UiModelChildMeshParam
									{
										SlotKey = $"MorphChildMesh{list3.Count}",
										SkeletalMesh = val7
									});
								}
							}
							if (item3.DecorationMeshConfigArray != null)
							{
								foreach (UiModelDecorationParam modelMeshDecoration in GetModelMeshDecorationList(item3.DecorationMeshConfigArray))
								{
									val.Add(modelMeshDecoration.SkeletalMesh);
									list4.Add(modelMeshDecoration);
								}
							}
						}
					}
					UiModelMorphComponent? uiModelMorphComponent = UiModelMorphComponent;
					if (uiModelMorphComponent != null && uiModelMorphComponent.GetMorphType() != EUiModelMorphType.默认形态)
					{
						if (val4 == null)
						{
							Log.Instance.Error((ELogModule)29, (ELogAuthor)79, "形态mainMesh为空", default(ReadOnlySpan<(string, object)>));
						}
						if (val5 == null)
						{
							Log.Instance.Error((ELogModule)29, (ELogAuthor)79, "形态animClass为空", default(ReadOnlySpan<(string, object)>));
						}
						UiModelActorComponent?.ChangeMesh(val4, val5, list3, list4, levelOfDetail);
					}
					else
					{
						UiModelActorComponent?.ChangeMesh(val2, asset, list2, modelMeshDecorationList, levelOfDetail);
					}
					if (loadRequestId == LoadRequestId)
					{
						if (waitMeshStreaming)
						{
							OnMeshReadyForStreamingPrediction(loadRequestId, val);
							if (loadRequestId != LoadRequestId)
							{
								return;
							}
						}
						if (!waitMeshStreaming)
						{
							FinishLoad();
							if (loadRequestId == LoadRequestId)
							{
								MeshArray.Empty(true);
							}
						}
						else
						{
							loadFinished = false;
							MeshStreamTaskContext meshStreamTaskContext = new MeshStreamTaskContext
							{
								SkeletalMeshes = val,
								OnTaskFinish = () =>
								{
									if (loadRequestId == LoadRequestId)
									{
										FinishStreamingWait(timedOut: false);
									}
								}
							};
							ConfigureMeshStreamTask(meshStreamTaskContext, loadRequestId);
							if (loadRequestId != LoadRequestId)
							{
								meshStreamTaskContext.ReleaseMipRequest?.Invoke();
								meshStreamTaskContext.ReleaseFinishCondition?.Invoke();
							}
							else
							{
								if (meshStreamTaskContext.PollMipRequest != null)
								{
									meshStreamingTimeoutMs = null;
								}
								StreamingHandleId = MeshStreamController.Instance.AddMeshStreamTask(meshStreamTaskContext);
								if (meshStreamingTimeoutMs == 0)
								{
									FinishStreamingWait(timedOut: true);
								}
								else if (meshStreamingTimeoutMs > 0)
								{
									MeshStreamingTimeoutTimer = TimerSystem.RealTimeInstance.Delay((TTimerAction)((float _) =>
									{
										if (loadRequestId == LoadRequestId)
										{
											MeshStreamingTimeoutTimer = null;
											FinishStreamingWait(timedOut: true);
										}
									}), (float)Math.Clamp(meshStreamingTimeoutMs.Value, 20, 180000), (Stat)null, "UiModelMeshStreamingTimeout", true, 1f);
								}
							}
						}
					}
				}
			}
			void FinishStreamingWait(bool timedOut)
			{
				if (!loadFinished && loadRequestId == LoadRequestId)
				{
					loadFinished = true;
					ClearMeshStreamingTimeout();
					FinishLoad();
					if (loadRequestId == LoadRequestId)
					{
						bool visible = UiModelDataComponent?.GetLoadingVisible() ?? true;
						UiModelDataComponent?.SetVisible(visible);
						if (loadRequestId == LoadRequestId)
						{
							UiModelDataComponent?.ClearLoadingVisible();
							_ = UiModelDataComponent?.GetVisible() ?? false;
						}
					}
				}
			}
		}, (EResourceLoadPriority)(UseParallelResourceLoading ? 102 : 100), UseParallelResourceLoading);
		if (!resourcesCompleted && loadRequestId == LoadRequestId)
		{
			LoadHandleId = num;
		}
		else if (!resourcesCompleted)
		{
			UiModelResourcesManager.Instance.CancelUiModelResourceLoad(num);
		}
	}

	private void CancelStreamingStrategyLoad()
	{
		HasStreamingStrategyRequest = false;
		int num = ++LoadRequestId;
		ParallelResourcePreload?.Clear();
		ParallelResourcePreload = null;
		ClearMeshStreamingTimeout();
		UiModelDataComponent? uiModelDataComponent = UiModelDataComponent;
		if (uiModelDataComponent != null && uiModelDataComponent.GetModelLoadState() == EUiModelLoadState.IsLoading)
		{
			UiModelResourcesManager.Instance.CancelUiModelResourceLoad(LoadHandleId);
			LoadHandleId = UiModelResourcesManager.Instance.InvalidValue;
			if (LoadAnimClassHandle != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(LoadAnimClassHandle);
				LoadAnimClassHandle = -1;
			}
		}
		DestroyStreamingStrategyMesh();
		if (num == LoadRequestId)
		{
			ResourceLoadCache = null;
			UiModelDataComponent?.SetModelLoadState(EUiModelLoadState.None);
			UiModelMorphComponent?.ClearData();
		}
	}

	private void DestroyStreamingStrategyMesh()
	{
		ClearMeshStreamingTimeout();
		int streamingHandleId = StreamingHandleId;
		StreamingHandleId = 0;
		if (streamingHandleId != 0)
		{
			MeshStreamController.Instance.RemoveMeshStreamTask(streamingHandleId);
		}
	}

	private void ClearMeshStreamingTimeout()
	{
		if (MeshStreamingTimeoutTimer != null)
		{
			TimerSystem.RealTimeInstance.Remove(MeshStreamingTimeoutTimer);
			MeshStreamingTimeoutTimer = null;
		}
	}
}
