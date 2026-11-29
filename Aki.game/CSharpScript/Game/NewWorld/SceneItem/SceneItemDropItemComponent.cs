using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.World.Controller;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemDropItemComponent : EntityComponent
{
	private const float FIX_SPAWN_TRACE_HEIGHT = -60f;

	private const string PROFILE_KEY = "SceneItemDropItemComponent_FixBornLocation";

	private const float LINEARDAMPING = 0f;

	private const float ANGULARDAMPING = 0f;

	private const float CHECK_WATER_OFFSET_Z = 10f;

	private static readonly FName COLLISION_PROFILE_NAME = new FName("DropItem");

	private const string PICKUP_AUDIO_EVENT_NAME = "play_ui_fb_pickup";

	private const string PHYSICAL_MATERIAL_PATH = "/Game/Aki/Scene/PhysMaterial/PM_DropItem.PM_DropItem";

	private const string PARABOLIC_EFFECT = "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_Xingxing_001.DA_Fx_Xingxing_001";

	[StaticVariableRuleIgnore]
	private static readonly string[] BORN_EFFECTS = new string[5] { "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Diaoluo_001.DA_Fx_UI_Sence_Diaoluo_001", "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Diaoluo_002.DA_Fx_UI_Sence_Diaoluo_002", "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Diaoluo_003.DA_Fx_UI_Sence_Diaoluo_003", "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Diaoluo_004.DA_Fx_UI_Sence_Diaoluo_004", "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Diaoluo_005.DA_Fx_UI_Sence_Diaoluo_005" };

	[StaticVariableRuleIgnore]
	private static readonly string[] TRAIL_EFFECTS = new string[5] { "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Trail_001.DA_Fx_UI_Sence_Trail_001", "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Trail_002.DA_Fx_UI_Sence_Trail_002", "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Trail_003.DA_Fx_UI_Sence_Trail_003", "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Trail_004.DA_Fx_UI_Sence_Trail_004", "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Trail_005.DA_Fx_UI_Sence_Trail_005" };

	[StaticVariableRuleIgnore]
	private static readonly string[] DESTROY_EFFECTS = new string[5] { "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Xiaosan_001.DA_Fx_UI_Sence_Xiaosan_001", "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Xiaosan_002.DA_Fx_UI_Sence_Xiaosan_002", "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Xiaosan_003.DA_Fx_UI_Sence_Xiaosan_003", "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Xiaosan_004.DA_Fx_UI_Sence_Xiaosan_004", "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_UI_Sence_Xiaosan_005.DA_Fx_UI_Sence_Xiaosan_005" };

	private CreatureDataComponent? CreatureData;

	private SceneItemActorComponent? ActorComp;

	private bool DropDownIsStarted;

	private bool DropDownCanRun;

	private int ProgressEffect;

	private DropItemData? ItemData;

	private Dictionary<EDropStateType, Action<float>>? DropStateFunctionMap;

	private Action<int>? OnEntityDieAnimationEnd;

	private TimerHandle? DelayHandler;

	[StaticVariableRuleIgnore]
	private static readonly Vector TempVector = Vector.Create();

	private readonly Vector PreFrameLocation = Vector.Create();

	public DropItemData DropItemConfig => ItemData;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedForceTickInternal => true;

	protected override bool OnClear()
	{
		if (EffectSystem.Instance.IsValid(ProgressEffect))
		{
			EffectSystem.Instance.StopEffectById(ProgressEffect, "[SceneItemDropItemComponent.OnClear]", immediately: true);
			ProgressEffect = 0;
		}
		if (DelayHandler != null)
		{
			TimerSystem.Instance.Remove(DelayHandler);
			DelayHandler = null;
		}
		if (OnEntityDieAnimationEnd != null)
		{
			if (EventSystem.Instance.Has(EEventName.DropItemStarted, OnEntityDieAnimationEnd))
			{
				EventSystem.Instance.Remove(EEventName.DropItemStarted, OnEntityDieAnimationEnd);
			}
			OnEntityDieAnimationEnd = null;
		}
		return true;
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CreatureData = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		EntityComponentPb valueOrDefault = CreatureData.ComponentDataMap.GetValueOrDefault("DropComponentPb");
		if (valueOrDefault == null)
		{
			return false;
		}
		InitBaseInfo(valueOrDefault.DropComponentPb);
		if (ItemData == null)
		{
			return false;
		}
		if (CheckCanStartDropDown(valueOrDefault.DropComponentPb))
		{
			DropDownIsStarted = true;
		}
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		InitDropStateFunction();
		return true;
	}

	protected override void OnActivate()
	{
		DropItemData? itemData = ItemData;
		DropDownCanRun = itemData == null || itemData.ItemType != InventoryDefine.EItemDataType.HonamiStoryItem;
		if (DropDownIsStarted)
		{
			StartDropDown();
			SceneItemActorComponent? actorComp = ActorComp;
			if (actorComp != null)
			{
				AActor? owner = actorComp.Owner;
				if (owner != null)
				{
					owner.SetActorHiddenInGame(false);
				}
			}
		}
		if (DropDownCanRun && !Info.Instance.EnableForceTick && ((EntityComponent)this).Active)
		{
			ComponentForceTickController.Instance.RegisterTick((EntityComponent)(object)this, ForceTickInternal);
		}
		EventSystem.Instance.OnceWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, new Action(OnOnSceneInteractionShowCompleted));
	}

	protected override void OnEnable()
	{
		if (DropDownCanRun && !Info.Instance.EnableForceTick)
		{
			Entity entity = ((EntityComponent)this).Entity;
			if (entity != null && entity.IsInit)
			{
				ComponentForceTickController.Instance.RegisterTick((EntityComponent)(object)this, ForceTickInternal);
			}
		}
	}

	protected override void OnDisable(string reason)
	{
		if (DropDownCanRun && !Info.Instance.EnableForceTick)
		{
			ComponentForceTickController.Instance.UnregisterTick((EntityComponent)(object)this);
		}
	}

	protected override bool OnEnd()
	{
		if (DropDownCanRun && !Info.Instance.EnableForceTick)
		{
			ComponentForceTickController.Instance.UnregisterTick((EntityComponent)(object)this);
		}
		return true;
	}

	private void InitBaseInfo(DropComponentPb data)
	{
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		int itemId = data.ItemId;
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData == null)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)10, "掉落配置查询数据为空", new ReadOnlySpan<(string, object)>(("道具id", (object)itemId)));
			return;
		}
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId);
		if (itemDataTypeByConfigId != InventoryDefine.EItemDataType.HonamiStoryItem && string.IsNullOrEmpty(itemConfigData.Mesh))
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)10, "掉落配置查询Mesh字段配置为空", new ReadOnlySpan<(string, object)>(("道具id", (object)itemId)));
			return;
		}
		ItemData = new DropItemData();
		ItemData.ItemType = itemDataTypeByConfigId;
		ItemData.ConfigId = itemId;
		ItemData.Config = itemConfigData;
		ItemData.ItemCount = data.ItemCount;
		ItemData.ShowPlanId = data.ShowPlanId;
		RewardConfig instance = RewardConfig.Instance;
		Nullable dropShowPlan = instance.GetDropShowPlan(data.ShowPlanId);
		DropItemData? itemData = ItemData;
		int? num;
		if (!dropShowPlan.HasValue)
		{
			num = null;
		}
		else
		{
			DropShowPlan valueOrDefault = dropShowPlan.GetValueOrDefault();
			num = valueOrDefault.Adsorption;
		}
		itemData.AdsorptionType = (EDropAdsorptionType?)num;
		ItemData.StartSpeed = instance.GetSpeed();
		ItemData.RotationProtectTime = instance.GetDropRotationProtectTime();
		switch (itemDataTypeByConfigId)
		{
		case InventoryDefine.EItemDataType.DangoAbyssItem:
		{
			Nullable abyssQualityById = DangoAbyssConfig.Instance.GetAbyssQualityById(itemConfigData.QualityId);
			DropItemData? itemData3 = ItemData;
			AbyssQuality value2 = abyssQualityById.Value;
			itemData3.BornEffectPath = value2.AbyssSpecialEffects;
			DropItemData? itemData4 = ItemData;
			value2 = abyssQualityById.Value;
			itemData4.TailEffectPath = value2.AbyssTailEffects;
			DropItemData? itemData5 = ItemData;
			value2 = abyssQualityById.Value;
			itemData5.DestroyEffectPath = value2.AbyssDissipateEffects;
			return;
		}
		case InventoryDefine.EItemDataType.HonamiStoryItem:
		{
			Nullable honamiStoryQuality = HonamiStoryConfig.Instance.GetHonamiStoryQuality(itemConfigData.QualityId);
			DropItemData? itemData2 = ItemData;
			HonamiStoryItemQuality value = honamiStoryQuality.Value;
			itemData2.BornEffectPath = value.SpecialEffects;
			return;
		}
		}
		Nullable qualityConfig = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetQualityConfig(itemConfigData.QualityId);
		int? num2;
		QualityInfo val;
		if (!qualityConfig.HasValue)
		{
			num2 = null;
		}
		else
		{
			val = qualityConfig.GetValueOrDefault();
			num2 = val.Id;
		}
		int? num3 = num2;
		int num4;
		if (!num3.HasValue || num3.GetValueOrDefault() == 0)
		{
			num4 = 1;
		}
		else
		{
			val = qualityConfig.Value;
			num4 = val.Id;
		}
		int num5 = num4 - 1;
		ItemData.BornEffectPath = BORN_EFFECTS[num5];
		ItemData.TailEffectPath = TRAIL_EFFECTS[num5];
		ItemData.DestroyEffectPath = DESTROY_EFFECTS[num5];
	}

	private bool CheckCanStartDropDown(DropComponentPb data)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		DropItemData? itemData = ItemData;
		if (itemData != null && itemData.ItemType == InventoryDefine.EItemDataType.HonamiStoryItem)
		{
			return false;
		}
		if (data.EntityConfigId == 0)
		{
			return true;
		}
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(data.EntityConfigId);
		if (entityByPbDataId == null)
		{
			return true;
		}
		if ((int)((Entity)entityByPbDataId.Entity).GetComponent<CreatureDataComponent>().GetEntityType() != 2)
		{
			return true;
		}
		float? floatConfig = ConfigCommonParamById.GetFloatConfig("drop_item_show_time");
		if (floatConfig.HasValue && floatConfig.GetValueOrDefault() != 0f)
		{
			DelayHandler = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				DelayHandler = null;
				HandleDieAnimationEnd();
			}), floatConfig.Value * 1000f, (Stat)null, (string)null, true, 1f);
		}
		int sourceEntityId = entityByPbDataId.Id;
		OnEntityDieAnimationEnd = (int entityId) =>
		{
			if (sourceEntityId == entityId)
			{
				HandleDieAnimationEnd();
			}
		};
		EventSystem.Instance.Add(EEventName.DropItemStarted, OnEntityDieAnimationEnd);
		return false;
	}

	private void HandleDieAnimationEnd()
	{
		if (DelayHandler != null)
		{
			TimerSystem.Instance.Remove(DelayHandler);
			DelayHandler = null;
		}
		if (EventSystem.Instance.Has(EEventName.DropItemStarted, OnEntityDieAnimationEnd))
		{
			EventSystem.Instance.Remove(EEventName.DropItemStarted, OnEntityDieAnimationEnd);
			OnEntityDieAnimationEnd = null;
		}
		if (DropDownIsStarted)
		{
			return;
		}
		DropDownIsStarted = true;
		if (DropDownCanRun)
		{
			StartDropDown();
			Entity entity = ((EntityComponent)this).Entity;
			if (entity != null && entity.IsInit && ActorComp?.Owner != null)
			{
				ActorComp.Owner.SetActorHiddenInGame(false);
			}
		}
	}

	private void StartDropDown()
	{
		InitPhysics();
		InitEffects();
		StartInteraction();
	}

	private void CheckGround()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		FVector zeroVector = FVector.ZeroVector;
		FVector zeroVector2 = FVector.ZeroVector;
		ActorComp.Owner.GetActorBounds(false, ref zeroVector, ref zeroVector2, false);
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		int dropChestOffsetZ = RewardConfig.Instance.GetDropChestOffsetZ();
		float num = zeroVector2.Size();
		bool flag = RewardModel.Instance.CheckGroundHit((IVector)(object)actorLocationProxy, num, dropChestOffsetZ);
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		commonTempVector.FromUeVector(actorLocationProxy);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("CreatureDataId", CreatureData.GetCreatureDataId());
		buffer[1] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer[2] = ("Location", commonTempVector);
		buffer[3] = ("Radius", num);
		instance.Info((ELogModule)83, (ELogAuthor)7, "掉落初始位置修正前", (ReadOnlySpan<(string, object)>)buffer);
		if (flag)
		{
			commonTempVector.Z += (double)dropChestOffsetZ;
			ActorComp.SetActorLocation(commonTempVector.ToUeVector(false), ((object)this).GetType().Name, sweep: false);
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("CreatureDataId", CreatureData.GetCreatureDataId());
			buffer2[1] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer2[2] = ("Location", commonTempVector);
			buffer2[3] = ("zOffset", dropChestOffsetZ);
			instance2.Info((ELogModule)83, (ELogAuthor)7, "掉落初始位置修正后", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	private void InitPhysics()
	{
		if (string.IsNullOrEmpty(ItemData?.Config?.Mesh))
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<UObject>(ItemData.Config.Mesh, (Action<UObject, string>)((UObject? mesh, string path) =>
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			UStaticMeshComponent val = ActorComp?.StaticMesh;
			if (val != null && ((UnrealObject)val).IsValid() && mesh != null && ((UnrealObject)mesh).IsValid())
			{
				CheckGround();
				ItemData.MeshIsInited = true;
				UStaticMesh val2 = (UStaticMesh)(object)((mesh is UStaticMesh) ? mesh : null);
				if (val2 != null)
				{
					val.SetStaticMesh(val2);
					((UPrimitiveComponent)val).SetReceivesDecals(false);
				}
				((UPrimitiveComponent)val).SetLinearDamping(0f);
				((UPrimitiveComponent)val).SetAngularDamping(0f);
				((UPrimitiveComponent)val).SetEnableGravity(true);
				Vector commonTempVector = MathUtils.Instance.CommonTempVector;
				commonTempVector.Set(MathUtils.Instance.GetRandomRange(-1.0, 1.0), MathUtils.Instance.GetRandomRange(-1.0, 1.0), MathUtils.Instance.GetRandomRange(-1.0, 1.0));
				FVectorDouble val3 = commonTempVector.ToUeVector(false);
				((UPrimitiveComponent)val).SetCenterOfMass(FVectorDouble.op_Implicit(ref val3), FNameUtil.NONE);
				((UPrimitiveComponent)val).SetCollisionEnabled((ECollisionEnabled)2);
				((UPrimitiveComponent)val).SetSimulatePhysics(true);
				((UPrimitiveComponent)val).SetCollisionProfileName(COLLISION_PROFILE_NAME, true);
				float yaw = CreatureData.GetRotation().Yaw;
				Vector randomForce = GetRandomForce(yaw);
				val3 = randomForce.ToUeVector(false);
				((UPrimitiveComponent)val).AddImpulse(FVectorDouble.op_Implicit(ref val3), FNameUtil.NONE, true);
				((UPrimitiveComponent)val).BodyInstance.bLockXRotation = true;
				((UPrimitiveComponent)val).BodyInstance.bLockYRotation = true;
				((UPrimitiveComponent)val).SetConstraintMode((EDOFMode)6);
				((UPrimitiveComponent)val).SetUseCCD(true, default(FName));
			}
		}), 100, "js_undefined");
		ResourceSystem.Instance.LoadAsync<UPhysicalMaterial>("/Game/Aki/Scene/PhysMaterial/PM_DropItem.PM_DropItem", (Action<UPhysicalMaterial, string>)((UPhysicalMaterial? material, string path) =>
		{
			UStaticMeshComponent val = ActorComp?.StaticMesh;
			if (val != null && ((UnrealObject)val).IsValid() && material != null && ((UnrealObject)material).IsValid() && material != null)
			{
				material.Restitution = RewardConfig.Instance.GetRestitution();
				material.Friction = RewardConfig.Instance.GetFriction();
				((UPrimitiveComponent)val).SetPhysMaterialOverride(material);
			}
		}), 100, "js_undefined");
	}

	private void InitEffects()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble value = ((USceneComponent)ActorComp.StaticMesh).D_GetRelativeTransform();
		ProgressEffect = EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(value), "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/DA_Fx_Xingxing_001.DA_Fx_Xingxing_001", "[SceneItemDropItemComponent.InitEffects]");
		if (EffectSystem.Instance.IsValid(ProgressEffect))
		{
			EffectSystem.Instance.GetEffectActor(ProgressEffect).K2_AttachToComponent((USceneComponent?)(object)ActorComp.StaticMesh, FNameUtil.NONE, (EAttachmentRule)2, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: true);
		}
	}

	private void StartInteraction()
	{
		PawnInteractNewComponent component = ((EntityComponent)this).Entity.GetComponent<PawnInteractNewComponent>();
		if (component != null)
		{
			PawnInteractController interactController = component.GetInteractController();
			if (interactController != null)
			{
				ActionPickupDropItem actionPickupDropItem = new ActionPickupDropItem();
				actionPickupDropItem.EntityId = ((ObjectBase)((EntityComponent)this).Entity).Id;
				interactController.AddClientInteractOption((ActionParams)(object)actionPickupDropItem, null, (EDoInteract)1, null, null, ECustomOptionType.None);
			}
		}
	}

	protected override void OnForceTick(float delta)
	{
		ForceTickInternal(delta);
	}

	private void ForceTickInternal(float delta)
	{
		if (ItemData != null && !ItemData.DropFinished && ItemData.MeshIsInited)
		{
			float num = delta / 1000f;
			CheckDropRotation(num);
			DropTick(num);
		}
	}

	protected void InitDropStateFunction()
	{
		DropStateFunctionMap = new Dictionary<EDropStateType, Action<float>>();
		DropStateFunctionMap.Add(EDropStateType.Up, UpProcess);
		DropStateFunctionMap.Add(EDropStateType.Down, DownProcess);
		DropStateFunctionMap.Add(EDropStateType.DownStill, DownStillProcess);
		DropStateFunctionMap.Add(EDropStateType.AutoAttach, AutoAttachProcess);
		DropStateFunctionMap.Add(EDropStateType.WaitToManualPickUp, WaitToManualPickUpProcess);
	}

	public Vector GetRandomForce(float yaw)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		int showPlanId = ItemData.ShowPlanId;
		Nullable dropShowPlan = RewardConfig.Instance.GetDropShowPlan(showPlanId);
		if (!dropShowPlan.HasValue)
		{
			return Vector.UpVectorProxy;
		}
		Rotator commonTempRotator = MathUtils.Instance.CommonTempRotator;
		commonTempRotator.Pitch = 0f;
		DropShowPlan value = dropShowPlan.Value;
		int num = value.Angle(0);
		value = dropShowPlan.Value;
		int num2 = value.Angle(1);
		commonTempRotator.Roll = (float)MathUtils.Instance.GetRandomRange((double)num, (double)num2);
		value = dropShowPlan.Value;
		int num3 = value.VerticalAngle(0);
		value = dropShowPlan.Value;
		int num4 = value.VerticalAngle(1);
		commonTempRotator.Yaw = (float)MathUtils.Instance.GetRandomRange((double)num3, (double)num4);
		commonTempRotator.Yaw += yaw;
		Vector val = Vector.Create((IVector)(object)Vector.UpVectorProxy);
		commonTempRotator.Quaternion((Quat)null).RotateVector(val, val);
		value = dropShowPlan.Value;
		int num5 = value.Force(0);
		value = dropShowPlan.Value;
		int num6 = value.Force(1);
		return val.MultiplyEqual(MathUtils.Instance.GetRandomRange((double)num5, (double)num6));
	}

	private void DropTick(float deltaTimes)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		SceneItemActorComponent? actorComp = ActorComp;
		FVector val = ((USceneComponent)ActorComp.StaticMesh).K2_GetComponentLocation();
		actorComp.SetActorLocation(FVectorDouble.op_Implicit(ref val));
		Action<float> value;
		if (CheckOutofProtectedHeight())
		{
			ExecuteAutoPickup();
		}
		else if (DropStateFunctionMap.TryGetValue(ItemData.DropState, out value))
		{
			value(deltaTimes);
		}
	}

	private void CreateAutoAttachEffect()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		((UPrimitiveComponent)ActorComp.StaticMesh).SetCollisionEnabled((ECollisionEnabled)0);
		if (EffectSystem.Instance.IsValid(ProgressEffect))
		{
			EffectSystem.Instance.StopEffectById(ProgressEffect, "[SceneItemDropItemComponent.CreateAutoAttachEffect]", immediately: true);
		}
		ProgressEffect = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(ActorComp.ActorTransform), ItemData.TailEffectPath, "[SceneItemDropItemComponent.CreateAutoAttachEffect]", new EffectContext(((ObjectBase)((EntityComponent)this).Entity).Id));
		EffectSystem.Instance.GetEffectActor(ProgressEffect).K2_AttachToComponent((USceneComponent?)(object)ActorComp.StaticMesh, FNameUtil.NONE, (EAttachmentRule)2, (EAttachmentRule)1, (EAttachmentRule)0, bWeldSimulatedBodies: true);
	}

	private void UpProcess(float deltaTimes)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (!((double)((USceneComponent)ActorComp.StaticMesh).GetComponentVelocity().Z >= 0.0))
		{
			ItemData.DropState = EDropStateType.Down;
			PreFrameLocation.DeepCopy(ActorComp.ActorLocationProxy);
			((UPrimitiveComponent)ActorComp.StaticMesh).SetNotifyRigidBodyCollision(false);
		}
	}

	private void DownProcess(float deltaTimes)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		FVector componentVelocity = ((USceneComponent)ActorComp.StaticMesh).GetComponentVelocity();
		int fallToGroundSpeed = RewardConfig.Instance.GetFallToGroundSpeed();
		if (!CheckIsUnderWater())
		{
			PreFrameLocation.DeepCopy(ActorComp.ActorLocationProxy);
			if ((double)componentVelocity.Size() >= Math.Pow(fallToGroundSpeed, 2.0))
			{
				return;
			}
		}
		((UPrimitiveComponent)ActorComp.StaticMesh).SetSimulatePhysics(false);
		((UPrimitiveComponent)ActorComp.StaticMesh).SetUseCCD(false, default(FName));
		if (EffectSystem.Instance.IsValid(ProgressEffect))
		{
			EffectSystem.Instance.StopEffectById(ProgressEffect, "[SceneItemDropItemComponent.DownProcess]", immediately: true);
		}
		ProgressEffect = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(ActorComp.ActorTransform), ItemData.BornEffectPath, "[SceneItemDropItemComponent.DownProcess]", new EffectContext(((ObjectBase)((EntityComponent)this).Entity).Id));
		if (EffectSystem.Instance.IsValid(ProgressEffect))
		{
			EffectSystem.Instance.GetEffectActor(ProgressEffect).K2_AttachToComponent((USceneComponent?)(object)ActorComp.StaticMesh, FNameUtil.NONE, (EAttachmentRule)2, (EAttachmentRule)1, (EAttachmentRule)0, bWeldSimulatedBodies: true);
		}
		ItemData.DropState = EDropStateType.DownStill;
	}

	protected void CheckDropRotation(float deltaTime)
	{
		if (ItemData.RotationProtectTime > 0f)
		{
			ItemData.RotationProtectTime -= deltaTime;
			if (ItemData.RotationProtectTime <= 0f)
			{
				((UPrimitiveComponent)ActorComp.StaticMesh).SetConstraintMode((EDOFMode)0);
			}
		}
	}

	private void DownStillProcess(float deltaSeconds)
	{
		if (ItemData.AdsorptionType == EDropAdsorptionType.Manual)
		{
			ItemData.DropState = EDropStateType.WaitToManualPickUp;
			return;
		}
		ItemData.AdsorptionProtectTime -= deltaSeconds;
		if (!(ItemData.AdsorptionProtectTime > 0f))
		{
			CreateAutoAttachEffect();
			ItemData.DropState = EDropStateType.AutoAttach;
		}
	}

	private void AutoAttachProcess(float deltaTimes)
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		ItemData.AdsorptionTime += deltaTimes;
		int maxAdsorption = RewardConfig.Instance.GetMaxAdsorption();
		if (ItemData.AdsorptionTime > (float)maxAdsorption)
		{
			ExecuteAutoPickup();
			return;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null)
		{
			Vector tempVector = TempVector;
			Vector commonTempVector = MathUtils.Instance.CommonTempVector;
			commonTempVector.FromUeVector(baseCharacter.CharacterActorComponent.ActorLocationProxy);
			commonTempVector.Subtraction(ActorComp.ActorLocationProxy, tempVector);
			double num = tempVector.SizeSquared();
			int pickUpInBagRange = RewardConfig.Instance.GetPickUpInBagRange();
			if (num < Math.Pow(pickUpInBagRange, 2.0))
			{
				ExecuteAutoPickup();
			}
			else if (num > Math.Pow(ItemData.StartSpeed * deltaTimes, 2.0))
			{
				tempVector.Normalize(9.99999993922529E-09);
				tempVector.MultiplyEqual((double)(ItemData.StartSpeed * deltaTimes));
				tempVector.AdditionEqual(ActorComp.ActorLocationProxy);
				UStaticMeshComponent staticMesh = ActorComp.StaticMesh;
				FVectorDouble val = tempVector.ToUeVector(false);
				((USceneComponent)staticMesh).K2_SetWorldLocation(FVectorDouble.op_Implicit(ref val), false, ref WorldGlobal.SweepHitResult, false);
				int dropItemAcceleration = RewardConfig.Instance.GetDropItemAcceleration();
				ItemData.StartSpeed += (float)dropItemAcceleration;
			}
		}
	}

	private void WaitToManualPickUpProcess(float deltaTimes)
	{
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null)
		{
			Vector tempVector = TempVector;
			Vector commonTempVector = MathUtils.Instance.CommonTempVector;
			commonTempVector.FromUeVector(baseCharacter.CharacterActorComponent.ActorLocationProxy);
			commonTempVector.Subtraction(ActorComp.ActorLocationProxy, tempVector);
			int dropItemPickUpRange = RewardConfig.Instance.GetDropItemPickUpRange();
			if (tempVector.SizeSquared() > Math.Pow(dropItemPickUpRange, 2.0))
			{
				ExecuteAutoPickup();
			}
		}
	}

	private bool CheckOutofProtectedHeight()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return false;
		}
		FVectorDouble actorLocation = baseCharacter.CharacterActorComponent.ActorLocation;
		int heightProtect = RewardConfig.Instance.GetHeightProtect();
		if (Math.Abs(actorLocation.Z - ActorComp.ActorLocationProxy.Z) < (double)heightProtect)
		{
			return false;
		}
		if (((USceneComponent)ActorComp.StaticMesh).GetComponentVelocity().Z > 0f)
		{
			return false;
		}
		return true;
	}

	private bool CheckIsUnderWater()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		FVector zeroVector = FVector.ZeroVector;
		FVector zeroVector2 = FVector.ZeroVector;
		ActorComp.Owner.GetActorBounds(false, ref zeroVector2, ref zeroVector, false);
		if (RewardModel.Instance.CheckWaterHit((IVector)(object)PreFrameLocation, (IVector)(object)actorLocationProxy, 10f, zeroVector.Size()))
		{
			ItemData.DropFinished = true;
			ItemData.DropState = EDropStateType.WaitToAutoPickUp;
			UStaticMeshComponent staticMesh = ActorComp.StaticMesh;
			((UPrimitiveComponent)staticMesh).SetCollisionEnabled((ECollisionEnabled)0);
			((UPrimitiveComponent)staticMesh).SetConstraintMode((EDOFMode)6);
			((UPrimitiveComponent)staticMesh).SetEnableGravity(false);
			((UPrimitiveComponent)staticMesh).SetSimulatePhysics(false);
			((UPrimitiveComponent)staticMesh).SetUseCCD(false, default(FName));
			return true;
		}
		return false;
	}

	public void DestroyWithEffect()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		DropItemData? itemData = ItemData;
		if (itemData != null && itemData.ItemType == InventoryDefine.EItemDataType.HonamiStoryItem)
		{
			((EntityComponent)this).Entity.GetComponent<SceneItemStateComponent>().HandleDestroyState();
			return;
		}
		((UPrimitiveComponent)ActorComp.StaticMesh).SetCollisionEnabled((ECollisionEnabled)0);
		InteractionModel.Instance.HandleInteractionHint(isOpen: false, ((ObjectBase)((EntityComponent)ActorComp).Entity).Id);
		if (EffectSystem.Instance.IsValid(ProgressEffect))
		{
			EffectSystem.Instance.StopEffectById(ProgressEffect, "[SceneItemDropItemComponent.DestroyWithEffect]", immediately: true);
			ProgressEffect = 0;
		}
		int id = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(ActorComp.ActorTransform), ItemData.DestroyEffectPath, "[SceneItemDropItemComponent.DestroyWithEffect]", new EffectContext(((ObjectBase)((EntityComponent)this).Entity).Id));
		EffectSystem.Instance.GetEffectActor(id).K2_AttachToComponent((USceneComponent?)(object)ActorComp.StaticMesh, FNameUtil.NONE, (EAttachmentRule)2, (EAttachmentRule)1, (EAttachmentRule)0, bWeldSimulatedBodies: true);
		AudioSystem.Instance.PostEvent("play_ui_fb_pickup");
		((EntityComponent)this).Entity.Disable("[SceneItemDropItemComponent.DestroyWithEffect] 播放销毁特效");
		CreatureController.Instance.DelayRemoveEntityFinished(((EntityComponent)this).Entity);
	}

	private void ExecuteAutoPickup()
	{
		ItemData.DropState = EDropStateType.WaitToAutoPickUp;
		RewardController.Instance.PickUpFightDrop(CreatureData.GetCreatureDataId(), CreatureData.GetPbDataId());
		ItemData.DropFinished = true;
	}

	private void OnOnSceneInteractionShowCompleted()
	{
		FixBornLocation();
	}

	public bool FixBornLocation()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		if (((baseCharacter != null) ? ((ACharacter)baseCharacter).CapsuleComponent : null) == null)
		{
			return false;
		}
		bool flag = CreatureController.Instance.CheckEnableEntityLog(OneOf<EEntityType, EntityHandle>.op_Implicit(CreatureData.GetEntityType()));
		(bool, Vector) tuple = FixActorLocation(-3060f, flag);
		if (tuple.Item1)
		{
			ActorComp?.SetActorLocation(tuple.Item2.ToUeVector(false), "SceneItemDropItemComponent.FixBornLocation");
			if (flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("CreatureDataId", CreatureData.GetCreatureDataId());
				buffer[1] = ("PbDataId", CreatureData.GetPbDataId());
				ref(string, object) reference = ref buffer[2];
				SceneItemActorComponent? actorComp = ActorComp;
				Nullable val;
				if (actorComp == null)
				{
					val = null;
				}
				else
				{
					AActor? owner = actorComp.Owner;
					val = ((owner != null) ? new Nullable(owner.K2_GetActorLocation()) : ((Nullable)null));
				}
				reference = ("K2_GetActorLocation", val);
				instance.Info((ELogModule)9, (ELogAuthor)19, "[SceneItemDropItemComponent.FixBornLocation] 实体地面修正:后", (ReadOnlySpan<(string, object)>)buffer);
			}
			return true;
		}
		return false;
	}

	private (bool, Vector?) FixActorLocation(float offset, bool showLog = true)
	{
		SceneItemActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureData.GetCreatureDataId());
			buffer[1] = ("PbDataId", CreatureData.GetPbDataId());
			instance.Error((ELogModule)9, (ELogAuthor)19, "[SceneItemDropItemComponent.FixBornLocation] ActorComp为空。", (ReadOnlySpan<(string, object)>)buffer);
			return (false, null);
		}
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		TraceElementModel.Instance.CommonStartLocation.Reset();
		TraceElementModel.Instance.CommonEndLocation.Reset();
		Vector commonStartLocation = TraceElementModel.Instance.CommonStartLocation;
		Vector commonEndLocation = TraceElementModel.Instance.CommonEndLocation;
		ActorComp.ActorUpProxy.Multiply(60.0, commonStartLocation);
		ActorComp.ActorUpProxy.Multiply((double)offset, commonEndLocation);
		commonStartLocation.AdditionEqual(actorLocationProxy);
		commonEndLocation.AdditionEqual(actorLocationProxy);
		return FixBornLocationInternal(actorLocationProxy, commonStartLocation, commonEndLocation, allowStartPenetrating: false, showLog);
	}

	protected (bool, Vector?) FixBornLocationInternal(Vector position, Vector start, Vector end, bool allowStartPenetrating, bool showLog = true)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		if (showLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureData.GetCreatureDataId());
			buffer[1] = ("PbDataId", CreatureData.GetPbDataId());
			ref(string, object) reference = ref buffer[2];
			SceneItemActorComponent? actorComp = ActorComp;
			Nullable val;
			if (actorComp == null)
			{
				val = null;
			}
			else
			{
				AActor? owner = actorComp.Owner;
				val = ((owner != null) ? new Nullable(owner.K2_GetActorLocation()) : ((Nullable)null));
			}
			reference = ("K2_GetActorLocation", val);
			buffer[3] = ("ActorLocationProxy", position);
			buffer[4] = ("InitLocation", CreatureData.GetInitLocation());
			buffer[5] = ("射线开始位置", start);
			buffer[6] = ("射线结束位置", end);
			instance.Info((ELogModule)9, (ELogAuthor)19, "[SceneItemDropItemComponent.FixBornLocation] 实体地面修正:前", (ReadOnlySpan<(string, object)>)buffer);
		}
		UTraceLineElement lineTrace = TraceElementModel.Instance.GetLineTrace();
		((UTraceBaseElement)lineTrace).WorldContextObject = (UObject)(object)ActorComp?.Owner;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)start);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)end);
		((UTraceBaseElement)lineTrace).ActorsToIgnore.Empty(true);
		foreach (AActor item2 in WorldModel.Instance.ActorsToIgnoreSet)
		{
			((UTraceBaseElement)lineTrace).ActorsToIgnore.Add(item2);
		}
		bool flag = TraceElementCommon.Instance.LineTrace(lineTrace, "SceneItemDropItemComponent_FixBornLocation");
		UKuroHitResult hitResult = ((UTraceBaseElement)lineTrace).HitResult;
		if (showLog)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
			buffer2[0] = ("CreatureDataId", CreatureData.GetCreatureDataId());
			buffer2[1] = ("PbDataId", CreatureData.GetPbDataId());
			buffer2[2] = ("isHit", flag);
			buffer2[3] = ("hitResult.bBlockingHit", hitResult.bBlockingHit);
			buffer2[4] = ("allowStartPenetrating", allowStartPenetrating);
			buffer2[5] = ("hitResult.bStartPenetrating", hitResult.bStartPenetrating);
			instance2.Info((ELogModule)9, (ELogAuthor)19, "[SceneItemDropItemComponent.FixBornLocation] 实体地面修正:检测地面结果", (ReadOnlySpan<(string, object)>)buffer2);
		}
		if (flag && hitResult.bBlockingHit)
		{
			if (!allowStartPenetrating && hitResult.bStartPenetrating)
			{
				return (false, null);
			}
			Vector commonHitLocation = TraceElementModel.Instance.CommonHitLocation;
			string text = "";
			int num = hitResult.Actors.Num();
			int num2 = -1;
			string item = "";
			TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)commonHitLocation);
			for (int i = 0; i < num; i++)
			{
				AActor val2 = hitResult.Actors.Get(i).Get();
				if (val2 == null || !((UnrealObject)val2).IsValid())
				{
					continue;
				}
				if (showLog)
				{
					text = text + ((UnrealUObject)val2).GetName() + ", ";
				}
				if (!(val2 is ACharacter))
				{
					if (!allowStartPenetrating && (double)hitResult.TimeArray.Get(i) < 1E-08)
					{
						if (showLog)
						{
							Log instance3 = Log.Instance;
							_003C_003Ey__InlineArray7<(string, object)> buffer3 = default;
							buffer3[0] = ("CreatureDataId", CreatureData.GetCreatureDataId());
							buffer3[1] = ("PbDataId", CreatureData.GetPbDataId());
							buffer3[2] = ("isHit", flag);
							buffer3[3] = ("hitResult.bBlockingHit", hitResult.bBlockingHit);
							buffer3[4] = ("allowStartPenetrating", allowStartPenetrating);
							buffer3[5] = ("hitResult.bStartPenetrating", hitResult.bStartPenetrating);
							buffer3[6] = ("hitResult.time", hitResult.TimeArray.Get(i));
							instance3.Info((ELogModule)9, (ELogAuthor)19, "[SceneItemDropItemComponent.FixBornLocation] 实体地面修正:起始碰撞", (ReadOnlySpan<(string, object)>)buffer3);
						}
						return (false, null);
					}
					num2 = i;
					item = ((UnrealUObject)val2).GetName();
					TraceElementCommon.Instance.GetHitLocation(hitResult, i, (IVector)(object)commonHitLocation);
					break;
				}
			}
			if (showLog)
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer4 = default;
				buffer4[0] = ("CreatureDataId", CreatureData.GetCreatureDataId());
				buffer4[1] = ("PbDataId", CreatureData.GetPbDataId());
				buffer4[2] = ("Actors", text);
				buffer4[3] = ("HitLocationIndex", num2);
				buffer4[4] = ("HitLocationName", item);
				buffer4[5] = ("经过修正的位置", commonHitLocation);
				instance4.Info((ELogModule)9, (ELogAuthor)19, "[SceneItemDropItemComponent.FixBornLocation] 实体地面修正:射线碰到地面", (ReadOnlySpan<(string, object)>)buffer4);
			}
			TraceElementModel.Instance.ClearLineTrace();
			return (true, commonHitLocation);
		}
		TraceElementModel.Instance.ClearLineTrace();
		return (false, null);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemDropItemComponent sceneItemDropItemComponent = (SceneItemDropItemComponent)(object)componentTemplate;
		if (sceneItemDropItemComponent.CreatureData == null)
		{
			CreatureData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureData), "CreatureData"))
		{
			return false;
		}
		if (sceneItemDropItemComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		DropDownIsStarted = sceneItemDropItemComponent.DropDownIsStarted;
		DropDownCanRun = sceneItemDropItemComponent.DropDownCanRun;
		ProgressEffect = sceneItemDropItemComponent.ProgressEffect;
		if (sceneItemDropItemComponent.ItemData == null)
		{
			ItemData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ItemData), "ItemData"))
		{
			return false;
		}
		if (sceneItemDropItemComponent.DropStateFunctionMap == null)
		{
			DropStateFunctionMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DropStateFunctionMap), "DropStateFunctionMap"))
		{
			return false;
		}
		if (sceneItemDropItemComponent.OnEntityDieAnimationEnd == null)
		{
			OnEntityDieAnimationEnd = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnEntityDieAnimationEnd), "OnEntityDieAnimationEnd"))
		{
			return false;
		}
		if (sceneItemDropItemComponent.DelayHandler == null)
		{
			DelayHandler = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DelayHandler), "DelayHandler"))
		{
			return false;
		}
		if (sceneItemDropItemComponent.PreFrameLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PreFrameLocation), "PreFrameLocation"))
		{
			return false;
		}
		return true;
	}

	static SceneItemDropItemComponent()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
