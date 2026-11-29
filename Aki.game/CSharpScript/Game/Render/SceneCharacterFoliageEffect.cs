using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Core.Fight;
using AkiClient.Game.Aki.UI.Manager;
using UnrealEngine;
using UnrealEngine.Extension;

namespace CSharpScript.Game.Render;

public class SceneCharacterFoliageEffect : IStaticVariableResetter
{
	private const string NDCAssetPathDefault = "/Game/Aki/Effect/NiagaraDataChannel/NDCAsset/Scene/NDC_Leaves.NDC_Leaves";

	private const string NDCAssetPathSeqFrame = "/Game/Aki/Effect/NiagaraDataChannel/NDCAsset/Scene/NDC_Leaves_SF.NDC_Leaves_SF";

	private const string ConfigPath = "/Game/Aki/Data/Effect/DT_FoliageNDCEffect.DT_FoliageNDCEffect";

	private const string MPCPath = "/Game/Aki/Render/Shaders/Scene/Interaction/MPC_NDCParameter.MPC_NDCParameter";

	private const double WEAPON_SPAWN_PARAM = 300.0;

	private const double PLAYER_SPAWN_PARAM = 100.0;

	private const double PLAYER_MOTORCYCLE_SPAWN_PARAM = 100.0;

	private const double PLAYER_MECH_SPRINT_MOVE_TYPE_PARAM = 2.0;

	private const double PLAYER_MECH_SPRINT_SPAWN_OFFSET_SCALE = 1.5;

	private const double PLAYER_MECH_FLY_EFFECT_SPEED_SCALE = 1.5;

	private const double PLAYER_MECH_SPRINT_EFFECT_SPEED_SCALE = 2.0;

	private const double PLAYER_MECH_FLY_SPAWN_HEIGHT_OFFSET = 50.0;

	private const double PLAYER_MECH_FLY_SPAWN_HORIZONTAL_EXTENT = 75.0;

	private const double PLAYER_MECH_SPRINT_SPAWN_HORIZONTAL_EXTENT = 150.0;

	private const double PLAYER_MECH_FLY_SPAWN_HEIGHT_RANGE = 50.0;

	private const double PLAYER_MECH_SPRINT_SPAWN_HEIGHT_RANGE = 100.0;

	private const int MAX_SPAWN_TYPE_COUNT = 4;

	private const double PLAYER_PERCENT_SCALE = 10.0;

	public TsBaseCharacter? Owner;

	public CharacterActorComponent? ActorComponent;

	public bool IsReady;

	protected int Timer;

	protected double WeaponSpeed;

	public Nullable WeaponVelocity;

	public Nullable PlayerVelocity;

	protected double PlayerSpeed;

	protected double WeaponSpawn;

	protected double PlayerSpawn;

	protected double PlayerMoveTypeParam = 0.1;

	protected Nullable PlayerMotorcycleSpawnOffset;

	protected bool OnMotorcycle;

	protected bool IsMechFlying;

	protected bool IsMechSprintFlying;

	protected Nullable WeaponPosition;

	protected int DefaultSpawnCount;

	protected int SeqFrameSpawnCount;

	protected Nullable PreWeaponPosition;

	protected Nullable PrePlayerPosition;

	protected UNiagaraDataChannelAsset? NDCAssetDefault;

	protected UNiagaraDataChannelAsset? NDCAssetSeqFrame;

	protected UMaterialParameterCollection? MPCAsset;

	protected Dictionary<string, FKuroInteractionEffectNDCConfigBase> ConfigMap = new Dictionary<string, FKuroInteractionEffectNDCConfigBase>();

	protected List<(double, FKuroInteractionEffectNDCConfigBase)> WeightSpawnArrayDefault = new List<(double, FKuroInteractionEffectNDCConfigBase)>();

	protected List<(double, FKuroInteractionEffectNDCConfigBase)> WeightSpawnArraySeqFrame = new List<(double, FKuroInteractionEffectNDCConfigBase)>();

	protected UKuroInteractionEffectSystem? kuroEnviInteractionSystem;

	protected UKuroEnviInteractionComponent? EnviInteractionComponent;

	protected TArray<string>? foliageNameArray;

	protected readonly Dictionary<string, double> ScalarParameterCache = new Dictionary<string, double>();

	protected readonly Dictionary<string, (double, double, double, double)> VectorParameterCache = new Dictionary<string, (double, double, double, double)>();

	public static readonly FName MPC_LeaveSpawnPosition;

	public static readonly FName MPC_SpawnParam0;

	public static readonly FName MPC_SpawnParam1;

	public static readonly FName MPC_SpawnNum;

	public static readonly FName MPC_SpawnParam0_SF;

	public static readonly FName MPC_SpawnParam1_SF;

	public static readonly FName MPC_SpawnNum_SF;

	public static readonly FName MPC_OnMotorcycle;

	public static readonly FName MPC_PlayerSpeed;

	public static readonly FName MPC_PlayerSpawnPosition;

	public static readonly FName MPC_PlayerSpawnOffset0;

	public static readonly FName MPC_PlayerSpawnOffset1;

	public static readonly FName MPC_PlayerSpawnOffset2;

	public static readonly FName MPC_PlayerSpawnOffset3;

	public static readonly FName MPC_PlayerPercent0123;

	public static readonly FName MPC_PlayerSpawnOffset0_SF;

	public static readonly FName MPC_PlayerSpawnOffset1_SF;

	public static readonly FName MPC_PlayerSpawnOffset2_SF;

	public static readonly FName MPC_PlayerSpawnOffset3_SF;

	public static readonly FName MPC_PlayerPercent0123_SF;

	public static readonly FName MPC_WeaponVelocity;

	public static readonly FName MPC_PlayerVelocity;

	protected FLinearColor TempColor;

	protected static FNiagaraDataChannelSearchParameters? NDCSearchParam;

	public bool IsEnabled;

	static SceneCharacterFoliageEffect()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		MPC_LeaveSpawnPosition = new FName("NDC_LeaveSpawnPosition");
		MPC_SpawnParam0 = new FName("SpawnParam0");
		MPC_SpawnParam1 = new FName("SpawnParam1");
		MPC_SpawnNum = new FName("SpawnNum");
		MPC_SpawnParam0_SF = new FName("SpawnParam0_SF");
		MPC_SpawnParam1_SF = new FName("SpawnParam1_SF");
		MPC_SpawnNum_SF = new FName("SpawnNum_SF");
		MPC_OnMotorcycle = new FName("OnMotorcycle");
		MPC_PlayerSpeed = new FName("PlayerSpeed");
		MPC_PlayerSpawnPosition = new FName("NDC_PlayerSpawnPosition");
		MPC_PlayerSpawnOffset0 = new FName("PlayerSpawnOffset0");
		MPC_PlayerSpawnOffset1 = new FName("PlayerSpawnOffset1");
		MPC_PlayerSpawnOffset2 = new FName("PlayerSpawnOffset2");
		MPC_PlayerSpawnOffset3 = new FName("PlayerSpawnOffset3");
		MPC_PlayerPercent0123 = new FName("PlayerPercent0123");
		MPC_PlayerSpawnOffset0_SF = new FName("PlayerSpawnOffset0_SF");
		MPC_PlayerSpawnOffset1_SF = new FName("PlayerSpawnOffset1_SF");
		MPC_PlayerSpawnOffset2_SF = new FName("PlayerSpawnOffset2_SF");
		MPC_PlayerSpawnOffset3_SF = new FName("PlayerSpawnOffset3_SF");
		MPC_PlayerPercent0123_SF = new FName("PlayerPercent0123_SF");
		MPC_WeaponVelocity = new FName("WeaponVelocity");
		MPC_PlayerVelocity = new FName("PlayerVelocity");
		NDCSearchParam = null;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void Start(TsBaseCharacter owner)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)owner).IsValid() || UKismetSystemLibrary.GetConsoleVariableFloatValue("r.Kuro.InteractionEffect.EnableFoliageEffect") <= 0f)
		{
			return;
		}
		Owner = owner;
		IsReady = true;
		TempColor = new FLinearColor();
		ResourceSystem.Instance.LoadAsync<UNiagaraDataChannelAsset>("/Game/Aki/Effect/NiagaraDataChannel/NDCAsset/Scene/NDC_Leaves.NDC_Leaves", (Action<UNiagaraDataChannelAsset, string>)((UNiagaraDataChannelAsset? result, string _) =>
		{
			if (result == null)
			{
				Log.Instance.Error((ELogModule)79, (ELogAuthor)84, "[FoliageEffect] NDC加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)"/Game/Aki/Effect/NiagaraDataChannel/NDCAsset/Scene/NDC_Leaves.NDC_Leaves")));
			}
			else
			{
				NDCAssetDefault = result;
			}
		}), 100, "js_undefined");
		ResourceSystem.Instance.LoadAsync<UNiagaraDataChannelAsset>("/Game/Aki/Effect/NiagaraDataChannel/NDCAsset/Scene/NDC_Leaves_SF.NDC_Leaves_SF", (Action<UNiagaraDataChannelAsset, string>)((UNiagaraDataChannelAsset? result, string _) =>
		{
			if (result == null)
			{
				Log.Instance.Error((ELogModule)79, (ELogAuthor)84, "[FoliageEffect] NDC加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)"/Game/Aki/Effect/NiagaraDataChannel/NDCAsset/Scene/NDC_Leaves_SF.NDC_Leaves_SF")));
			}
			else
			{
				NDCAssetSeqFrame = result;
			}
		}), 100, "js_undefined");
		ResourceSystem.Instance.LoadAsync<UMaterialParameterCollection>("/Game/Aki/Render/Shaders/Scene/Interaction/MPC_NDCParameter.MPC_NDCParameter", (Action<UMaterialParameterCollection, string>)((UMaterialParameterCollection? result, string _) =>
		{
			if (result == null)
			{
				Log.Instance.Error((ELogModule)79, (ELogAuthor)84, "[FoliageEffect] MPC加载失败", new ReadOnlySpan<(string, object)>(("Path", (object)"/Game/Aki/Render/Shaders/Scene/Interaction/MPC_NDCParameter.MPC_NDCParameter")));
			}
			else
			{
				MPCAsset = result;
			}
		}), 100, "js_undefined");
		UDataTable table = ResourceSystem.Instance.Load<UDataTable>("/Game/Aki/Data/Effect/DT_FoliageNDCEffect.DT_FoliageNDCEffect", "js_undefined");
		ConfigMap.Clear();
		foliageNameArray = new TArray<string>();
		List<Tuple<string, FKuroInteractionEffectTraceFoliage>> allDataTableRowFromTableWithRowName = DataTableUtil.GetAllDataTableRowFromTableWithRowName<FKuroInteractionEffectTraceFoliage>(table);
		if (allDataTableRowFromTableWithRowName.Count <= 0)
		{
			return;
		}
		foreach (Tuple<string, FKuroInteractionEffectTraceFoliage> item in allDataTableRowFromTableWithRowName)
		{
			TSoftObjectPtr<UObject> val = new TSoftObjectPtr<UObject>((FSoftObjectPtr)(object)item.Item2.FoliageMesh);
			if (UKismetSystemLibrary.IsValidSoftObjectReference(ref val))
			{
				string text = ((FSoftObjectPtr)item.Item2.FoliageMesh).ToAssetPathName();
				ConfigMap[text] = (FKuroInteractionEffectNDCConfigBase)(object)item.Item2;
				foliageNameArray.Add(text);
			}
		}
	}

	private void WeaponInteraction(FVectorDouble OriginPoint, BP_SceneBattleInteract_C? Config, int Id)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		WeaponPosition = OriginPoint;
	}

	public void Enable()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (IsReady)
		{
			IsEnabled = true;
			ScalarParameterCache.Clear();
			VectorParameterCache.Clear();
			BP_EventManager_C bpEventManager = GlobalData.BpEventManager;
			bpEventManager?.武器交互场景时.Remove(WeaponInteraction);
			bpEventManager?.武器交互场景时.Add(WeaponInteraction);
			CharacterActorComponent? characterActorComponent = Owner.CharacterActorComponent;
			object actorComponent;
			if (characterActorComponent == null)
			{
				actorComponent = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				actorComponent = ((entity != null) ? entity.GetComponent<CharacterActorComponent>() : null);
			}
			ActorComponent = (CharacterActorComponent?)actorComponent;
			UActorComponent componentByClass = ((AActor)Owner).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroEnviInteractionComponent.StaticClass()));
			EnviInteractionComponent = (UKuroEnviInteractionComponent?)(object)((componentByClass is UKuroEnviInteractionComponent) ? componentByClass : null);
			kuroEnviInteractionSystem = UKuroInteractionEffectSystem.GetKuroInteractionEffectSystem(UObjectExtensions.GetWorld((UObject)(object)Owner));
		}
	}

	public void Disable()
	{
		if (IsEnabled)
		{
			IsEnabled = false;
			kuroEnviInteractionSystem = null;
			GlobalData.BpEventManager?.武器交互场景时.Remove(WeaponInteraction);
		}
	}

	private bool RefreshKuroEnviInteractionSystem()
	{
		if (Owner == null || !((UnrealObject)Owner).IsValid())
		{
			kuroEnviInteractionSystem = null;
			return false;
		}
		if (kuroEnviInteractionSystem == null || !((UnrealObject)kuroEnviInteractionSystem).IsValid())
		{
			kuroEnviInteractionSystem = UKuroInteractionEffectSystem.GetKuroInteractionEffectSystem(UObjectExtensions.GetWorld((UObject)(object)Owner));
		}
		if (kuroEnviInteractionSystem != null)
		{
			return ((UnrealObject)kuroEnviInteractionSystem).IsValid();
		}
		return false;
	}

	public void Tick(float deltaSeconds)
	{
		if (!IsEnabled || Owner == null)
		{
			return;
		}
		CharacterActorComponent? actorComponent = ActorComponent;
		if (actorComponent == null || !actorComponent.IsAutonomousProxy)
		{
			return;
		}
		Timer++;
		if (Timer >= 3)
		{
			if (RefreshKuroEnviInteractionSystem())
			{
				UpdatePlayerState();
				CalcSpeed();
				CalcSpawnMessage();
				SetFoliageMPC();
				SpawnNDC();
			}
			Timer = 0;
		}
	}

	private void SpawnNDC()
	{
		if (!IsReady || Owner == null || NDCAssetDefault == null || NDCAssetSeqFrame == null)
		{
			return;
		}
		CharacterActorComponent? characterActorComponent = Owner.CharacterActorComponent;
		object obj;
		if (characterActorComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (SceneCharacterInteractionState.IsAdditionalMechFlying(baseTagComponent) || ((baseTagComponent == null || !baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.状态.空中状态"])) && (baseTagComponent == null || !baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]))))
		{
			if (DefaultSpawnCount > 0)
			{
				UNiagaraDataChannelLibrary.WriteToNiagaraDataChannel((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)Owner), NDCAssetDefault, NDCSearchParam, DefaultSpawnCount, true, true, false, "TS FoliageEffect WriteToNDC Default");
			}
			if (SeqFrameSpawnCount > 0)
			{
				UNiagaraDataChannelLibrary.WriteToNiagaraDataChannel((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)Owner), NDCAssetSeqFrame, NDCSearchParam, SeqFrameSpawnCount, true, true, false, "TS FoliageEffect WriteToNDC SeqFrame");
			}
		}
	}

	private void CalcSpeed()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		if (!IsReady)
		{
			return;
		}
		WeaponSpeed = 0.0;
		FVectorDouble val;
		if (WeaponPosition.HasValue)
		{
			if (PreWeaponPosition.HasValue)
			{
				WeaponSpeed = MathUtils.Instance.VectorDistance((IVector)(object)WeaponPosition.Value, (IVector)(object)PreWeaponPosition.Value);
				FVectorDouble value = WeaponPosition.Value;
				FVectorDouble value2 = PreWeaponPosition.Value;
				val = (ref value) - (ref value2);
				WeaponVelocity = val.ToVector();
			}
			else
			{
				WeaponVelocity = null;
			}
		}
		PreWeaponPosition = WeaponPosition;
		PlayerSpeed = (PrePlayerPosition.HasValue ? MathUtils.Instance.VectorDistance((IVector)(object)((AActor)Owner).D_K2_GetActorLocation(), (IVector)(object)PrePlayerPosition.Value) : 0.0);
		if (PrePlayerPosition.HasValue)
		{
			FVectorDouble value = ((AActor)Owner).D_K2_GetActorLocation();
			FVectorDouble value2 = PrePlayerPosition.Value;
			val = (ref value) - (ref value2);
			PlayerVelocity = val.ToVector();
		}
		else
		{
			PlayerVelocity = null;
		}
		PrePlayerPosition = ((AActor)Owner).D_K2_GetActorLocation();
		WeaponSpawn = CalcWeaponSpawn();
		PlayerSpawn = CalcPlayerSpawn();
	}

	private void CalcSpawnMessage()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		if (Owner == null || foliageNameArray == null || !RefreshKuroEnviInteractionSystem())
		{
			return;
		}
		UKuroInteractionEffectSystem val = kuroEnviInteractionSystem;
		if (val == null)
		{
			return;
		}
		if (EnviInteractionComponent == null)
		{
			UActorComponent componentByClass = ((AActor)Owner).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroEnviInteractionComponent.StaticClass()));
			EnviInteractionComponent = (UKuroEnviInteractionComponent?)(object)((componentByClass is UKuroEnviInteractionComponent) ? componentByClass : null);
		}
		WeightSpawnArrayDefault.Clear();
		WeightSpawnArraySeqFrame.Clear();
		TArray<int> val2 = val.SearchInteractionFoliageArray(foliageNameArray);
		int num = val2.Num();
		for (int i = 0; i < num; i++)
		{
			string key = foliageNameArray.Get(i);
			if (!ConfigMap.TryGetValue(key, out FKuroInteractionEffectNDCConfigBase value))
			{
				continue;
			}
			double num2 = (float)val2.Get(i) * value.SpawnNum;
			if (num2 > 0.0)
			{
				switch (value.EffectIndex)
				{
				case 0:
					TryInsertTopWeightedSpawn(WeightSpawnArrayDefault, num2, value);
					break;
				case 1:
					TryInsertTopWeightedSpawn(WeightSpawnArraySeqFrame, num2, value);
					break;
				}
			}
		}
		UKuroEnviInteractionComponent enviInteractionComponent = EnviInteractionComponent;
		if (enviInteractionComponent == null)
		{
			return;
		}
		TWeakObjectPtr<AActor> hitBushActor = enviInteractionComponent.GetEnviInteractionData().HitBushActor;
		if (!hitBushActor.IsValid(false, false))
		{
			return;
		}
		UActorComponent componentByClass2 = hitBushActor.Get().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
		UStaticMeshComponent val3 = (UStaticMeshComponent)(object)((componentByClass2 is UStaticMeshComponent) ? componentByClass2 : null);
		if (val3 == null || val3.StaticMesh == null)
		{
			return;
		}
		FKuroInteractionEffectTraceStaticMesh val4 = val.SearchInteractionStaticMeshConfig(val3.StaticMesh);
		if (((FKuroInteractionEffectNDCConfigBase)val4).SpawnNum > 0f)
		{
			switch (((FKuroInteractionEffectNDCConfigBase)val4).EffectIndex)
			{
			case 0:
				TryInsertTopWeightedSpawn(WeightSpawnArrayDefault, ((FKuroInteractionEffectNDCConfigBase)val4).SpawnNum, (FKuroInteractionEffectNDCConfigBase)(object)val4);
				break;
			case 1:
				TryInsertTopWeightedSpawn(WeightSpawnArraySeqFrame, ((FKuroInteractionEffectNDCConfigBase)val4).SpawnNum, (FKuroInteractionEffectNDCConfigBase)(object)val4);
				break;
			}
		}
	}

	private bool ClampHeight(double Height)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (!IsReady)
		{
			return false;
		}
		if (Owner != null && WeaponPosition.HasValue && WeaponPosition.Value.Z - ((AActor)Owner).D_K2_GetActorLocation().Z <= Height)
		{
			return true;
		}
		return false;
	}

	private void SetFoliageMPC()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		if (MPCAsset == null)
		{
			return;
		}
		if (WeaponPosition.HasValue)
		{
			SetVectorParameterValueIfChanged(MPC_LeaveSpawnPosition, WeaponPosition.Value.X, WeaponPosition.Value.Y, WeaponPosition.Value.Z, 0.0);
		}
		if (Owner != null)
		{
			SetScalarParameterValueIfChanged(MPC_OnMotorcycle, OnMotorcycle ? 1 : 0);
			double num;
			if (IsMechFlying)
			{
				num = (IsMechSprintFlying ? 2.0 : 1.5);
			}
			else
			{
				num = 1.0;
			}
			SetScalarParameterValueIfChanged(MPC_PlayerSpeed, PlayerSpeed * num);
			if (PrePlayerPosition.HasValue)
			{
				double num2 = PrePlayerPosition.Value.X;
				double num3 = PrePlayerPosition.Value.Y;
				double num4 = PrePlayerPosition.Value.Z;
				if (OnMotorcycle && Owner.CharacterActorComponent != null && PlayerMotorcycleSpawnOffset.HasValue)
				{
					num2 += (double)PlayerMotorcycleSpawnOffset.Value.X;
					num3 += (double)PlayerMotorcycleSpawnOffset.Value.Y;
					num4 += (double)PlayerMotorcycleSpawnOffset.Value.Z;
				}
				SetVectorParameterValueIfChanged(MPC_PlayerSpawnPosition, num2, num3, num4, 0.0);
			}
			if (WeaponVelocity.HasValue)
			{
				SetVectorParameterValueIfChanged(MPC_WeaponVelocity, WeaponVelocity.Value.X, WeaponVelocity.Value.Y, WeaponVelocity.Value.Z, 0.0);
			}
			if (PlayerVelocity.HasValue)
			{
				SetVectorParameterValueIfChanged(MPC_PlayerVelocity, PlayerVelocity.Value.X, PlayerVelocity.Value.Y, PlayerVelocity.Value.Z, 0.0);
			}
		}
		DefaultSpawnCount = SetDefaultFoliageMPC();
		SeqFrameSpawnCount = SetSeqFrameFoliageMPC();
	}

	private int SetDefaultFoliageMPC()
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		if (MPCAsset == null)
		{
			return 0;
		}
		int num = Math.Min(4, WeightSpawnArrayDefault.Count);
		double num2 = 0.0;
		for (int i = 0; i < num; i++)
		{
			num2 += WeightSpawnArrayDefault[i].Item1;
		}
		if (num2 <= 0.0)
		{
			return 0;
		}
		double item = WeightSpawnArrayDefault[0].Item1;
		double num3 = WeightSpawnArrayDefault[Math.Min(1, num - 1)].Item1 + item;
		double w = WeightSpawnArrayDefault[Math.Min(2, num - 1)].Item1 + num3;
		double x = WeightSpawnArrayDefault[0].Item2.TypeIndex;
		double z = WeightSpawnArrayDefault[Math.Min(1, num - 1)].Item2.TypeIndex;
		double x2 = WeightSpawnArrayDefault[Math.Min(2, num - 1)].Item2.TypeIndex;
		double z2 = WeightSpawnArrayDefault[Math.Min(3, num - 1)].Item2.TypeIndex;
		SetVectorParameterValueIfChanged(MPC_SpawnParam0, x, 0.0, z, item);
		SetVectorParameterValueIfChanged(MPC_SpawnParam1, x2, num3, z2, w);
		double playerSpawnPercent = GetPlayerSpawnPercent(WeightSpawnArrayDefault[0].Item2);
		double x3 = (ClampHeight(WeightSpawnArrayDefault[0].Item2.HeightClamp) ? playerSpawnPercent : 10.0);
		double playerSpawnPercent2 = GetPlayerSpawnPercent(WeightSpawnArrayDefault[Math.Min(1, num - 1)].Item2);
		double y = (ClampHeight(WeightSpawnArrayDefault[Math.Min(1, num - 1)].Item2.HeightClamp) ? playerSpawnPercent2 : 10.0);
		double playerSpawnPercent3 = GetPlayerSpawnPercent(WeightSpawnArrayDefault[Math.Min(2, num - 1)].Item2);
		double z3 = (ClampHeight(WeightSpawnArrayDefault[Math.Min(2, num - 1)].Item2.HeightClamp) ? playerSpawnPercent3 : 10.0);
		double playerSpawnPercent4 = GetPlayerSpawnPercent(WeightSpawnArrayDefault[Math.Min(3, num - 1)].Item2);
		double w2 = (ClampHeight(WeightSpawnArrayDefault[Math.Min(3, num - 1)].Item2.HeightClamp) ? playerSpawnPercent4 : 10.0);
		SetScalarParameterValueIfChanged(MPC_SpawnNum, num2);
		if (Owner != null)
		{
			SetPlayerSpawnOffset(MPC_PlayerSpawnOffset0, WeightSpawnArrayDefault[0].Item2.PlayerSpawnOffset);
			SetPlayerSpawnOffset(MPC_PlayerSpawnOffset1, WeightSpawnArrayDefault[Math.Min(1, num - 1)].Item2.PlayerSpawnOffset);
			SetPlayerSpawnOffset(MPC_PlayerSpawnOffset2, WeightSpawnArrayDefault[Math.Min(2, num - 1)].Item2.PlayerSpawnOffset);
			SetPlayerSpawnOffset(MPC_PlayerSpawnOffset3, WeightSpawnArrayDefault[Math.Min(3, num - 1)].Item2.PlayerSpawnOffset);
			SetVectorParameterValueIfChanged(MPC_PlayerPercent0123, x3, y, z3, w2);
		}
		return (int)MathUtils.Instance.GetFloatPointCeil(GetTotalSpawnCount(WeightSpawnArrayDefault, num), 0);
	}

	private int SetSeqFrameFoliageMPC()
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		if (MPCAsset == null)
		{
			return 0;
		}
		int num = Math.Min(4, WeightSpawnArraySeqFrame.Count);
		double num2 = 0.0;
		for (int i = 0; i < num; i++)
		{
			num2 += WeightSpawnArraySeqFrame[i].Item1;
		}
		if (num2 <= 0.0)
		{
			return 0;
		}
		double item = WeightSpawnArraySeqFrame[0].Item1;
		double num3 = WeightSpawnArraySeqFrame[Math.Min(1, num - 1)].Item1 + item;
		double w = WeightSpawnArraySeqFrame[Math.Min(2, num - 1)].Item1 + num3;
		double x = WeightSpawnArraySeqFrame[0].Item2.TypeIndex;
		double z = WeightSpawnArraySeqFrame[Math.Min(1, num - 1)].Item2.TypeIndex;
		double x2 = WeightSpawnArraySeqFrame[Math.Min(2, num - 1)].Item2.TypeIndex;
		double z2 = WeightSpawnArraySeqFrame[Math.Min(3, num - 1)].Item2.TypeIndex;
		SetVectorParameterValueIfChanged(MPC_SpawnParam0_SF, x, 0.0, z, item);
		SetVectorParameterValueIfChanged(MPC_SpawnParam1_SF, x2, num3, z2, w);
		double playerSpawnPercent = GetPlayerSpawnPercent(WeightSpawnArraySeqFrame[0].Item2);
		double x3 = (ClampHeight(WeightSpawnArraySeqFrame[0].Item2.HeightClamp) ? playerSpawnPercent : 10.0);
		double playerSpawnPercent2 = GetPlayerSpawnPercent(WeightSpawnArraySeqFrame[Math.Min(1, num - 1)].Item2);
		double y = (ClampHeight(WeightSpawnArraySeqFrame[Math.Min(1, num - 1)].Item2.HeightClamp) ? playerSpawnPercent2 : 10.0);
		double playerSpawnPercent3 = GetPlayerSpawnPercent(WeightSpawnArraySeqFrame[Math.Min(2, num - 1)].Item2);
		double z3 = (ClampHeight(WeightSpawnArraySeqFrame[Math.Min(2, num - 1)].Item2.HeightClamp) ? playerSpawnPercent3 : 10.0);
		double playerSpawnPercent4 = GetPlayerSpawnPercent(WeightSpawnArraySeqFrame[Math.Min(3, num - 1)].Item2);
		double w2 = (ClampHeight(WeightSpawnArraySeqFrame[Math.Min(3, num - 1)].Item2.HeightClamp) ? playerSpawnPercent4 : 10.0);
		SetScalarParameterValueIfChanged(MPC_SpawnNum_SF, num2);
		if (Owner != null)
		{
			SetPlayerSpawnOffset(MPC_PlayerSpawnOffset0_SF, WeightSpawnArraySeqFrame[0].Item2.PlayerSpawnOffset);
			SetPlayerSpawnOffset(MPC_PlayerSpawnOffset1_SF, WeightSpawnArraySeqFrame[Math.Min(1, num - 1)].Item2.PlayerSpawnOffset);
			SetPlayerSpawnOffset(MPC_PlayerSpawnOffset2_SF, WeightSpawnArraySeqFrame[Math.Min(2, num - 1)].Item2.PlayerSpawnOffset);
			SetPlayerSpawnOffset(MPC_PlayerSpawnOffset3_SF, WeightSpawnArraySeqFrame[Math.Min(3, num - 1)].Item2.PlayerSpawnOffset);
			SetVectorParameterValueIfChanged(MPC_PlayerPercent0123_SF, x3, y, z3, w2);
		}
		return (int)MathUtils.Instance.GetFloatPointCeil(GetTotalSpawnCount(WeightSpawnArraySeqFrame, num), 0);
	}

	private void SetPlayerSpawnOffset(FName paramName, FVector configuredOffset)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		double num = configuredOffset.X;
		double num2 = configuredOffset.Y;
		double num3 = configuredOffset.Z;
		if (IsMechFlying)
		{
			double num4 = (IsMechSprintFlying ? 150.0 : 75.0);
			double num5 = (IsMechSprintFlying ? 100.0 : 50.0);
			num += MathUtils.Instance.GetRandomDoubleNumber(0.0 - num4, num4);
			num2 += MathUtils.Instance.GetRandomDoubleNumber(0.0 - num4, num4);
			num3 += 50.0 + MathUtils.Instance.GetRandomDoubleNumber(0.0, num5);
		}
		SetVectorParameterValueIfChanged(paramName, num, num2, num3, 0.0);
	}

	private double CalcWeaponSpawn()
	{
		double num = MathUtils.Instance.Clamp(WeaponSpeed, 0.0, 300.0) / 300.0;
		return num * num * 0.5;
	}

	private double CalcPlayerSpawn()
	{
		double num = (OnMotorcycle ? 100.0 : 100.0);
		return MathUtils.Instance.Clamp(PlayerSpeed, 0.0, num) / num * PlayerMoveTypeParam;
	}

	private void UpdatePlayerState()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		if (!IsReady)
		{
			return;
		}
		Nullable val = Owner.CharacterActorComponent?.ActorForward;
		CharacterActorComponent? characterActorComponent = Owner.CharacterActorComponent;
		object obj;
		if (characterActorComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		bool flag = SceneCharacterInteractionState.IsAdditionalMech(baseTagComponent);
		bool flag2 = SceneCharacterInteractionState.IsAdditionalMechFlying(baseTagComponent);
		bool flag3 = flag2 && SceneCharacterInteractionState.IsAdditionalMechSprinting(baseTagComponent);
		IsMechFlying = flag2;
		IsMechSprintFlying = flag3;
		if ((baseTagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.驾驶期间"]) ?? false) | flag | flag2)
		{
			PlayerMoveTypeParam = (flag3 ? 2.0 : 1.0);
			OnMotorcycle = true;
			FVectorDouble val2;
			if (flag3)
			{
				FVectorDouble value = val.Value;
				val2 = (ref value) * (PlayerSpeed * 1.5);
				PlayerMotorcycleSpawnOffset = val2.ToVector();
			}
			else if (baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.冲刺"]))
			{
				FVectorDouble value = val.Value;
				val2 = (ref value) * (PlayerSpeed * 1.5);
				PlayerMotorcycleSpawnOffset = val2.ToVector();
			}
			else if (baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.烧胎"]))
			{
				FVectorDouble value = val.Value;
				val2 = (ref value) * -100.0;
				PlayerMotorcycleSpawnOffset = val2.ToVector();
			}
			else
			{
				FVectorDouble value = val.Value;
				val2 = (ref value) * (PlayerSpeed * 1.2);
				PlayerMotorcycleSpawnOffset = val2.ToVector();
			}
		}
		else
		{
			if ((baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.行走"])) || (baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.行走停止"])) || (baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.站立"])))
			{
				PlayerMoveTypeParam = 0.0;
			}
			else
			{
				PlayerMoveTypeParam = 0.1;
			}
			OnMotorcycle = false;
		}
	}

	private void SetTempColor(double R, double G, double B, double A)
	{
		TempColor.R = (float)R;
		TempColor.G = (float)G;
		TempColor.B = (float)B;
		TempColor.A = (float)A;
	}

	private double GetPlayerSpawnPercent(FKuroInteractionEffectNDCConfigBase config)
	{
		double num = PlayerSpawn * (double)config.MoveSpawn;
		double num2 = WeaponSpawn * (double)config.WeaponSpawn;
		return Math.Round(MathUtils.Instance.Clamp((num + 0.001) / (num2 + num + 0.001), 0.0, 1.0) * 10.0);
	}

	private double GetTotalSpawnCount(List<(double, FKuroInteractionEffectNDCConfigBase)> weightSpawnArray, int typeNum)
	{
		double num = 0.0;
		for (int i = 0; i < typeNum; i++)
		{
			(double, FKuroInteractionEffectNDCConfigBase) tuple = weightSpawnArray[i];
			double num2 = Math.Max(WeaponSpawn * (double)tuple.Item2.WeaponSpawn + PlayerSpawn * (double)tuple.Item2.MoveSpawn - 0.0001, 0.0);
			num += tuple.Item1 * num2;
		}
		return num;
	}

	private void TryInsertTopWeightedSpawn(List<(double, FKuroInteractionEffectNDCConfigBase)> targetArray, double foliageNum, FKuroInteractionEffectNDCConfigBase message)
	{
		double num = foliageNum * (double)message.Weight;
		int num2 = targetArray.Count;
		for (int i = 0; i < targetArray.Count; i++)
		{
			(double, FKuroInteractionEffectNDCConfigBase) tuple = targetArray[i];
			if (num > tuple.Item1 * (double)tuple.Item2.Weight)
			{
				num2 = i;
				break;
			}
		}
		if (num2 < 4 || targetArray.Count < 4)
		{
			targetArray.Insert(num2, (foliageNum, message));
			if (targetArray.Count > 4)
			{
				targetArray.RemoveRange(4, targetArray.Count - 4);
			}
		}
	}

	private void SetScalarParameterValueIfChanged(FName paramName, double value)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (MPCAsset != null && Owner != null)
		{
			string key = ((object)paramName/*cast due to constrained. prefix*/).ToString();
			if (!ScalarParameterCache.TryGetValue(key, out var value2) || value2 != value)
			{
				ScalarParameterCache[key] = value;
				UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)Owner), MPCAsset, paramName, (float)value);
			}
		}
	}

	private void SetVectorParameterValueIfChanged(FName paramName, double X, double Y, double Z, double W)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (MPCAsset != null)
		{
			string key = ((object)paramName/*cast due to constrained. prefix*/).ToString();
			if (!VectorParameterCache.TryGetValue(key, out var value) || value.Item1 != X || value.Item2 != Y || value.Item3 != Z || value.Item4 != W)
			{
				VectorParameterCache[key] = (X, Y, Z, W);
				SetTempColor(X, Y, Z, W);
				UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)GlobalData.World, MPCAsset, paramName, ref TempColor);
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		NDCSearchParam = new FNiagaraDataChannelSearchParameters();
	}

	public static void ResetStaticDefaultValue()
	{
		NDCSearchParam = null;
	}
}
