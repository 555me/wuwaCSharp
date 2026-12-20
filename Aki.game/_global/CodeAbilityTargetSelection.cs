using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Effect;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class CodeAbilityTargetSelection(CharacterSpecialSkillComponent specialSkillComponent, string abilityName) : CodeAbilityBase(specialSkillComponent, abilityName)
{
	public const string PAYLOAD_KEY_CONFIG_ROW_NAME = "ConfigRowName";

	private const string CONFIG_PATH = "/Game/Aki/Data/Fight/DT_TargetSelectionConfig.DT_TargetSelectionConfig";

	private const string GROUND_EFFECT_REASON = "[CodeAbilityTargetSelection]GroundEffect";

	public const string BLACKBOARD_KEY_TARGET_ENTITY_ID = "TargetEntityId";

	public const string BLACKBOARD_KEY_TARGET_LOCATION = "TargetLocation";

	private string ConfigRowName = "";

	private STargetSelectionConfig? Config;

	private bool NeedEnemySelection;

	private bool NeedGroundSelection;

	private TargetSelectionEnemySelector? EnemySelector;

	private TargetSelectionGroundSelector? GroundSelector;

	private WeakReference<AActor>? SelectedTargetActor;

	private EntityHandle? SelectedEntityHandle;

	private FVectorDouble SelectedLocation = new FVectorDouble(0.0, 0.0, 0.0);

	private bool HasEnemyResult;

	private FVectorDouble GroundLocation = new FVectorDouble(0.0, 0.0, 0.0);

	private bool HasGroundResult;

	private float GapTimeCounter;

	private bool HasDoneFirstSelect;

	private string? GroundEffectPath;

	private int GroundEffectHandle;

	private FTransformDouble TmpEffectTransform = new FTransformDouble();

	private List<long> TargetBuffIds = new List<long>();

	private WeakReference<AActor>? BuffAppliedActor;

	private bool WaitingConfig;

	private LoadAsyncPromise<UDataTable>? ConfigLoadPromise;

	private bool IsAddSelfTag;

	protected override bool OnInit(FKuroCodeFunctionPayload payload)
	{
		string text = default;
		if (!payload.StringValues.TryGetValue("ConfigRowName", ref text) || string.IsNullOrEmpty(text))
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)18, "[CodeAbilityTargetSelection] BeginCodeAbility payload 缺少String参数", new ReadOnlySpan<(string, object)>(("Key", (object)"ConfigRowName")));
			return false;
		}
		ConfigRowName = text;
		return true;
	}

	protected override bool OnBegin()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		ClearBlackboard();
		UDataTable loadedAsset = ResourceSystem.Instance.GetLoadedAsset<UDataTable>("/Game/Aki/Data/Fight/DT_TargetSelectionConfig.DT_TargetSelectionConfig");
		if (loadedAsset != null)
		{
			STargetSelectionConfig sTargetSelectionConfig = TryGetConfig(loadedAsset);
			if ((UnrealScriptStructProxy)(object)sTargetSelectionConfig == (UnrealScriptStructProxy)null)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)18, "[CodeAbilityTargetSelection]目标选择配置行不存在, 请配置 DT_TargetSelectionConfig", new ReadOnlySpan<(string, object)>(("ConfigRowName", (object)ConfigRowName)));
				return false;
			}
			InitRuntimeFromConfig(sTargetSelectionConfig);
			return true;
		}
		WaitingConfig = true;
		ConfigLoadPromise = new LoadAsyncPromise<UDataTable>("/Game/Aki/Data/Fight/DT_TargetSelectionConfig.DT_TargetSelectionConfig", (EResourceLoadPriority)100);
		Log.Instance.Info((ELogModule)35, (ELogAuthor)18, "[CodeAbilityTargetSelection] LXH111 DT开始异步加载", new ReadOnlySpan<(string, object)>(("ConfigRowName", (object)ConfigRowName)));
		UniTaskExtensions.ContinueWith<UDataTable>(ConfigLoadPromise.Promise, (Action<UDataTable>)((UDataTable table) =>
		{
			OnConfigReady(table);
		}));
		return true;
	}

	private void OnConfigReady(UDataTable? table)
	{
		Log.Instance.Info((ELogModule)35, (ELogAuthor)18, "[CodeAbilityTargetSelection] LXH111 DT加载完成", new ReadOnlySpan<(string, object)>(("ConfigRowName", (object)ConfigRowName)));
		if (!IsEnded && WaitingConfig)
		{
			WaitingConfig = false;
			ConfigLoadPromise = null;
			STargetSelectionConfig sTargetSelectionConfig = ((table != null) ? TryGetConfig(table) : null);
			if ((UnrealScriptStructProxy)(object)sTargetSelectionConfig == (UnrealScriptStructProxy)null)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)18, "[CodeAbilityTargetSelection]目标选择配置行不存在或配置表加载失败, 请配置 DT_TargetSelectionConfig", new ReadOnlySpan<(string, object)>(("ConfigRowName", (object)ConfigRowName)));
				End("ConfigLoadFailed");
			}
			else
			{
				InitRuntimeFromConfig(sTargetSelectionConfig);
			}
		}
	}

	private STargetSelectionConfig? TryGetConfig(UDataTable table)
	{
		return DataTableUtil.GetDataTableRow<STargetSelectionConfig>(table, ConfigRowName);
	}

	private void InitRuntimeFromConfig(STargetSelectionConfig config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		ETargetSelectionMode eTargetSelectionMode = TEnumAsByte<ETargetSelectionMode>.op_Implicit(config.SelectionMode);
		NeedEnemySelection = eTargetSelectionMode == ETargetSelectionMode.EnemyOnly || eTargetSelectionMode == ETargetSelectionMode.EnemyThenGround;
		NeedGroundSelection = eTargetSelectionMode == ETargetSelectionMode.GroundOnly || eTargetSelectionMode == ETargetSelectionMode.EnemyThenGround;
		if (NeedEnemySelection)
		{
			EnemySelector = new TargetSelectionEnemySelector(GetOwnerEntity());
		}
		if (NeedGroundSelection)
		{
			GroundSelector = new TargetSelectionGroundSelector(GetOwnerEntity());
		}
		string text = ((NeedGroundSelection || NeedEnemySelection) ? ((FSoftObjectPtr)config.GroundEffect).ToAssetPathName() : null);
		GroundEffectPath = ((!string.IsNullOrEmpty(text) && text != "None") ? text : null);
		if (NeedEnemySelection)
		{
			TArray<long> targetBuff = config.TargetBuff;
			for (int i = 0; i < targetBuff.Num(); i++)
			{
				TargetBuffIds.Add(targetBuff.Get(i));
			}
		}
	}

	protected override void OnTick(float delta)
	{
		if (WaitingConfig || IsEnded || (UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return;
		}
		if (!((ObjectBase)GetOwnerEntity()).Valid)
		{
			End("OwnerEntityInvalid");
			return;
		}
		if (NeedEnemySelection && EnemySelector != null)
		{
			GapTimeCounter += delta;
			if (!HasDoneFirstSelect || GapTimeCounter >= Config.GapTime * (float)TimeUtil.Instance.InverseMillisecond)
			{
				HasDoneFirstSelect = true;
				GapTimeCounter = 0f;
				FullReselect();
			}
			else if (HasEnemyResult && EnemySelector.ValidateSelectedTarget(Config, GetWeakActor(SelectedTargetActor), SelectedEntityHandle, ref SelectedLocation) != null)
			{
				GapTimeCounter = 0f;
				FullReselect();
			}
		}
		if (NeedGroundSelection && GroundSelector != null && !HasEnemyResult)
		{
			bool hasGroundResult = GroundSelector.SelectGroundLocation(Config, ref GroundLocation);
			HasGroundResult = hasGroundResult;
		}
		else if (HasGroundResult && HasEnemyResult)
		{
			HasGroundResult = false;
		}
		UpdateGroundEffect();
		UpdateBlackboard();
	}

	private void UpdateBlackboard()
	{
		int id = ((ObjectBase)GetOwnerEntity()).Id;
		BlackboardController instance = BlackboardController.Instance;
		if (HasEnemyResult)
		{
			int num = SelectedEntityHandle?.Id ?? 0;
			if (num > 0)
			{
				instance.SetIntValueByEntity(id, "TargetEntityId", num);
			}
			else
			{
				instance.RemoveValueByEntity(id, "TargetEntityId");
			}
			instance.SetVectorValueByEntity(id, "TargetLocation", SelectedLocation.X, SelectedLocation.Y, SelectedLocation.Z);
			AddOrRemoveSelfTag(isAdd: true);
		}
		else if (HasGroundResult)
		{
			instance.RemoveValueByEntity(id, "TargetEntityId");
			float num2 = GetOwnerEntity().GetComponent<BaseActorComponent>()?.ScaledHalfHeight ?? 0f;
			instance.SetVectorValueByEntity(id, "TargetLocation", GroundLocation.X, GroundLocation.Y, GroundLocation.Z + (double)num2);
			AddOrRemoveSelfTag(isAdd: false);
		}
		else
		{
			ClearBlackboard();
		}
	}

	private void ClearBlackboard()
	{
		int id = ((ObjectBase)GetOwnerEntity()).Id;
		BlackboardController instance = BlackboardController.Instance;
		instance.RemoveValueByEntity(id, "TargetEntityId");
		instance.RemoveValueByEntity(id, "TargetLocation");
		AddOrRemoveSelfTag(isAdd: false);
	}

	protected override void OnEnd(string reason)
	{
		if (WaitingConfig)
		{
			ConfigLoadPromise?.CancelAsyncLoad();
			WaitingConfig = false;
		}
		ConfigLoadPromise = null;
		AddOrRemoveSelfTag(isAdd: false);
		EnemySelector?.Clear();
		EnemySelector = null;
		GroundSelector?.Clear();
		GroundSelector = null;
		StopGroundEffect("End");
		RemoveTargetBuff("End");
		SelectedTargetActor = null;
		SelectedEntityHandle = null;
		HasEnemyResult = false;
		HasGroundResult = false;
	}

	protected override void OnDisable(string reason)
	{
		StopGroundEffect("Disable." + reason);
		RemoveTargetBuff("Disable." + reason);
		ClearBlackboard();
		SelectedTargetActor = null;
		SelectedEntityHandle = null;
		HasEnemyResult = false;
		HasGroundResult = false;
		HasDoneFirstSelect = false;
		GapTimeCounter = 0f;
	}

	private void UpdateGroundEffect()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		if (GroundEffectPath == null)
		{
			return;
		}
		Nullable val = null;
		if (HasEnemyResult)
		{
			EntityHandle? selectedEntityHandle = SelectedEntityHandle;
			if (selectedEntityHandle != null)
			{
				WorldEntity? entity = selectedEntityHandle.Entity;
				if ((int)((entity == null) ? ((Nullable)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.GetEntityType()).GetValueOrDefault() == 5)
				{
					val = SelectedLocation;
					goto IL_0094;
				}
			}
		}
		if (HasGroundResult && !HasEnemyResult)
		{
			val = GroundLocation;
		}
		goto IL_0094;
		IL_0094:
		if (val.HasValue)
		{
			FVectorDouble value = val.Value;
			if (GroundEffectHandle == 0)
			{
				TmpEffectTransform.SetLocation(ref value);
				GroundEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(TmpEffectTransform), GroundEffectPath, "[CodeAbilityTargetSelection]GroundEffect");
				return;
			}
			AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(GroundEffectHandle);
			if (sureEffectActor != null && ((UnrealObject)sureEffectActor).IsValid())
			{
				sureEffectActor.D_K2_SetActorLocation(value, false, ref WorldGlobal.SweepHitResult, false);
			}
			else
			{
				GroundEffectHandle = 0;
			}
		}
		else
		{
			StopGroundEffect("NoGroundResult");
		}
	}

	private void StopGroundEffect(string reason)
	{
		if (GroundEffectHandle != 0)
		{
			EffectSystem.Instance.StopEffectById(GroundEffectHandle, "[CodeAbilityTargetSelection]GroundEffect." + reason, immediately: false);
			GroundEffectHandle = 0;
		}
	}

	private void ApplyTargetBuffTo(AActor targetActor)
	{
		if (TargetBuffIds.Count == 0 || targetActor == null || !((UnrealObject)targetActor).IsValid())
		{
			return;
		}
		WorldEntity? worldEntity = ActorUtils.GetEntityByActor(targetActor, showLog: false)?.Entity;
		CharacterBuffComponent characterBuffComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterBuffComponent>() : null);
		if (characterBuffComponent == null)
		{
			return;
		}
		long instigatorId = GetOwnerEntity().GetComponent<CharacterBuffComponent>()?.CreatureDataId ?? 0;
		long? sourceSkillCombatMessageId = GetSourceSkillCombatMessageId();
		foreach (long targetBuffId in TargetBuffIds)
		{
			characterBuffComponent.AddBuff(targetBuffId, new AddBuffParam
			{
				InstigatorId = instigatorId,
				Reason = "[CodeAbilityTargetSelection]GroundEffect.锁定目标施加TargetBuff",
				PreMessageId = sourceSkillCombatMessageId
			});
		}
		BuffAppliedActor = new WeakReference<AActor>(targetActor);
	}

	private void RemoveTargetBuff(string reason)
	{
		if (TargetBuffIds.Count == 0 || BuffAppliedActor == null)
		{
			return;
		}
		AActor weakActor = GetWeakActor(BuffAppliedActor);
		BuffAppliedActor = null;
		if (weakActor == null || !((UnrealObject)weakActor).IsValid())
		{
			return;
		}
		WorldEntity? worldEntity = ActorUtils.GetEntityByActor(weakActor, showLog: false)?.Entity;
		CharacterBuffComponent characterBuffComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterBuffComponent>() : null);
		if (characterBuffComponent == null)
		{
			return;
		}
		long? sourceSkillCombatMessageId = GetSourceSkillCombatMessageId();
		try
		{
			foreach (long targetBuffId in TargetBuffIds)
			{
				characterBuffComponent.RemoveBuff(targetBuffId, -1, "[CodeAbilityTargetSelection]GroundEffect." + reason, sourceSkillCombatMessageId);
			}
		}
		catch (Exception ex)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)18, "[CodeAbilityTargetSelection] 移除TargetBuff异常", new ReadOnlySpan<(string, object)>(("error", (object)ex.ToString())));
		}
	}

	private long? GetSourceSkillCombatMessageId()
	{
		if (!bEndWithSourceSkill)
		{
			return null;
		}
		return GetSkillComp()?.GetSkill(SourceSkillId)?.CombatMessageId;
	}

	private void FullReselect()
	{
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null || EnemySelector == null)
		{
			return;
		}
		AActor weakActor = GetWeakActor(SelectedTargetActor);
		AActor val = EnemySelector.SelectBestEnemy(Config);
		if (val == null)
		{
			_ = HasEnemyResult;
			RemoveTargetBuff("LostTarget");
			SelectedTargetActor = null;
			SelectedEntityHandle = null;
			HasEnemyResult = false;
			return;
		}
		EntityHandle entityByActor = ActorUtils.GetEntityByActor(val, showLog: false);
		SelectedTargetActor = new WeakReference<AActor>(val);
		SelectedEntityHandle = entityByActor;
		HasEnemyResult = true;
		if (EnemySelector.ValidateSelectedTarget(Config, val, entityByActor, ref SelectedLocation) != null)
		{
			RemoveTargetBuff("ImmediateInvalid");
			SelectedTargetActor = null;
			SelectedEntityHandle = null;
			HasEnemyResult = false;
		}
		else if (weakActor != val)
		{
			RemoveTargetBuff("SwitchTarget");
			ApplyTargetBuffTo(val);
		}
	}

	private static AActor? GetWeakActor(WeakReference<AActor>? weakActor)
	{
		if (weakActor == null)
		{
			return null;
		}
		if (!weakActor.TryGetTarget(out AActor target))
		{
			return null;
		}
		return target;
	}

	private void AddOrRemoveSelfTag(bool isAdd)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (isAdd != IsAddSelfTag)
		{
			IsAddSelfTag = isAdd;
			if (!((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null) && !(Config.SelfAddTag.TagName == FName.NAME_None))
			{
				((EntityComponent)SpecialSkillComponent).Entity.GetComponent<BaseTagComponent>()?.TagContainer.UpdateExactTag(ETagChannel.Common, GameplayTagExtensions.TagId(Config.SelfAddTag), isAdd ? 1 : (-1));
			}
		}
	}
}
