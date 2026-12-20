using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.Entity.Struct;
using UnrealEngine;

public class UiMechaLoadComponent : UiModelLoadComponent
{
	private UiMechaDataComponent? UiMechaDataComponent;

	private bool ShowIntent;

	private bool SubModelRequested;

	private bool ReadyGateOpen;

	private bool BatchingReuseDelta;

	private Action? MechaReadyCallBack;

	protected override void OnInit()
	{
		base.OnInit();
		UiMechaDataComponent = Owner.CheckGetComponent<UiMechaDataComponent>();
	}

	protected override void OnEnd()
	{
		base.OnEnd();
		UiMechaDataComponent = null;
		MechaReadyCallBack = null;
	}

	protected override string GetAnimClassPath()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(UiMechaDataComponent.MechaConfigId);
		if (!mechaModelConfig.HasValue)
		{
			return string.Empty;
		}
		MechaModel value = mechaModelConfig.Value;
		return value.UiScenePerformanceABP;
	}

	public void LoadMecha(MechaModelLoadParam param, bool waitMeshStreaming = false, Action? mechaReadyCallBack = null)
	{
		MechaReadyCallBack = mechaReadyCallBack;
		if (CanReuseMainMesh(param))
		{
			SubModelRequested = true;
			ReadyGateOpen = false;
			BatchingReuseDelta = true;
			ApplyReuseDelta(param);
			BatchingReuseDelta = false;
			ApplyMechaVisible();
			RefreshMechaReady();
		}
		else
		{
			UiMechaDataComponent.SetLoadParam(param);
			SubModelRequested = false;
			ReadyGateOpen = false;
			LoadFinishCallBack = OnMainMeshLoadFinish;
			LoadModel(waitMeshStreaming);
			ApplyMechaVisible();
		}
	}

	private bool CanReuseMainMesh(MechaModelLoadParam param)
	{
		if (UiMechaDataComponent?.MechaConfigId == param.ModelId)
		{
			UiModelDataComponent? uiModelDataComponent = UiModelDataComponent;
			if (uiModelDataComponent == null)
			{
				return false;
			}
			return uiModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete;
		}
		return false;
	}

	private void ApplyReuseDelta(MechaModelLoadParam param)
	{
		UiMechaPartComponent uiMechaPartComponent = Owner.CheckGetComponent<UiMechaPartComponent>();
		UiMechaAttachmentComponent uiMechaAttachmentComponent = Owner.CheckGetComponent<UiMechaAttachmentComponent>();
		List<int> list = new List<int>(UiMechaDataComponent.GetPartMap().Keys);
		if (param.Parts != null)
		{
			for (int i = 0; i < param.Parts.Count; i++)
			{
				MechaPartLoadParam mechaPartLoadParam = param.Parts[i];
				bool flag = uiMechaPartComponent?.IsPartModelReusable(mechaPartLoadParam.PartTypeId, mechaPartLoadParam.PartId) ?? false;
				uiMechaPartComponent?.ReplacePart(mechaPartLoadParam);
				if (!flag)
				{
					uiMechaAttachmentComponent?.ReloadPartAttachment(mechaPartLoadParam.PartTypeId);
				}
				list.Remove(mechaPartLoadParam.PartTypeId);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			uiMechaPartComponent?.RemovePart(list[j]);
		}
	}

	public void SetShowIntent(bool show)
	{
		ShowIntent = show;
		RefreshMechaReady();
	}

	public bool IsMechaShown()
	{
		if (ShowIntent)
		{
			return ReadyGateOpen;
		}
		return false;
	}

	public void RefreshMechaReady()
	{
		if (!BatchingReuseDelta)
		{
			if (!ReadyGateOpen)
			{
				ReadyGateOpen = IsAllSubModelSettled();
			}
			ApplyMechaVisible();
			Owner.CheckGetComponent<UiMechaPartComponent>()?.SyncAllPartVisible();
			Owner.CheckGetComponent<UiMechaAttachmentComponent>()?.SyncAllAttachmentVisible();
			if (ReadyGateOpen && MechaReadyCallBack != null)
			{
				Action? mechaReadyCallBack = MechaReadyCallBack;
				MechaReadyCallBack = null;
				mechaReadyCallBack();
			}
		}
	}

	private bool IsAllSubModelSettled()
	{
		if (SubModelRequested)
		{
			UiModelDataComponent? uiModelDataComponent = UiModelDataComponent;
			if (uiModelDataComponent != null && uiModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete)
			{
				UiMechaPartComponent? uiMechaPartComponent = Owner.CheckGetComponent<UiMechaPartComponent>();
				if (uiMechaPartComponent != null && !uiMechaPartComponent.IsAllPartSettled())
				{
					return false;
				}
				return Owner.CheckGetComponent<UiMechaAttachmentComponent>()?.IsAllAttachmentSettled() ?? true;
			}
		}
		return false;
	}

	private void ApplyMechaVisible()
	{
		bool flag = IsMechaShown();
		UiModelUtil.Instance.SetVisible(Owner, flag);
		UiModelDataComponent?.SetLoadingVisible(flag);
		Owner.CheckGetComponent<UiModelActorComponent>()?.OnModelVisibleChange(flag);
	}

	private void OnMainMeshLoadFinish()
	{
		Owner.CheckGetComponent<UiMechaPartComponent>()?.LoadAllPart();
		Owner.CheckGetComponent<UiMechaAttachmentComponent>()?.LoadAllAttachment();
		SubModelRequested = true;
		RefreshMechaReady();
	}

	public void LoadSubModel(UiModelBase model, SDecorationMechConfig config, string meshPath, Func<bool> isTargetAlive, Action<int> meshStreamTaskCallBack, Action<bool> loadFinishCallBack)
	{
		UiModelActorComponent actorComponent = model.CheckGetComponent<UiModelActorComponent>();
		UiModelDataComponent dataComponent = model.CheckGetComponent<UiModelDataComponent>();
		if (actorComponent == null || dataComponent == null)
		{
			loadFinishCallBack(obj: false);
			return;
		}
		string animClassPath = UiModelUtil.GetValidAssetPath(((FSoftObjectPtr)config.UIAnimBlueprint).ToAssetPathName());
		if (string.IsNullOrEmpty(animClassPath))
		{
			animClassPath = UiModelUtil.GetValidAssetPath(((FSoftObjectPtr)config.AnimBlueprint).ToAssetPathName());
		}
		List<string> list = new List<string> { meshPath };
		if (!string.IsNullOrEmpty(animClassPath))
		{
			list.Add(animClassPath);
		}
		dataComponent.SetModelLoadState(EUiModelLoadState.IsLoading);
		UiModelResourcesManager.Instance.LoadUiModelResources(list, (EUiRoleLoadResult result, Dictionary<string, UObject>? resultMap) =>
		{
			if (isTargetAlive())
			{
				UObject? obj = resultMap?.GetValueOrDefault(meshPath);
				USkeletalMesh val = (USkeletalMesh)(object)((obj is USkeletalMesh) ? obj : null);
				if (val == null)
				{
					loadFinishCallBack(obj: false);
				}
				else
				{
					object obj2;
					if (!string.IsNullOrEmpty(animClassPath))
					{
						UObject? valueOrDefault = resultMap.GetValueOrDefault(animClassPath);
						obj2 = ((valueOrDefault is UClass) ? valueOrDefault : null);
					}
					else
					{
						obj2 = null;
					}
					UClass newAnimClass = (UClass)obj2;
					actorComponent.ChangeMesh(val, newAnimClass);
					USkeletalMeshComponent mainMeshComponent = actorComponent.MainMeshComponent;
					if (mainMeshComponent != null)
					{
						((UPrimitiveComponent)mainMeshComponent).bForceMipStreaming = true;
					}
					UiModelUtil.Instance.SetVisible(model, visible: false);
					actorComponent.OnModelVisibleChange(visible: false);
					TArray<USkeletalMesh> val2 = new TArray<USkeletalMesh>();
					val2.Add(val);
					MeshStreamTaskContext context = new MeshStreamTaskContext
					{
						SkeletalMeshes = val2,
						OnTaskFinish = () =>
						{
							if (isTargetAlive())
							{
								dataComponent.SetModelLoadState(EUiModelLoadState.LoadComplete);
								loadFinishCallBack(obj: true);
							}
						}
					};
					meshStreamTaskCallBack(MeshStreamController.Instance.AddMeshStreamTask(context));
				}
			}
		}, (EResourceLoadPriority)100);
	}

	public void SpawnSubModelUiEffects(UiModelBase model, SDecorationMechConfig config)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		if (config.UIEffects.Num() <= 0)
		{
			return;
		}
		USkeletalMeshComponent val = model.CheckGetComponent<UiModelActorComponent>()?.MainMeshComponent;
		UiModelEffectComponent uiModelEffectComponent = model.CheckGetComponent<UiModelEffectComponent>();
		if (val != null && uiModelEffectComponent != null)
		{
			for (int i = 0; i < config.UIEffects.Num(); i++)
			{
				SDecorationConfig_Effect sDecorationConfig_Effect = config.UIEffects.Get(i);
				FTransform effectTrans = sDecorationConfig_Effect.EffectTrans;
				FTransformDouble val2 = new FTransformDouble(ref effectTrans);
				FVectorDouble translation = val2.Translation;
				FVector scale3D = val2.Scale3D;
				UiModelEffectPlayContext context = new UiModelEffectPlayContext
				{
					EffectPath = ((FSoftObjectPtr)sDecorationConfig_Effect.EffectData).ToAssetPathName(),
					AttachTargetComponent = (USceneComponent?)(object)val,
					Transform = val2,
					Location = new FVectorDouble(translation.X, translation.Y, translation.Z),
					Rotator = val2.Rotation.Rotator(),
					Scale = new FVectorDouble((double)scale3D.X, (double)scale3D.Y, (double)scale3D.Z),
					SocketName = (FNameUtil.GetDynamicFName(sDecorationConfig_Effect.EffectSocketName) ?? FName.NAME_None),
					IsForceShow = false
				};
				uiModelEffectComponent.PlayEffectByContext(context);
			}
			UiModelDataComponent? uiModelDataComponent = model.CheckGetComponent<UiModelDataComponent>();
			if (uiModelDataComponent == null || !uiModelDataComponent.GetVisible())
			{
				uiModelEffectComponent.OnModelVisibleChange(visible: false);
			}
		}
	}

	public void BindSubModelMaterialSync(UiModelBase model, SDecorationMechConfig config)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		string subMeshName = config.SubMeshName;
		if (string.IsNullOrEmpty(subMeshName) || string.Equals(subMeshName, "None", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		Nullable dynamicFName = FNameUtil.GetDynamicFName(subMeshName);
		if (!dynamicFName.HasValue)
		{
			return;
		}
		UKuroMaterialControllerComponent materialController = GetMaterialController(UiModelActorComponent?.Actor);
		AActor val = model.CheckGetComponent<UiModelActorComponent>()?.Actor;
		UKuroMaterialControllerComponent materialController2 = GetMaterialController(val);
		if (materialController == null || materialController2 == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("同步名", subMeshName);
			buffer[1] = ("主体为空", materialController == null);
			buffer[2] = ("子模型为空", materialController2 == null);
			instance.Warn((ELogModule)357, (ELogAuthor)26, "机甲子模型材质同步缺少材质控制器", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		UActorComponent componentByClass = val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroMaterialControllerSyncComponent.StaticClass()));
		UKuroMaterialControllerSyncComponent val2 = (UKuroMaterialControllerSyncComponent)(object)((componentByClass is UKuroMaterialControllerSyncComponent) ? componentByClass : null);
		if (val2 == null)
		{
			TSubclassOf<UActorComponent> val3 = TSubclassOf<UActorComponent>.op_Implicit(UKuroMaterialControllerSyncComponent.StaticClass());
			FTransform val4 = new FTransform();
			UActorComponent val5 = val.AddComponentByClass(val3, false, ref val4, false, default(FName));
			val2 = (UKuroMaterialControllerSyncComponent)(object)((val5 is UKuroMaterialControllerSyncComponent) ? val5 : null);
			if (val2 == null)
			{
				return;
			}
			((UActorComponent)val2).SetTickableWhenPaused(true);
		}
		val2.Bind(materialController, materialController2, dynamicFName.Value, true);
	}

	public static void UnbindSubModelMaterialSync(UiModelBase? model)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		AActor? obj = model?.CheckGetComponent<UiModelActorComponent>()?.Actor;
		UActorComponent obj2 = ((obj != null) ? obj.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroMaterialControllerSyncComponent.StaticClass())) : null);
		UActorComponent obj3 = ((obj2 is UKuroMaterialControllerSyncComponent) ? obj2 : null);
		if (obj3 != null)
		{
			((UKuroMaterialControllerSyncComponent)obj3).Unbind();
		}
	}

	private static UKuroMaterialControllerComponent? GetMaterialController(AActor? actor)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent obj = ((actor != null) ? actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroMaterialControllerComponent.StaticClass())) : null);
		return (UKuroMaterialControllerComponent?)(object)((obj is UKuroMaterialControllerComponent) ? obj : null);
	}
}
