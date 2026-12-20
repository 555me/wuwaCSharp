using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Extension;

public class UiModelUtil : Singleton
{
	private static UiModelUtil? _instance;

	public static UiModelUtil Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiModelUtil();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void PlayEffectOnRootByPath(UiModelBase model, string effectPath)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		UiModelEffectComponent uiModelEffectComponent = model.CheckGetComponent<UiModelEffectComponent>();
		USkeletalMeshComponent val = model.CheckGetComponent<UiModelActorComponent>()?.MainMeshComponent;
		if (val == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)44, "MainMeshComponent为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			uiModelEffectComponent?.PlayEffectOnRoot(effectPath, (USceneComponent)(object)val, CharacterNameDefines.Instance.ROOT, isForceShow: true);
		}
	}

	public void PlayEffectOnRoot(UiModelBase model, string effectId)
	{
		string effectPath = EffectUtil.GetEffectPath(effectId);
		PlayEffectOnRootByPath(model, effectPath);
	}

	public void PlayEffectOnRootWithCallback(UiModelBase model, string effectId, Action<int> callback)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		UiModelEffectComponent uiModelEffectComponent = model.CheckGetComponent<UiModelEffectComponent>();
		UiModelActorComponent? uiModelActorComponent = model.CheckGetComponent<UiModelActorComponent>();
		string effectPath = EffectUtil.GetEffectPath(effectId);
		USkeletalMeshComponent val = uiModelActorComponent?.MainMeshComponent;
		if (val == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)44, "MainMeshComponent为空", default(ReadOnlySpan<(string, object)>));
		}
		else if (uiModelEffectComponent != null)
		{
			int id = uiModelEffectComponent.PlayEffectByPath(effectPath, (USceneComponent)(object)val, CharacterNameDefines.Instance.ROOT, attached: true, attachLocationOnly: false, Vector.ZeroVectorDouble, Rotator.ZeroRotator, Vector.OneVectorDouble, isForceShow: true);
			EffectSystem.Instance.AddFinishCallback(id, callback);
		}
	}

	public void PlayEffectAtRootComponentByPath(UiModelBase model, string effectPath)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		UiModelEffectComponent uiModelEffectComponent = model.CheckGetComponent<UiModelEffectComponent>();
		UiModelActorComponent? uiModelActorComponent = model.CheckGetComponent<UiModelActorComponent>();
		object obj;
		if (uiModelActorComponent == null)
		{
			obj = null;
		}
		else
		{
			AActor? actor = uiModelActorComponent.Actor;
			obj = ((actor != null) ? actor.RootComponent : null);
		}
		USceneComponent val = (USceneComponent)obj;
		if (val == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)44, "Actor为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			uiModelEffectComponent?.PlayEffectOnRoot(effectPath, val, FNameUtil.EMPTY, isForceShow: true);
		}
	}

	public void PlayEffectAtRootComponent(UiModelBase model, string effectId)
	{
		string effectPath = EffectUtil.GetEffectPath(effectId);
		PlayEffectAtRootComponentByPath(model, effectPath);
	}

	public int SetRenderingMaterial(UiModelBase model, string materialId)
	{
		return model.CheckGetComponent<UiModelRenderingMaterialComponent>()?.SetRenderingMaterial(materialId) ?? 0;
	}

	public void RemoveRenderingMaterial(UiModelBase model, int materialHandleId)
	{
		model.CheckGetComponent<UiModelRenderingMaterialComponent>()?.RemoveRenderingMaterial(materialHandleId);
	}

	public bool SetVisible(UiModelBase model, bool visible)
	{
		return model.CheckGetComponent<UiModelDataComponent>()?.SetVisible(visible) ?? false;
	}

	public void SetWeaponLevelMaterialBreachLevel(UiModelBase model, int breachLevel)
	{
		model.CheckGetComponent<UiWeaponLevelMaterialComponent>()?.SetBreachLevel(breachLevel);
	}

	public void TryApplyWeaponLevelMaterial(UiModelBase model)
	{
		model.CheckGetComponent<UiWeaponLevelMaterialComponent>()?.TryApply();
	}

	public FVector2D GetActorLguiPos(AActor actor, Vector offset = null)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (offset == null)
		{
			offset = Vector.ZeroVectorProxy;
		}
		FVectorDouble val = actor.D_K2_GetActorLocation();
		FVectorDouble val2 = offset.ToUeVector(false);
		FVectorDouble val3 = (ref val) + (ref val2);
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		FVector2D val4 = default;
		UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)Global.CharacterController, ref val3, ref val4, true);
		FVector2D val5 = canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val4);
		Vector2D viewportSize = LGuiExtension.GetViewportSize();
		viewportSize.Set((double)val5.X - viewportSize.X / 2.0, (double)val5.Y - viewportSize.Y / 2.0);
		return viewportSize.ToUeVector2D(false);
	}

	public void SetTransformByTag(UiModelBase model, string tag)
	{
		model.CheckGetComponent<UiModelActorComponent>()?.SetTransformByTag("MonsterCase");
	}

	public void SelectDangoActor(TsUiSceneDangoActor actor, bool isSelect)
	{
		actor.Model.CheckGetComponent<UiDangoMaterialChangeComponent>()?.ReplaceSelectMaterial(isSelect);
	}

	public void DangoFadeIn(TsUiSceneDangoActor actor, ERoleFadeCurveDefine? curveId, Action fadeFinishCallBack = null)
	{
		if (curveId == null)
		{
			curveId = ERoleFadeCurveDefine.RoleFadeInCurve;
		}
		UiModelFadeComponent? uiModelFadeComponent = actor.Model.CheckGetComponent<UiModelFadeComponent>();
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("RoleFadeInDuration").GetValueOrDefault();
		if (uiModelFadeComponent != null)
		{
			float duration = valueOrDefault;
			ERoleFadeCurveDefine? eRoleFadeCurveDefine = curveId;
			uiModelFadeComponent.Fade(1f, 0f, duration, eRoleFadeCurveDefine.HasValue ? ((string)eRoleFadeCurveDefine.GetValueOrDefault()) : null, fadeFinishCallBack);
		}
	}

	public void DangoFadeOut(TsUiSceneDangoActor roleActor, ERoleFadeCurveDefine? curveId, Action fadeFinishCallBack = null)
	{
		if (curveId == null)
		{
			curveId = ERoleFadeCurveDefine.RoleFadeOutCurve;
		}
		UiModelFadeComponent? uiModelFadeComponent = roleActor.Model.CheckGetComponent<UiModelFadeComponent>();
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("RoleFadeOutDuration").GetValueOrDefault();
		if (uiModelFadeComponent != null)
		{
			float duration = valueOrDefault;
			ERoleFadeCurveDefine? eRoleFadeCurveDefine = curveId;
			uiModelFadeComponent.Fade(0f, 1f, duration, eRoleFadeCurveDefine.HasValue ? ((string)eRoleFadeCurveDefine.GetValueOrDefault()) : null, fadeFinishCallBack);
		}
	}

	public void ModelFadeIn(UiModelBase model, ERoleFadeCurveDefine? curveId, Action fadeFinishCallBack = null)
	{
		if (curveId == null)
		{
			curveId = ERoleFadeCurveDefine.RoleFadeInCurve;
		}
		if (model != null)
		{
			UiModelFadeComponent? uiModelFadeComponent = model.CheckGetComponent<UiModelFadeComponent>();
			int valueOrDefault = ConfigCommonParamById.GetIntConfig("RoleFadeInDuration").GetValueOrDefault();
			if (uiModelFadeComponent != null)
			{
				float duration = valueOrDefault;
				ERoleFadeCurveDefine? eRoleFadeCurveDefine = curveId;
				uiModelFadeComponent.Fade(1f, 0f, duration, eRoleFadeCurveDefine.HasValue ? ((string)eRoleFadeCurveDefine.GetValueOrDefault()) : null, fadeFinishCallBack);
			}
		}
	}

	public void ModelFadeOut(UiModelBase model, ERoleFadeCurveDefine? curveId, Action fadeFinishCallBack = null)
	{
		if (curveId == null)
		{
			curveId = ERoleFadeCurveDefine.RoleFadeOutCurve;
		}
		if (model != null)
		{
			UiModelFadeComponent? uiModelFadeComponent = model.CheckGetComponent<UiModelFadeComponent>();
			int valueOrDefault = ConfigCommonParamById.GetIntConfig("RoleFadeOutDuration").GetValueOrDefault();
			if (uiModelFadeComponent != null)
			{
				float duration = valueOrDefault;
				ERoleFadeCurveDefine? eRoleFadeCurveDefine = curveId;
				uiModelFadeComponent.Fade(0f, 1f, duration, eRoleFadeCurveDefine.HasValue ? ((string)eRoleFadeCurveDefine.GetValueOrDefault()) : null, fadeFinishCallBack);
			}
		}
	}

	public void SetDitherEffect(UiModelBase model, float value)
	{
		model.CheckGetComponent<UiModelDataComponent>()?.SetDitherEffect(value);
	}

	public void StopFade(UiModelBase model)
	{
		model.CheckGetComponent<UiModelFadeComponent>()?.StopFade();
	}

	public Dictionary<EUiModelMorphType, IUiMorphId>? GetRoleMorphConfigMap(int roleConfigId, int roleSkinId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		List<RoleMorph> roleMorphConfigList = RoleConfig.Instance.GetRoleMorphConfigList(roleConfigId, roleSkinId);
		if (roleMorphConfigList == null || roleMorphConfigList.Count == 0)
		{
			return null;
		}
		Dictionary<EUiModelMorphType, IUiMorphId> dictionary = new Dictionary<EUiModelMorphType, IUiMorphId>();
		foreach (RoleMorph item in roleMorphConfigList)
		{
			RoleMorph current = item;
			if (current.Morph != 0 && current.UiMeshId != 0)
			{
				SModelConfig modelConfig = ModelUtil.GetModelConfig(current.UiMeshId);
				string mainMeshPath = ((FSoftObjectPtr)modelConfig.网格体).ToAssetPathName();
				string uiScenePerformanceABP = current.UiScenePerformanceABP;
				List<string> childMeshPathList = GetChildMeshPathList(current.UiMeshId);
				UiMorphId value = new UiMorphId
				{
					MainMeshPath = mainMeshPath,
					AnimPath = uiScenePerformanceABP,
					ChildMeshPathList = childMeshPathList,
					DecorationMeshConfigArray = modelConfig.UiModelDecorationArray,
					RoleBody = current.RoleBody
				};
				dictionary[(EUiModelMorphType)current.Morph] = value;
			}
		}
		if (dictionary.Count > 0)
		{
			EUiModelMorphType key = EUiModelMorphType.默认形态;
			RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(roleSkinId);
			if (roleSkinData != null)
			{
				int uiMeshId = roleSkinData.GetUiMeshId();
				SModelConfig modelConfig2 = ModelUtil.GetModelConfig(uiMeshId);
				string mainMeshPath2 = ((FSoftObjectPtr)modelConfig2.网格体).ToAssetPathName();
				RoleSkin roleSkinConfig = roleSkinData.GetRoleSkinConfig();
				string uiScenePerformanceABP2 = roleSkinConfig.UiScenePerformanceABP;
				List<string> childMeshPathList2 = GetChildMeshPathList(uiMeshId);
				UiMorphId uiMorphId = new UiMorphId
				{
					MainMeshPath = mainMeshPath2,
					AnimPath = uiScenePerformanceABP2,
					ChildMeshPathList = childMeshPathList2
				};
				roleSkinConfig = roleSkinData.GetRoleSkinConfig();
				uiMorphId.RoleBody = roleSkinConfig.RoleBody;
				uiMorphId.DecorationMeshConfigArray = modelConfig2.UiModelDecorationArray;
				UiMorphId value2 = uiMorphId;
				dictionary[key] = value2;
			}
		}
		return dictionary;
	}

	private List<string>? GetChildMeshPathList(int modelId)
	{
		TArray<SModelChildMeshConfig> uI用子网格体 = ModelUtil.GetModelConfig(modelId).UI用子网格体;
		if (uI用子网格体 != null)
		{
			int num = uI用子网格体.Num();
			if (num > 0)
			{
				List<string> list = new List<string>(num);
				for (int i = 0; i < num; i++)
				{
					list.Add(((FSoftObjectPtr)uI用子网格体.Get(i).SkeletalMesh).ToAssetPathName());
				}
				return list;
			}
		}
		return null;
	}

	public void CheckPathListAndAdd(List<string> pathList, List<string>? checkPathList)
	{
		if (checkPathList == null || checkPathList.Count <= 0)
		{
			return;
		}
		foreach (string checkPath in checkPathList)
		{
			if (!StringUtils.IsEmpty(checkPath))
			{
				pathList.Add(checkPath);
			}
		}
	}

	public void PlayRoleMontage(UiModelBase model, EPerformanceRoleState roleState, bool reLoop = false, bool reLoopFromLoopToStart = false, bool waitLaseStateEnd = false)
	{
		model.CheckGetComponent<UiRoleStateMachineComponent>()?.SetState(roleState, reLoop, reLoopFromLoopToStart, waitLaseStateEnd);
	}

	public List<T>? GetSelfAndOwnerComponents<T>(AActor outer, bool includeOwner = false) where T : UiModelComponentBase
	{
		List<T> list = new List<T>();
		T uiModelComponent = GetUiModelComponent<T>(outer);
		if (uiModelComponent != null)
		{
			list.Add(uiModelComponent);
		}
		if (!includeOwner)
		{
			return list;
		}
		AActor attachRootParentActor = outer.GetAttachRootParentActor();
		if (attachRootParentActor != null && ((UnrealObject)attachRootParentActor).IsValid())
		{
			T uiModelComponent2 = GetUiModelComponent<T>(attachRootParentActor);
			if (uiModelComponent2 != null)
			{
				list.Add(uiModelComponent2);
			}
		}
		return list;
	}

	public T? GetUiModelComponent<T>(AActor outer) where T : UiModelComponentBase
	{
		if (outer is TsUiSceneRoleActor { Model: var model })
		{
			if (model == null)
			{
				return null;
			}
			return model.CheckGetComponent<T>();
		}
		if (outer is TsSkeletalObserver { Model: var model2 })
		{
			if (model2 == null)
			{
				return null;
			}
			return model2.GetComponent<T>();
		}
		return null;
	}

	public static string GetValidAssetPath(string path)
	{
		if (!string.IsNullOrEmpty(path) && !(path == "None"))
		{
			return path;
		}
		return string.Empty;
	}

	public static void RefreshRoleOrnaments(UiModelBase model, OrnamentModelContext[]? contexts = null, bool forceRefresh = false)
	{
		model.CheckGetComponent<UiRoleOrnamentComponent>()?.RefreshModels(contexts, forceRefresh);
	}

	public static void LoadRoleModelWithOrnaments(UiModelBase model, int roleId, int roleSkinId, OrnamentModelContext[]? ornamentContexts = null, bool waitMeshStreaming = false, Action? callback = null)
	{
		UiRoleOrnamentComponent uiRoleOrnamentComponent = model.CheckGetComponent<UiRoleOrnamentComponent>();
		if (ornamentContexts != null)
		{
			uiRoleOrnamentComponent?.SetPendingContexts(ornamentContexts);
		}
		model.CheckGetComponent<UiRoleLoadComponent>()?.LoadModelByRoleDataId(roleId, roleSkinId, waitMeshStreaming, callback);
		if (uiRoleOrnamentComponent != null && uiRoleOrnamentComponent.HasPendingContexts())
		{
			uiRoleOrnamentComponent.RefreshModels(uiRoleOrnamentComponent.ConsumePendingContexts());
		}
	}

	public static OrnamentModelContext BuildOrnamentModelContext(int skinId, int ornamentId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Ornament value = RoleConfig.Instance.GetOrnamentConfig(ornamentId).Value;
		int skinOrnamentModelId = RoleUtils.GetSkinOrnamentModelId(skinId, ornamentId);
		List<long> list = new List<long>();
		for (int i = 0; i < value.OrnamentUiBuffLength; i++)
		{
			list.Add(value.OrnamentUiBuff(i));
		}
		List<string> list2 = new List<string>();
		for (int j = 0; j < value.UiModelEquipTagsLength; j++)
		{
			list2.Add(value.UiModelEquipTags(j));
		}
		return new OrnamentModelContext
		{
			ModelId = skinOrnamentModelId,
			HideInUi = value.HideInUi,
			OrnamentUiBuff = list,
			EquipTags = list2
		};
	}

	public static List<OrnamentModelContext> GetSkinWearingOrnamentContexts(int roleId, int skinId)
	{
		List<int> roleSkinAllWearingOrnaments = RoleOrnamentModel.Instance.GetRoleSkinAllWearingOrnaments(roleId, skinId);
		if (roleSkinAllWearingOrnaments.Count == 0)
		{
			return new List<OrnamentModelContext>();
		}
		List<OrnamentModelContext> list = new List<OrnamentModelContext>();
		foreach (int item in roleSkinAllWearingOrnaments)
		{
			list.Add(BuildOrnamentModelContext(skinId, item));
		}
		return list;
	}

	public static bool NeedPreHideAnsEffectOnEnd(UiAnsContextBase ansContext)
	{
		if (!(ansContext is UiEffectAnsContext { EffectPath: not null } uiEffectAnsContext))
		{
			return false;
		}
		if (uiEffectAnsContext.AllowDelayedEnd)
		{
			return false;
		}
		if (uiEffectAnsContext.ForceImmediateStop && !uiEffectAnsContext.PlayOnEnd)
		{
			return true;
		}
		foreach (string preHideOnAnsEndEffect in UiModelAnsPreHideConfig.PreHideOnAnsEndEffects)
		{
			if (uiEffectAnsContext.EffectPath.Contains(preHideOnAnsEndEffect))
			{
				return true;
			}
		}
		return false;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiModelUtil? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiModelUtil()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
