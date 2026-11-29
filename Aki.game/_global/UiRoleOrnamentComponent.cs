using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class UiRoleOrnamentComponent : UiModelComponentBase, IUiModelVisible, IUiModelSetDitherEffect, IUiModelRenderingMaterialChange, IUiModelSetPlanarReflectionRenderOffset
{
	public bool FollowRoleVisibility;

	private UiRoleDataComponent? RoleDataComponent;

	private UiModelDataComponent? ModelDataComponent;

	private UiModelActorComponent? ActorComponent;

	private UiModelBuffComponent? BuffComponent;

	private readonly Dictionary<int, OrnamentModelContext> OrnamentContextMap = new Dictionary<int, OrnamentModelContext>();

	private readonly Dictionary<int, EOrnamentState> OrnamentStateMap = new Dictionary<int, EOrnamentState>();

	private readonly Dictionary<int, SkeletalObserverHandle> OrnamentHandleMap = new Dictionary<int, SkeletalObserverHandle>();

	private readonly Dictionary<int, HashSet<int>> OrnamentEffectHandleMap = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, long[]> OrnamentBuffMap = new Dictionary<int, long[]>();

	private readonly Dictionary<int, ActiveMaterialEntry> ActiveMaterialMap = new Dictionary<int, ActiveMaterialEntry>();

	private readonly Dictionary<int, Dictionary<int, int>> OrnamentMaterialIdMap = new Dictionary<int, Dictionary<int, int>>();

	private readonly Dictionary<int, Dictionary<int, bool>> OrnamentDisplayTagsMap = new Dictionary<int, Dictionary<int, bool>>();

	private readonly Dictionary<int, Dictionary<int, bool>> OrnamentHideTagsMap = new Dictionary<int, Dictionary<int, bool>>();

	private readonly Dictionary<int, int> TagListenerRefCount = new Dictionary<int, int>();

	private readonly Dictionary<int, int[]> OrnamentEquipTagsMap = new Dictionary<int, int[]>();

	private UiModelTagComponent? TagComponent;

	private bool DeferOrnamentAttachUntilRoleMeshReady;

	private OrnamentModelContext[]? PendingOrnamentContexts;

	private readonly Dictionary<int, Formation3DOrnamentPreparation> FormationPreparations = new Dictionary<int, Formation3DOrnamentPreparation>();

	private bool UseFormationPreparation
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

	protected override void OnInit()
	{
		RoleDataComponent = Owner.CheckGetComponent<UiRoleDataComponent>();
		ModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		BuffComponent = Owner.CheckGetComponent<UiRoleBuffComponent>();
		TagComponent = Owner.GetComponent<UiModelTagComponent>();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnBeforeRoleModelLoad);
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnRoleModelReady);
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelSetMorphTypeComplete, OnRoleModelReady);
	}

	protected override void OnEnd()
	{
		ClearFormation3DPreparation();
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnBeforeRoleModelLoad);
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnRoleModelReady);
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelSetMorphTypeComplete, OnRoleModelReady);
		DestroyAllOrnaments();
	}

	protected override void OnTick(float deltaTime)
	{
		if (!UseFormationPreparation)
		{
			ClearFormation3DPreparation();
			return;
		}
		bool flag = false;
		foreach (Formation3DOrnamentPreparation value in FormationPreparations.Values)
		{
			value.Tick(deltaTime);
			flag |= value.NeedsTick;
		}
		NeedTick = flag;
	}

	public void ClearFormation3DPreparation()
	{
		foreach (Formation3DOrnamentPreparation value in FormationPreparations.Values)
		{
			value.Dispose();
		}
		FormationPreparations.Clear();
		NeedTick = false;
	}

	public void SetPendingContexts(OrnamentModelContext[] contexts)
	{
		PendingOrnamentContexts = contexts;
	}

	public OrnamentModelContext[]? ConsumePendingContexts()
	{
		OrnamentModelContext[]? pendingOrnamentContexts = PendingOrnamentContexts;
		PendingOrnamentContexts = null;
		return pendingOrnamentContexts;
	}

	public bool HasPendingContexts()
	{
		return PendingOrnamentContexts != null;
	}

	public void RefreshModels(OrnamentModelContext[]? contexts = null, bool forceRefresh = false)
	{
		OrnamentModelContext[] array = ((contexts != null && contexts.Length != 0) ? contexts : UiModelUtil.GetSkinWearingOrnamentContexts(RoleDataComponent.RoleDataId, RoleDataComponent.RoleSkinId).ToArray());
		if (array == null || array.Length == 0)
		{
			DestroyAllOrnaments();
		}
		else
		{
			if (!forceRefresh && IsSameModelIds(array))
			{
				return;
			}
			SelectModelIds(array);
			ToIntArray(OrnamentHandleMap.Keys);
			bool flag = IsRoleModelLoaded();
			OrnamentContextMap.Clear();
			OrnamentModelContext[] array2 = array;
			int i;
			for (i = 0; i < array2.Length; i++)
			{
				OrnamentModelContext ornamentModelContext = array2[i];
				OrnamentContextMap[ornamentModelContext.ModelId] = ornamentModelContext;
			}
			RefreshEquipTags(array);
			List<int> list = new List<int>();
			HashSet<int> hashSet = new HashSet<int>();
			foreach (int key in OrnamentHandleMap.Keys)
			{
				if (!OrnamentContextMap.ContainsKey(key))
				{
					list.Add(key);
				}
				else
				{
					hashSet.Add(key);
				}
			}
			foreach (int item in list)
			{
				DestroyOrnamentByModelId(item);
			}
			foreach (KeyValuePair<int, OrnamentModelContext> item2 in OrnamentContextMap)
			{
				item2.Deconstruct(out i, out var value);
				int num = i;
				OrnamentModelContext ornamentModelContext2 = value;
				if (ornamentModelContext2.HideInUi)
				{
					if (flag)
					{
						AddOrnamentBuffs(num, ornamentModelContext2.OrnamentUiBuff.ToArray());
					}
					continue;
				}
				OrnamentStateMap[num] = EOrnamentState.Showing;
				if (hashSet.Contains(num))
				{
					continue;
				}
				if (!OrnamentHandleMap.TryGetValue(num, out SkeletalObserverHandle value2))
				{
					value2 = SkeletalObserverManager.NewSkeletalObserver(EUiModelUseWay.OrnamentOnRole);
					OrnamentHandleMap[num] = value2;
					if (UseFormationPreparation)
					{
						ApplyOrnamentVisible(num, visible: false);
					}
					RegisterOrnamentTagListeners(num);
					UiDecorationLoadComponent? uiDecorationLoadComponent = value2.Model.CheckGetComponent<UiDecorationLoadComponent>();
					uiDecorationLoadComponent.SetAttachActorComponent(ActorComponent);
					uiDecorationLoadComponent.SetAttachSkinId(RoleDataComponent.RoleSkinId);
					int capturedModelId = num;
					OrnamentModelContext capturedCtx = ornamentModelContext2;
					uiDecorationLoadComponent.LoadModelByModelId(capturedModelId, 0, waitMeshStreaming: false, () =>
					{
						if (OrnamentHandleMap.ContainsKey(capturedModelId))
						{
							ApplyPlanarReflectionRenderOffset(capturedModelId);
							if (IsRoleModelLoaded())
							{
								AttachOrnamentToRole(capturedModelId);
								SyncOrnamentVisible(capturedModelId);
								SpawnOrnamentEffects(capturedModelId);
								AddOrnamentBuffs(capturedModelId, capturedCtx.OrnamentUiBuff.ToArray());
							}
						}
					}, null, skipAttachOnLoadComplete: true);
				}
				else if (flag)
				{
					AttachOrnamentToRole(num);
					SyncOrnamentVisible(num);
					SpawnOrnamentEffects(num);
					AddOrnamentBuffs(num, ornamentModelContext2.OrnamentUiBuff.ToArray());
				}
			}
		}
	}

	public AActor? GetActorByModelId(int modelId)
	{
		if (OrnamentHandleMap.TryGetValue(modelId, out SkeletalObserverHandle value))
		{
			return value.Model?.CheckGetComponent<UiModelActorComponent>()?.Actor;
		}
		return null;
	}

	public void OnModelPlanarReflectionRenderOffsetChange(bool enable, Nullable offset)
	{
		foreach (int key in OrnamentHandleMap.Keys)
		{
			if (OrnamentHandleMap.TryGetValue(key, out SkeletalObserverHandle value))
			{
				(value.Model?.CheckGetComponent<UiModelDataComponent>())?.SetPlanarReflectionRenderOffset(enable, offset);
			}
		}
	}

	private void ApplyPlanarReflectionRenderOffset(int modelId)
	{
		UiModelDataComponent modelDataComponent = ModelDataComponent;
		bool? flag = modelDataComponent?.GetPlanarReflectionRenderOffsetEnabled();
		if (modelDataComponent != null && flag.HasValue && OrnamentHandleMap.TryGetValue(modelId, out SkeletalObserverHandle value))
		{
			(value.Model?.CheckGetComponent<UiModelDataComponent>())?.SetPlanarReflectionRenderOffset(flag.Value, modelDataComponent.GetPlanarReflectionRenderOffset());
		}
	}

	public void OnModelDitherEffectChange(float value)
	{
		foreach (var (key, skeletalObserverHandle2) in OrnamentHandleMap)
		{
			if (!UseFormationPreparation || !FormationPreparations.TryGetValue(key, out Formation3DOrnamentPreparation value2) || !value2.IsFading)
			{
				(skeletalObserverHandle2.Model?.CheckGetComponent<UiModelDataComponent>())?.SetDitherEffect(value);
			}
		}
	}

	public void OnRenderingMaterialAdd(int materialId, UObject data, bool isGroup, bool withAnimObject)
	{
		ActiveMaterialEntry activeMaterialEntry = new ActiveMaterialEntry();
		activeMaterialEntry.Data = data;
		activeMaterialEntry.IsGroup = isGroup;
		activeMaterialEntry.WithAnimObject = withAnimObject;
		ActiveMaterialMap.Add(materialId, activeMaterialEntry);
		foreach (KeyValuePair<int, SkeletalObserverHandle> item in OrnamentHandleMap)
		{
			AddMaterialToOrnament(item.Key, item.Value, materialId, data, isGroup, withAnimObject);
		}
	}

	public void OnRenderingMaterialRemove(int materialId, bool isGroup, bool withEnding)
	{
		ActiveMaterialMap.Remove(materialId);
		foreach (KeyValuePair<int, SkeletalObserverHandle> item in OrnamentHandleMap)
		{
			RemoveMaterialFromOrnament(item.Key, item.Value, materialId, isGroup, withEnding);
		}
	}

	public void OnModelVisibleChange(bool visible)
	{
		if (visible)
		{
			SyncAllOrnamentsVisible();
		}
		else
		{
			SetAllOrnamentsActualVisible(visible: false);
		}
	}

	private void SyncOrnamentVisible(int modelId)
	{
		bool flag = !FollowRoleVisibility || (ModelDataComponent?.GetVisible() ?? false);
		OrnamentStateMap.TryGetValue(modelId, out var value);
		bool flag2 = value == EOrnamentState.Showing;
		ApplyOrnamentVisible(modelId, (flag & flag2) && CheckOrnamentTagVisible(modelId));
	}

	private void SyncAllOrnamentsVisible()
	{
		foreach (int key in OrnamentHandleMap.Keys)
		{
			SyncOrnamentVisible(key);
		}
	}

	private void SetAllOrnamentsActualVisible(bool visible)
	{
		foreach (int key in OrnamentHandleMap.Keys)
		{
			ApplyOrnamentVisible(key, visible);
			if (visible)
			{
				AttachOrnamentToRole(key);
			}
		}
	}

	private void ApplyOrnamentVisible(int modelId, bool visible)
	{
		if (OrnamentHandleMap.TryGetValue(modelId, out SkeletalObserverHandle value))
		{
			UiModelDataComponent uiModelDataComponent = value.Model?.CheckGetComponent<UiModelDataComponent>();
			if (!TrySetOrnamentVisibleWithPreparation(modelId, value, visible) && uiModelDataComponent != null && visible != uiModelDataComponent.GetVisible())
			{
				uiModelDataComponent.SetVisible(visible);
			}
		}
	}

	private bool TrySetOrnamentVisibleWithPreparation(int modelId, SkeletalObserverHandle handle, bool visible)
	{
		if (!UseFormationPreparation || handle.Model == null)
		{
			return false;
		}
		if (!FormationPreparations.TryGetValue(modelId, out Formation3DOrnamentPreparation value) || value.IsDisposed)
		{
			if (value != null && value.IsDisposed && !visible)
			{
				return true;
			}
			value = new Formation3DOrnamentPreparation(handle.Model, () => UseFormationPreparation && OrnamentHandleMap.TryGetValue(modelId, out SkeletalObserverHandle value2) && value2 == handle, () =>
			{
				UiModelDataComponent? modelDataComponent = ModelDataComponent;
				return modelDataComponent != null && modelDataComponent.GetVisible() && IsRoleModelLoaded();
			}, () => ModelDataComponent?.GetDitherEffectValue() ?? 1f);
			FormationPreparations[modelId] = value;
		}
		value.SetVisible(visible);
		NeedTick |= value.NeedsTick;
		return true;
	}

	private bool IsSameModelIds(OrnamentModelContext[] ctxList)
	{
		if (ctxList.Length != OrnamentContextMap.Count)
		{
			return false;
		}
		foreach (OrnamentModelContext ornamentModelContext in ctxList)
		{
			if (!OrnamentContextMap.ContainsKey(ornamentModelContext.ModelId))
			{
				return false;
			}
		}
		return true;
	}

	private bool IsRoleModelLoaded()
	{
		return ModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete;
	}

	private void AttachOrnamentToRole(int modelId)
	{
		if (!DeferOrnamentAttachUntilRoleMeshReady && IsRoleModelLoaded() && OrnamentHandleMap.TryGetValue(modelId, out SkeletalObserverHandle value))
		{
			UiDecorationLoadComponent? uiDecorationLoadComponent = value.Model?.CheckGetComponent<UiDecorationLoadComponent>();
			uiDecorationLoadComponent?.SetAttachSkinId(RoleDataComponent.RoleSkinId);
			uiDecorationLoadComponent?.AttachToTarget();
			SyncActiveMaterialsToOrnament(modelId, value);
		}
	}

	private void AttachAllOrnamentToRole()
	{
		foreach (int key in OrnamentHandleMap.Keys)
		{
			AttachOrnamentToRole(key);
		}
	}

	private SDecorationConfig GetOrnamentConfig(int configId)
	{
		return DataTableUtil.GetDataTableRowFromName<SDecorationConfig>(EDataTable.DecorationConfig, configId.ToString());
	}

	private void DestroyOrnamentByModelId(int modelId)
	{
		if (FormationPreparations.Remove(modelId, out Formation3DOrnamentPreparation value))
		{
			value.Dispose();
		}
		OrnamentMaterialIdMap.Remove(modelId);
		RemoveOrnamentTagListeners(modelId);
		RemoveOrnamentBuffs(modelId);
		DestroyOrnamentEffects(modelId);
		if (OrnamentHandleMap.TryGetValue(modelId, out SkeletalObserverHandle value2))
		{
			SkeletalObserverManager.DestroySkeletalObserver(value2);
		}
		OrnamentHandleMap.Remove(modelId);
		OrnamentStateMap.Remove(modelId);
		OrnamentContextMap.Remove(modelId);
	}

	private void DestroyAllOrnaments()
	{
		ClearFormation3DPreparation();
		OrnamentMaterialIdMap.Clear();
		RemoveAllOrnamentTagListeners();
		RemoveAllEquipTags();
		RemoveAllOrnamentBuffs();
		DestroyAllOrnamentEffects();
		foreach (SkeletalObserverHandle value in OrnamentHandleMap.Values)
		{
			SkeletalObserverManager.DestroySkeletalObserver(value);
		}
		OrnamentHandleMap.Clear();
		OrnamentStateMap.Clear();
		OrnamentContextMap.Clear();
	}

	private void AddOrnamentBuffs(int modelId, long[] buffIds)
	{
		if (BuffComponent != null && buffIds != null && buffIds.Length != 0)
		{
			foreach (long buffId in buffIds)
			{
				BuffComponent.AddBuffByBuffId(buffId);
			}
			OrnamentBuffMap[modelId] = buffIds;
		}
	}

	private void RemoveOrnamentBuffs(int modelId)
	{
		if (OrnamentBuffMap.TryGetValue(modelId, out long[] value) && BuffComponent != null)
		{
			long[] array = value;
			foreach (long buffId in array)
			{
				BuffComponent.RemoveBuffByBuffId(buffId);
			}
			OrnamentBuffMap.Remove(modelId);
		}
	}

	private void RemoveAllOrnamentBuffs()
	{
		if (BuffComponent == null)
		{
			OrnamentBuffMap.Clear();
			return;
		}
		foreach (long[] value in OrnamentBuffMap.Values)
		{
			foreach (long buffId in value)
			{
				BuffComponent.RemoveBuffByBuffId(buffId);
			}
		}
		OrnamentBuffMap.Clear();
	}

	private void SpawnOrnamentEffects(int modelId)
	{
		if (OrnamentEffectHandleMap.TryGetValue(modelId, out HashSet<int> value) && value.Count > 0)
		{
			return;
		}
		SDecorationConfig ornamentConfig = GetOrnamentConfig(modelId);
		if ((ornamentConfig.Effects.Num() <= 0 && ornamentConfig.UIEffects.Num() <= 0) || !OrnamentHandleMap.TryGetValue(modelId, out SkeletalObserverHandle value2))
		{
			return;
		}
		USkeletalMeshComponent val = value2.Model?.CheckGetComponent<UiModelActorComponent>()?.MainMeshComponent;
		if (val == null)
		{
			return;
		}
		UiModelEffectComponent uiModelEffectComponent = value2.Model?.CheckGetComponent<UiModelEffectComponent>();
		if (uiModelEffectComponent != null)
		{
			if (value == null)
			{
				value = new HashSet<int>();
				OrnamentEffectHandleMap[modelId] = value;
			}
			SpawnEffectsFromConfig(modelId, ornamentConfig.Effects, val, uiModelEffectComponent, value, "Effects");
			SpawnEffectsFromConfig(modelId, ornamentConfig.UIEffects, val, uiModelEffectComponent, value, "UIEffects");
			if (value2.Model?.CheckGetComponent<UiModelDataComponent>()?.GetVisible() != true)
			{
				uiModelEffectComponent.OnModelVisibleChange(visible: false);
			}
		}
	}

	private void SpawnEffectsFromConfig(int modelId, TArray<SDecorationConfig_Effect> effects, USkeletalMeshComponent meshComp, UiModelEffectComponent effectComp, HashSet<int> effectHandleList, string effectSource)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < effects.Num(); i++)
		{
			SDecorationConfig_Effect sDecorationConfig_Effect = effects.Get(i);
			UiModelEffectPlayContext context = new UiModelEffectPlayContext
			{
				EffectPath = ((FSoftObjectPtr)sDecorationConfig_Effect.EffectData).ToAssetPathName(),
				AttachTargetComponent = (USceneComponent?)(object)meshComp,
				Transform = MathUtils.Instance.DefaultTransformDouble,
				SocketName = (FNameUtil.GetDynamicFName(sDecorationConfig_Effect.EffectSocketName) ?? FName.NAME_None),
				IsForceShow = false
			};
			int item = effectComp.PlayEffectByContext(context);
			effectHandleList.Add(item);
		}
	}

	private void DestroyOrnamentEffects(int modelId)
	{
		if (!OrnamentEffectHandleMap.TryGetValue(modelId, out HashSet<int> value) || !OrnamentHandleMap.TryGetValue(modelId, out SkeletalObserverHandle value2))
		{
			return;
		}
		UiModelEffectComponent uiModelEffectComponent = value2.Model?.CheckGetComponent<UiModelEffectComponent>();
		if (uiModelEffectComponent == null)
		{
			return;
		}
		foreach (int item in value)
		{
			uiModelEffectComponent.StopEffect(item);
		}
		value.Clear();
	}

	private void DestroyAllOrnamentEffects()
	{
		foreach (int item in new List<int>(OrnamentEffectHandleMap.Keys))
		{
			DestroyOrnamentEffects(item);
		}
		OrnamentEffectHandleMap.Clear();
	}

	private void OnBeforeRoleModelLoad()
	{
		ClearFormation3DPreparation();
		DeferOrnamentAttachUntilRoleMeshReady = true;
		SetAllOrnamentsActualVisible(visible: false);
		DestroyAllOrnamentEffects();
		RemoveAllOrnamentBuffs();
		OrnamentModelContext[] pendingOrnamentContexts = PendingOrnamentContexts;
		PendingOrnamentContexts = null;
		RefreshModels(pendingOrnamentContexts);
	}

	private void OnRoleModelReady()
	{
		DeferOrnamentAttachUntilRoleMeshReady = false;
		AttachAllOrnamentToRole();
		SyncAllOrnamentsVisible();
		foreach (var (num2, ornamentModelContext2) in OrnamentContextMap)
		{
			if (ornamentModelContext2.HideInUi)
			{
				AddOrnamentBuffs(num2, ornamentModelContext2.OrnamentUiBuff.ToArray());
			}
			else if (OrnamentHandleMap.ContainsKey(num2))
			{
				SpawnOrnamentEffects(num2);
				AddOrnamentBuffs(num2, ornamentModelContext2.OrnamentUiBuff.ToArray());
			}
		}
	}

	private void SyncActiveMaterialsToOrnament(int modelId, SkeletalObserverHandle handle)
	{
		foreach (KeyValuePair<int, ActiveMaterialEntry> item in ActiveMaterialMap)
		{
			ActiveMaterialEntry value = item.Value;
			AddMaterialToOrnament(modelId, handle, item.Key, value.Data, value.IsGroup, value.WithAnimObject);
		}
	}

	private void AddMaterialToOrnament(int modelId, SkeletalObserverHandle handle, int materialId, UObject data, bool isGroup, bool withAnimObject)
	{
		if (UseFormationPreparation && ((!isGroup && data is PD_CharacterControllerData_C && ((UnrealUObject)data).GetPathName() == EffectUtil.GetEffectPath("ChangeRoleMaterialController")) || (OrnamentMaterialIdMap.TryGetValue(modelId, out Dictionary<int, int> value) && value.ContainsKey(materialId))))
		{
			return;
		}
		UiModelActorComponent uiModelActorComponent = handle.Model?.CheckGetComponent<UiModelActorComponent>();
		CharRenderingComponent charRenderingComponent = uiModelActorComponent?.CharRenderingComponent;
		if (charRenderingComponent != null)
		{
			int value2;
			if (withAnimObject)
			{
				value2 = (int)charRenderingComponent.AddMaterialControllerDataWithAnimObject(data, uiModelActorComponent.MainMeshComponent);
			}
			else
			{
				value2 = (isGroup ? charRenderingComponent.AddMaterialControllerDataGroup(data) : charRenderingComponent.AddMaterialControllerData(data));
			}
			if (!OrnamentMaterialIdMap.TryGetValue(modelId, out Dictionary<int, int> value3))
			{
				value3 = new Dictionary<int, int>();
				OrnamentMaterialIdMap[modelId] = value3;
			}
			value3[materialId] = value2;
		}
	}

	private void RemoveMaterialFromOrnament(int modelId, SkeletalObserverHandle handle, int materialId, bool isGroup, bool withEnding)
	{
		if (!OrnamentMaterialIdMap.TryGetValue(modelId, out Dictionary<int, int> value) || !value.TryGetValue(materialId, out var value2))
		{
			return;
		}
		value.Remove(materialId);
		CharRenderingComponent charRenderingComponent = (handle.Model?.CheckGetComponent<UiModelActorComponent>())?.CharRenderingComponent;
		if (charRenderingComponent == null)
		{
			return;
		}
		if (withEnding)
		{
			if (isGroup)
			{
				charRenderingComponent.RemoveMaterialControllerDataGroupWithEnding(value2);
			}
			else
			{
				charRenderingComponent.RemoveMaterialControllerDataWithEnding(value2);
			}
		}
		else if (isGroup)
		{
			charRenderingComponent.RemoveMaterialControllerDataGroup(value2);
		}
		else
		{
			charRenderingComponent.RemoveMaterialControllerData(value2);
		}
	}

	private void OnOrnamentTagChanged(int tagId, bool tagExist, params object[] _)
	{
		foreach (Dictionary<int, bool> value in OrnamentDisplayTagsMap.Values)
		{
			if (value.ContainsKey(tagId))
			{
				value[tagId] = tagExist;
			}
		}
		foreach (Dictionary<int, bool> value2 in OrnamentHideTagsMap.Values)
		{
			if (value2.ContainsKey(tagId))
			{
				value2[tagId] = tagExist;
			}
		}
		SyncAllOrnamentsVisible();
	}

	private void RegisterOrnamentTagListeners(int modelId)
	{
		if (TagComponent != null)
		{
			SDecorationConfig ornamentConfig = GetOrnamentConfig(modelId);
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			Dictionary<int, bool> dictionary2 = new Dictionary<int, bool>();
			AddTagsFromContainer(dictionary, ornamentConfig.UIDisplayTags);
			AddTagsFromContainer(dictionary2, ornamentConfig.UIHideTags);
			OrnamentDisplayTagsMap[modelId] = dictionary;
			OrnamentHideTagsMap[modelId] = dictionary2;
		}
	}

	private void AddTagsFromContainer(Dictionary<int, bool> map, FGameplayTagContainer container)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (TagComponent == null)
		{
			return;
		}
		TArray<FGameplayTag> gameplayTags = container.GameplayTags;
		for (int i = 0; i < gameplayTags.Num(); i++)
		{
			int num = GameplayTagExtensions.TagId(gameplayTags.Get(i));
			if (num != 0 && !map.ContainsKey(num))
			{
				map[num] = TagComponent.ContainsTagById(num);
				TagListenerRefCount.TryGetValue(num, out var value);
				if (value == 0)
				{
					TagComponent.AddTagListener(num, OnOrnamentTagChanged);
				}
				TagListenerRefCount[num] = value + 1;
			}
		}
	}

	private void RemoveOrnamentTagListeners(int modelId)
	{
		if (OrnamentDisplayTagsMap.TryGetValue(modelId, out Dictionary<int, bool> value))
		{
			RemoveTagListenersFromMap(value);
			OrnamentDisplayTagsMap.Remove(modelId);
		}
		if (OrnamentHideTagsMap.TryGetValue(modelId, out Dictionary<int, bool> value2))
		{
			RemoveTagListenersFromMap(value2);
			OrnamentHideTagsMap.Remove(modelId);
		}
	}

	private void RemoveTagListenersFromMap(Dictionary<int, bool> map)
	{
		if (TagComponent == null)
		{
			return;
		}
		foreach (int key in map.Keys)
		{
			TagListenerRefCount.TryGetValue(key, out var value);
			if (value <= 1)
			{
				TagComponent.RemoveTagListener(key, OnOrnamentTagChanged);
				TagListenerRefCount.Remove(key);
			}
			else
			{
				TagListenerRefCount[key] = value - 1;
			}
		}
		map.Clear();
	}

	private void RemoveAllOrnamentTagListeners()
	{
		if (TagComponent != null)
		{
			foreach (int key in TagListenerRefCount.Keys)
			{
				TagComponent.RemoveTagListener(key, OnOrnamentTagChanged);
			}
		}
		TagListenerRefCount.Clear();
		OrnamentDisplayTagsMap.Clear();
		OrnamentHideTagsMap.Clear();
	}

	private bool CheckOrnamentTagVisible(int modelId)
	{
		OrnamentDisplayTagsMap.TryGetValue(modelId, out Dictionary<int, bool> value);
		OrnamentHideTagsMap.TryGetValue(modelId, out Dictionary<int, bool> value2);
		if (CheckHasTagInMap(value, defaultValue: true))
		{
			return !CheckHasTagInMap(value2, defaultValue: false);
		}
		return false;
	}

	private static bool CheckHasTagInMap(Dictionary<int, bool>? map, bool defaultValue)
	{
		if (map == null || map.Count == 0)
		{
			return defaultValue;
		}
		foreach (bool value in map.Values)
		{
			if (value)
			{
				return true;
			}
		}
		return false;
	}

	private static int[] SelectModelIds(OrnamentModelContext[] contexts)
	{
		int[] array = new int[contexts.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = contexts[i].ModelId;
		}
		return array;
	}

	private static int[] ToIntArray(ICollection<int> source)
	{
		int[] array = new int[source.Count];
		source.CopyTo(array, 0);
		return array;
	}

	private static string[] ToTagNames(ICollection<int> tagIds)
	{
		string[] array = new string[tagIds.Count];
		int num = 0;
		foreach (int tagId in tagIds)
		{
			array[num++] = GameplayTagUtils.GetNameByTagId(tagId);
		}
		return array;
	}

	private void RefreshEquipTags(OrnamentModelContext[] ctxList)
	{
		if (TagComponent == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		OrnamentModelContext[] array = ctxList;
		foreach (OrnamentModelContext ornamentModelContext in array)
		{
			hashSet.Add(ornamentModelContext.ModelId);
		}
		int[] array2 = ToIntArray(OrnamentEquipTagsMap.Keys);
		foreach (int num in array2)
		{
			if (!hashSet.Contains(num))
			{
				RemoveEquipTags(num);
			}
		}
		array = ctxList;
		foreach (OrnamentModelContext ornamentModelContext2 in array)
		{
			AddEquipTags(ornamentModelContext2.ModelId, ornamentModelContext2.EquipTags);
		}
	}

	private void AddEquipTags(int modelId, List<string> tagNames)
	{
		if (TagComponent == null || OrnamentEquipTagsMap.ContainsKey(modelId))
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (string tagName in tagNames)
		{
			int tagIdByName = GameplayTagUtils.GetTagIdByName(tagName);
			if (!GameplayTagUtils.GetGameplayTagById(tagIdByName).HasValue)
			{
				Log.Instance.Error((ELogModule)36, (ELogAuthor)98, "OrnamentComp EquipTag不存在", new ReadOnlySpan<(string, object)>(("tagName", (object)tagName)));
				continue;
			}
			TagComponent.AddTagById(tagIdByName);
			list.Add(tagIdByName);
		}
		if (list.Count > 0)
		{
			OrnamentEquipTagsMap[modelId] = list.ToArray();
		}
	}

	private void RemoveEquipTags(int modelId)
	{
		if (!OrnamentEquipTagsMap.TryGetValue(modelId, out int[] value) || TagComponent == null)
		{
			OrnamentEquipTagsMap.Remove(modelId);
			return;
		}
		int[] array = value;
		foreach (int tagId in array)
		{
			TagComponent.ReduceTagById(tagId);
		}
		OrnamentEquipTagsMap.Remove(modelId);
	}

	private void RemoveAllEquipTags()
	{
		if (TagComponent != null)
		{
			foreach (KeyValuePair<int, int[]> item in OrnamentEquipTagsMap)
			{
				item.Deconstruct(out var i, out var value);
				value = value;
				for (i = 0; i < value.Length; i++)
				{
					int tagId = value[i];
					TagComponent.ReduceTagById(tagId);
				}
			}
		}
		OrnamentEquipTagsMap.Clear();
	}
}
