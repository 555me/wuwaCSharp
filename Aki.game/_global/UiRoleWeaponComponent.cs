using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

public class UiRoleWeaponComponent : UiModelComponentBase, IUiModelVisible, IUiModelSetDitherEffect, IUiModelSetPlanarReflectionRenderOffset
{
	private UiModelDataComponent? ModelDataComponent;

	private UiRoleDataComponent? RoleDataComponent;

	private UiModelActorComponent? ActorComponent;

	private UiModelAnsControllerComponent? AnsControllerComponent;

	private WeaponDataBase? WeaponData;

	private int WeaponSkinId = -1;

	private readonly List<SkeletalObserverHandle> WeaponHandleList = new List<SkeletalObserverHandle>();

	private int WeaponCount;

	private readonly List<string> WeaponSocketNames = new List<string>();

	private readonly List<EWeaponState> WeaponStateList = new List<EWeaponState>();

	private readonly List<bool> WeaponStatesOnRole = new List<bool>();

	private readonly HashSet<int> PendingShowMaterialControllers = new HashSet<int>();

	private readonly Dictionary<int, Formation3DEffectFade> FormationFades = new Dictionary<int, Formation3DEffectFade>();

	private bool UseFormation3DPreparation
	{
		get
		{
			if (Owner.GetComponentByCtor<UiModelLoadComponent>() is UiFormationRoleLoadComponent uiFormationRoleLoadComponent)
			{
				return uiFormationRoleLoadComponent.IsFormation3DOptimizationActive;
			}
			return false;
		}
	}

	private bool UseFormation3DFade
	{
		get
		{
			if (Owner.GetComponentByCtor<UiModelLoadComponent>() is UiFormationRoleLoadComponent uiFormationRoleLoadComponent)
			{
				return uiFormationRoleLoadComponent.UseFormation3DMipRequest;
			}
			return false;
		}
	}

	public void ClearFormation3DPreparation()
	{
		PendingShowMaterialControllers.Clear();
		foreach (KeyValuePair<int, Formation3DEffectFade> formationFade in FormationFades)
		{
			WeaponHandleList[formationFade.Key].Model?.CheckGetComponent<UiModelDataComponent>()?.SetVisible(visible: false);
			formationFade.Value.Dispose();
		}
		FormationFades.Clear();
		NeedTick = false;
	}

	protected override void OnTick(float deltaTime)
	{
		if (!UseFormation3DFade)
		{
			ClearFormation3DPreparation();
			return;
		}
		for (int i = 0; i < WeaponHandleList.Count; i++)
		{
			if (!FormationFades.TryGetValue(i, out Formation3DEffectFade value) || WeaponStateList[i] != EWeaponState.Showing || !ModelDataComponent.GetVisible())
			{
				continue;
			}
			ShowWeaponByIndex(i);
			UiModelBase? model = WeaponHandleList[i].Model;
			if (model != null && model.CheckGetComponent<UiModelDataComponent>()?.GetVisible() == true)
			{
				bool isFading = value.IsFading;
				value.Tick(deltaTime);
				if (isFading && !value.IsFading)
				{
					(WeaponHandleList[i].Model?.CheckGetComponent<UiModelDataComponent>())?.SetDitherEffect(ModelDataComponent.GetDitherEffectValue());
				}
			}
		}
		NeedTick = HasUnfinishedFormationFade();
	}

	private bool HasUnfinishedFormationFade()
	{
		foreach (Formation3DEffectFade value in FormationFades.Values)
		{
			if (!value.IsFinished)
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnInit()
	{
		RoleDataComponent = Owner.CheckGetComponent<UiRoleDataComponent>();
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		AnsControllerComponent = Owner.CheckGetComponent<UiModelAnsControllerComponent>();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnRoleMeshLoadComplete);
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelSetMorphTypeComplete, OnRoleMeshLoadComplete);
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelRoleDataIdChange, OnRoleIdChange);
		AnsControllerComponent?.RegisterAnsTrigger(typeof(UiWeaponAnsContext), OnAnsBegin, OnAnsEnd);
	}

	protected override void OnEnd()
	{
		ClearFormation3DPreparation();
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnRoleMeshLoadComplete);
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelSetMorphTypeComplete, OnRoleMeshLoadComplete);
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelRoleDataIdChange, OnRoleIdChange);
		foreach (SkeletalObserverHandle weaponHandle in WeaponHandleList)
		{
			SkeletalObserverManager.DestroySkeletalObserver(weaponHandle);
		}
	}

	public void OnModelDitherEffectChange(float value)
	{
		SetDitherEffect(value);
	}

	public void OnModelVisibleChange(bool visible)
	{
		for (int i = 0; i < WeaponStatesOnRole.Count; i++)
		{
			if (WeaponStatesOnRole[i] & visible)
			{
				ShowWeaponByIndex(i);
			}
			else
			{
				HideWeaponByIndex(i);
			}
		}
	}

	private void TrimWeaponHandles(int targetCount)
	{
		for (int num = WeaponHandleList.Count - 1; num >= targetCount; num--)
		{
			if (FormationFades.Remove(num, out Formation3DEffectFade value))
			{
				value.Dispose();
			}
			SkeletalObserverManager.DestroySkeletalObserver(WeaponHandleList[num]);
			WeaponHandleList.RemoveAt(num);
			WeaponStateList.RemoveAt(num);
			WeaponStatesOnRole.RemoveAt(num);
			PendingShowMaterialControllers.Remove(num);
		}
	}

	public void Refresh()
	{
		if (WeaponData == null)
		{
			return;
		}
		int[] models = WeaponData.GetModels(WeaponSkinId);
		WeaponCount = models.Length;
		TrimWeaponHandles(WeaponCount);
		for (int i = WeaponHandleList.Count; i < WeaponCount; i++)
		{
			SkeletalObserverHandle item = SkeletalObserverManager.NewSkeletalObserver(EUiModelUseWay.WeaponOnRole);
			WeaponHandleList.Add(item);
			WeaponStateList.Add(EWeaponState.None);
			WeaponStatesOnRole.Add(item: false);
			HideWeaponByIndex(i);
		}
		for (int j = 0; j < WeaponCount; j++)
		{
			UiModelBase model = WeaponHandleList[j].Model;
			model.CheckGetComponent<UiWeaponDataComponent>()?.SetWeaponData(WeaponData);
			UiModelUtil.Instance.SetWeaponLevelMaterialBreachLevel(model, WeaponData.GetBreachLevel());
			UiModelLoadComponent? uiModelLoadComponent = model.CheckGetComponent<UiModelLoadComponent>();
			int weaponIndex = j;
			if (uiModelLoadComponent != null)
			{
				ResetFormationWeaponFadeForReload(weaponIndex, model);
			}
			uiModelLoadComponent?.LoadModelByModelId(models[j], waitMeshStreaming: false, () =>
			{
				SyncWeaponVisibleWhenLoaded(weaponIndex);
			});
		}
	}

	private void ResetFormationWeaponFadeForReload(int index, UiModelBase model)
	{
		if (UseFormation3DFade)
		{
			model.CheckGetComponent<UiModelDataComponent>()?.SetVisible(visible: false);
			if (FormationFades.Remove(index, out Formation3DEffectFade value))
			{
				value.Dispose();
			}
			NeedTick = HasUnfinishedFormationFade();
		}
	}

	private void SyncWeaponVisibleWhenLoaded(int weaponIndex)
	{
		if (weaponIndex < 0 || weaponIndex >= WeaponHandleList.Count)
		{
			Log.Instance.Error((ELogModule)73, (ELogAuthor)44, "显示武器索引错误", new ReadOnlySpan<(string, object)>(("weaponIndex", (object)weaponIndex)));
			return;
		}
		EWeaponState eWeaponState = WeaponStateList[weaponIndex];
		UiModelBase model = WeaponHandleList[weaponIndex].Model;
		ApplyPlanarReflectionRenderOffset(model);
		if (UseFormation3DPreparation)
		{
			if (eWeaponState == EWeaponState.Showing)
			{
				ShowWeaponByIndex(weaponIndex);
			}
			else
			{
				HideWeaponByIndex(weaponIndex);
			}
		}
		else
		{
			UiModelUtil.Instance.SetVisible(model, eWeaponState == EWeaponState.Showing);
		}
	}

	public void OnRoleIdChange()
	{
		HideAllWeapon();
		ResetWeaponStatesOnRole();
		RefreshWeaponByRole();
	}

	public void RefreshWeaponByRole()
	{
		RefreshWeaponCase();
		int roleDataId = RoleDataComponent.RoleDataId;
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleDataId);
		int skinIdByRoleId = WeaponSkinModel.Instance.GetSkinIdByRoleId(roleDataId);
		if (roleDataById != null)
		{
			if (roleDataById.IsTrialRole())
			{
				WeaponTrialData weaponData = RoleModel.Instance.GetRoleRobotData(roleDataId).GetWeaponData();
				SetWeaponByWeaponData(weaponData, skinIdByRoleId);
			}
			else
			{
				WeaponDataBase weaponDataByRoleDataId = WeaponModel.Instance.GetWeaponDataByRoleDataId(roleDataId);
				SetWeaponByWeaponData(weaponDataByRoleDataId, skinIdByRoleId);
			}
		}
	}

	public void OnRoleMeshLoadComplete()
	{
		AttachWeaponToRole();
		if (!UseFormation3DPreparation || !WeaponStatesOnRole.Contains(item: true))
		{
			return;
		}
		foreach (UiAnsContextBase item in AnsControllerComponent.GetAnsContextSet(typeof(UiWeaponAnsContext)).ContextSet)
		{
			if (item.ExistCount > 0)
			{
				OnAnsBegin(item);
			}
		}
	}

	public void ShowAllWeapon(bool addMaterialController = false)
	{
		for (int i = 0; i < WeaponHandleList.Count; i++)
		{
			ShowWeaponByIndex(i, addMaterialController);
		}
	}

	public void HideAllWeapon(bool playEffect = false)
	{
		for (int i = 0; i < WeaponHandleList.Count; i++)
		{
			HideWeaponByIndex(i, playEffect);
		}
	}

	public void ResetWeaponStatesOnRole()
	{
		for (int i = 0; i < WeaponStatesOnRole.Count; i++)
		{
			WeaponStatesOnRole[i] = false;
		}
	}

	public void ShowWeaponByIndex(int index, bool addMaterialController = false)
	{
		if (index < 0 || index >= WeaponHandleList.Count)
		{
			Log.Instance.Error((ELogModule)73, (ELogAuthor)44, "显示武器索引错误", new ReadOnlySpan<(string, object)>(("index", (object)index)));
			return;
		}
		UiModelBase model = WeaponHandleList[index].Model;
		UiModelDataComponent uiModelDataComponent = model.CheckGetComponent<UiModelDataComponent>();
		if (TryShowWeaponWithPreparation(index, model, uiModelDataComponent, ref addMaterialController))
		{
			return;
		}
		WeaponStateList[index] = EWeaponState.Showing;
		if (uiModelDataComponent?.GetVisible() != true)
		{
			uiModelDataComponent?.SetVisible(visible: true);
			if (addMaterialController)
			{
				UiModelUtil.Instance.SetRenderingMaterial(model, "ChangeWeaponMaterialController");
			}
		}
	}

	private bool TryShowWeaponWithPreparation(int index, UiModelBase model, UiModelDataComponent? modelDataComponent, ref bool addMaterialController)
	{
		if (!UseFormation3DPreparation)
		{
			return false;
		}
		if (addMaterialController)
		{
			PendingShowMaterialControllers.Add(index);
		}
		if (!ModelDataComponent.GetVisible() || ModelDataComponent.GetModelLoadState() != EUiModelLoadState.LoadComplete)
		{
			WeaponStateList[index] = EWeaponState.Hidden;
			modelDataComponent?.SetVisible(visible: false);
			return true;
		}
		addMaterialController |= PendingShowMaterialControllers.Remove(index);
		WeaponStateList[index] = EWeaponState.Showing;
		if (UseFormation3DFade)
		{
			if (!FormationFades.TryGetValue(index, out Formation3DEffectFade value))
			{
				value = new Formation3DEffectFade(() => model.CheckGetComponent<UiModelActorComponent>()?.Actor);
				FormationFades.Add(index, value);
			}
			NeedTick |= !value.IsFinished;
			if (modelDataComponent == null || modelDataComponent.GetModelLoadState() != EUiModelLoadState.LoadComplete || !value.TryStart())
			{
				modelDataComponent?.SetVisible(visible: false);
				return true;
			}
			if (value.IsFinished)
			{
				float ditherEffectValue = ModelDataComponent.GetDitherEffectValue();
				if (modelDataComponent.GetDitherEffectValue() != ditherEffectValue)
				{
					modelDataComponent.SetDitherEffect(ditherEffectValue);
				}
			}
			modelDataComponent.SetVisible(visible: true);
			return true;
		}
		return false;
	}

	public void HideWeaponByIndex(int index, bool playEffect = false)
	{
		if (index < 0 || index >= WeaponHandleList.Count)
		{
			Log.Instance.Error((ELogModule)73, (ELogAuthor)44, "隐藏武器索引错误", new ReadOnlySpan<(string, object)>(("index", (object)index)));
			return;
		}
		UiModelBase model = WeaponHandleList[index].Model;
		UiModelDataComponent uiModelDataComponent = model.CheckGetComponent<UiModelDataComponent>();
		WeaponStateList[index] = EWeaponState.Hidden;
		PendingShowMaterialControllers.Remove(index);
		if (FormationFades.Remove(index, out Formation3DEffectFade value))
		{
			uiModelDataComponent?.SetVisible(visible: false);
			value.Dispose();
			NeedTick = HasUnfinishedFormationFade();
		}
		if (uiModelDataComponent?.GetVisible() == true)
		{
			uiModelDataComponent?.SetVisible(visible: false);
			if (playEffect)
			{
				UiModelUtil.Instance.PlayEffectOnRoot(model, "ShowHideWeaponEffect");
			}
		}
	}

	public void RefreshWeaponCase()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		int roleConfigId = RoleDataComponent.RoleConfigId;
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleConfigId).Value;
		SModelConfig modelConfig = ModelUtil.GetModelConfig(value.UiMeshId);
		if (!((UnrealScriptStructProxy)(object)modelConfig == (UnrealScriptStructProxy)null))
		{
			TArray<string> battleSockets = modelConfig.BattleSockets;
			WeaponSocketNames.Clear();
			for (int i = 0; i < battleSockets.Num(); i++)
			{
				string item = battleSockets.Get(i);
				WeaponSocketNames.Add(item);
			}
		}
	}

	public void RefreshWeaponDa()
	{
		if (WeaponData == null)
		{
			return;
		}
		int breachLevel = WeaponData.GetBreachLevel();
		foreach (SkeletalObserverHandle weaponHandle in WeaponHandleList)
		{
			if (weaponHandle.Model != null)
			{
				UiModelUtil.Instance.SetWeaponLevelMaterialBreachLevel(weaponHandle.Model, breachLevel);
				UiModelUtil.Instance.TryApplyWeaponLevelMaterial(weaponHandle.Model);
			}
		}
	}

	public void AttachWeaponToRole()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		if (ModelDataComponent.GetModelLoadState() != EUiModelLoadState.LoadComplete)
		{
			return;
		}
		USkeletalMeshComponent mainMeshComponent = ActorComponent.MainMeshComponent;
		for (int i = 0; i < WeaponCount; i++)
		{
			SkeletalObserverHandle skeletalObserverHandle = WeaponHandleList[i];
			FName val = ((i < WeaponSocketNames.Count) ? FNameUtil.GetCheckDynamicFName(WeaponSocketNames[i]) : FName.NAME_None);
			UiModelActorComponent? uiModelActorComponent = skeletalObserverHandle.Model?.CheckGetComponent<UiModelActorComponent>();
			if (uiModelActorComponent != null)
			{
				AActor? actor = uiModelActorComponent.Actor;
				if (actor != null)
				{
					actor.K2_AttachToComponent((USceneComponent)(object)mainMeshComponent, val, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
				}
			}
			FHitResult val2 = new FHitResult();
			if (uiModelActorComponent != null)
			{
				AActor? actor2 = uiModelActorComponent.Actor;
				if (actor2 != null)
				{
					actor2.D_K2_SetActorRelativeTransform(ref MathUtils.Instance.DefaultTransformDouble, false, ref val2, false);
				}
			}
		}
	}

	private void HangWeaponByIndex(int index, Nullable socketName)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (index < 0 || index >= WeaponHandleList.Count)
		{
			Log.Instance.Error((ELogModule)73, (ELogAuthor)44, "挂载武器索引错误", new ReadOnlySpan<(string, object)>(("index", (object)index)));
			return;
		}
		UiModelActorComponent? uiModelActorComponent = WeaponHandleList[index].Model?.CheckGetComponent<UiModelActorComponent>();
		if (uiModelActorComponent != null)
		{
			AActor? actor = uiModelActorComponent.Actor;
			if (actor != null)
			{
				actor.K2_AttachToComponent((USceneComponent)(object)ActorComponent.MainMeshComponent, socketName ?? ((index < WeaponSocketNames.Count) ? FNameUtil.GetCheckDynamicFName(WeaponSocketNames[index]) : FName.NAME_None), (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
			}
		}
	}

	public void SetWeaponByWeaponData(WeaponDataBase? weaponData, int weaponSkinId)
	{
		if (weaponData != null)
		{
			WeaponData = weaponData;
			WeaponSkinId = weaponSkinId;
			Refresh();
		}
	}

	public void ReplaceWeaponModel(int[] modelIds, Action? loadFinishCallBack = null)
	{
		WeaponCount = modelIds.Length;
		TrimWeaponHandles(WeaponCount);
		for (int i = WeaponHandleList.Count; i < WeaponCount; i++)
		{
			SkeletalObserverHandle item = SkeletalObserverManager.NewSkeletalObserver(EUiModelUseWay.WeaponOnRole);
			WeaponHandleList.Add(item);
			WeaponStateList.Add(EWeaponState.None);
			WeaponStatesOnRole.Add(item: false);
			HideWeaponByIndex(i);
		}
		int finishCount = 0;
		int breachLevel = WeaponData?.GetBreachLevel() ?? 0;
		for (int j = 0; j < WeaponCount; j++)
		{
			UiModelBase model = WeaponHandleList[j].Model;
			if (model.CheckGetComponent<UiModelDataComponent>()?.ModelConfigId == modelIds[j])
			{
				continue;
			}
			UiModelUtil.Instance.SetWeaponLevelMaterialBreachLevel(model, breachLevel);
			UiModelLoadComponent? uiModelLoadComponent = model.CheckGetComponent<UiModelLoadComponent>();
			int weaponIndex = j;
			if (uiModelLoadComponent != null)
			{
				ResetFormationWeaponFadeForReload(weaponIndex, model);
			}
			uiModelLoadComponent?.LoadModelByModelId(modelIds[j], waitMeshStreaming: false, () =>
			{
				if (UseFormation3DFade)
				{
					SyncWeaponVisibleWhenLoaded(weaponIndex);
				}
				else
				{
					ApplyPlanarReflectionRenderOffset(model);
				}
				CallBackCache();
			});
		}
		void CallBackCache()
		{
			finishCount++;
			if (finishCount >= WeaponCount)
			{
				loadFinishCallBack?.Invoke();
			}
		}
	}

	public bool HasWeapon()
	{
		return WeaponData != null;
	}

	public void SetWeaponTransformByIndex(int index, FTransform transform)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		if (index < 0 || index >= WeaponHandleList.Count)
		{
			Log.Instance.Error((ELogModule)73, (ELogAuthor)44, "设置武器偏移索引错误", new ReadOnlySpan<(string, object)>(("index", (object)index)));
			return;
		}
		UiModelActorComponent? uiModelActorComponent = WeaponHandleList[index].Model?.CheckGetComponent<UiModelActorComponent>();
		FHitResult val = new FHitResult();
		if (uiModelActorComponent != null)
		{
			USkeletalMeshComponent? mainMeshComponent = uiModelActorComponent.MainMeshComponent;
			if (mainMeshComponent != null)
			{
				((USceneComponent)mainMeshComponent).K2_SetRelativeTransform(ref transform, false, ref val, false);
			}
		}
	}

	public void SetDitherEffect(float ditherRate)
	{
		for (int i = 0; i < WeaponHandleList.Count; i++)
		{
			if (!FormationFades.TryGetValue(i, out Formation3DEffectFade value) || !value.IsFading)
			{
				(WeaponHandleList[i].Model?.CheckGetComponent<UiModelDataComponent>())?.SetDitherEffect(ditherRate);
			}
		}
	}

	public void OnModelPlanarReflectionRenderOffsetChange(bool enable, Nullable offset)
	{
		foreach (SkeletalObserverHandle weaponHandle in WeaponHandleList)
		{
			(weaponHandle.Model?.CheckGetComponent<UiModelDataComponent>())?.SetPlanarReflectionRenderOffset(enable, offset);
		}
	}

	private void ApplyPlanarReflectionRenderOffset(UiModelBase? weaponModel)
	{
		UiModelDataComponent modelDataComponent = ModelDataComponent;
		bool? flag = modelDataComponent?.GetPlanarReflectionRenderOffsetEnabled();
		if (modelDataComponent != null && flag.HasValue)
		{
			(weaponModel?.CheckGetComponent<UiModelDataComponent>())?.SetPlanarReflectionRenderOffset(flag.Value, modelDataComponent.GetPlanarReflectionRenderOffset());
		}
	}

	public int GetWeaponCount()
	{
		return WeaponCount;
	}

	public void OnAnsBegin(UiAnsContextBase ansContext)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		UiWeaponAnsContext uiWeaponAnsContext = ansContext as UiWeaponAnsContext;
		int index = uiWeaponAnsContext.Index;
		if (index >= 0 && index < WeaponStatesOnRole.Count)
		{
			WeaponStatesOnRole[index] = true;
			bool useFormation3DPreparation = UseFormation3DPreparation;
			if (!useFormation3DPreparation)
			{
				ShowWeaponByIndex(index, uiWeaponAnsContext.ShowMaterialController);
			}
			if (!FNameUtil.IsEmpty((Nullable)uiWeaponAnsContext.HangSocketName))
			{
				HangWeaponByIndex(index, uiWeaponAnsContext.HangSocketName);
			}
			if (uiWeaponAnsContext.Transform.HasValue)
			{
				SetWeaponTransformByIndex(index, uiWeaponAnsContext.Transform.Value);
			}
			if (useFormation3DPreparation)
			{
				ShowWeaponByIndex(index, uiWeaponAnsContext.ShowMaterialController);
			}
		}
	}

	public void OnAnsEnd(UiAnsContextBase ansContext)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		UiWeaponAnsContext uiWeaponAnsContext = ansContext as UiWeaponAnsContext;
		int index = uiWeaponAnsContext.Index;
		if (index >= 0 && index < WeaponStatesOnRole.Count)
		{
			WeaponStatesOnRole[index] = false;
			HideWeaponByIndex(index, uiWeaponAnsContext.HideEffect);
			if (!FNameUtil.IsEmpty((Nullable)uiWeaponAnsContext.HangSocketName))
			{
				HangWeaponByIndex(index, null);
			}
		}
	}
}
