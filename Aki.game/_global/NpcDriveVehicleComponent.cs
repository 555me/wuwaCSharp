using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter.GameplayABP;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using UnrealEngine;

public class NpcDriveVehicleComponent : CharacterDriveVehicleComponent
{
	private const int DRIVE_MONTAGE_DEFAULT_OFFSET_X = 35;

	private const string VEHICLE_PB = "VehiclePassengerComponentPb";

	protected CommonNpcPerformComponent? NpcPerformComp;

	protected CharacterAnimationComponent? AnimComp;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		if (!base.OnStart())
		{
			return false;
		}
		NpcPerformComp = ((EntityComponent)this).Entity.GetComponent<CommonNpcPerformComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		return true;
	}

	protected override void OnActivate()
	{
		CommonNpcPerformComponent? npcPerformComp = NpcPerformComp;
		if (npcPerformComp == null || !npcPerformComp.IsBaseRoleNpc)
		{
			AttachOffset.Set(35.0, 0.0, 0.0);
		}
		((EntityComponent)this).OnActivate();
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		EntityComponentPb? valueOrDefault = component.ComponentDataMap.GetValueOrDefault("VehiclePassengerComponentPb");
		VehiclePassengerComponentPb val = ((valueOrDefault != null) ? valueOrDefault.VehiclePassengerComponentPb : null);
		if (val != null)
		{
			EntityVehicleInfo entityVehicleInfo = new EntityVehicleInfo();
			entityVehicleInfo.EntityCreatureId = component.GetCreatureDataId();
			entityVehicleInfo.VehicleCreatureId = MathUtils.Instance.LongToNumber(val.VehicleId);
			entityVehicleInfo.Seat = val.SeatId;
			VehicleController.Instance.VehicleUpdateEntity(entityVehicleInfo);
		}
	}

	protected override void PostEnterVehiclePerform(VehiclePassengerInfo info)
	{
		base.PostEnterVehiclePerform(info);
		NpcPerformComp?.OnEnterVehicle();
	}

	protected override void LeaveVehiclePerform(VehiclePassengerInfo info)
	{
		NpcPerformComp?.OnLeaveVehicle();
		base.LeaveVehiclePerform(info);
	}

	protected override void RegisterExtraFollow(VehiclePassengerInfo info)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if ((int)VehicleType.GetValueOrDefault() != 5 && (int)VehicleType.GetValueOrDefault() != 7 && (int)VehicleType.GetValueOrDefault() != 9)
		{
			return;
		}
		EGameplayABPType? ueGameplayTypeFromVehicleType = GetUeGameplayTypeFromVehicleType(VehicleType.Value);
		if (!ueGameplayTypeFromVehicleType.HasValue)
		{
			return;
		}
		MoveComp.IsRegionMoveMode = true;
		CharacterLinkedAnimInstComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterLinkedAnimInstComponent>();
		if (component == null)
		{
			return;
		}
		component.SyncLinkGameplayAnimBlueprint(ueGameplayTypeFromVehicleType.Value);
		CharacterActorComponent? actorComp = ActorComp;
		object obj;
		if (actorComp == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter actor = actorComp.Actor;
			if (actor == null)
			{
				obj = null;
			}
			else
			{
				USkeletalMeshComponent mesh = ((ACharacter)actor).Mesh;
				obj = ((mesh != null) ? mesh.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_GAMEPLAY) : null);
			}
		}
		UKuroAnimInstance val = (UKuroAnimInstance)((obj is UKuroAnimInstance) ? obj : null);
		if (val == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("P_PbDataId", ActorComp?.CreatureData.GetPbDataId());
			ref(string, object) reference = ref buffer[1];
			Entity? vehicleEntity = info.VehicleEntity;
			reference = ("V_PbDataId", (vehicleEntity == null) ? ((int?)null) : vehicleEntity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
			buffer[2] = ("Type", VehicleType);
			instance.Error((ELogModule)243, (ELogAuthor)51, "NPC进入载具时无法获取GameplayABP实例", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Entity? vehicleEntity2 = info.VehicleEntity;
			VehicleAnimationComponent obj2 = ((vehicleEntity2 != null) ? vehicleEntity2.GetComponent<VehicleAnimationComponent>() : null);
			Entity? vehicleEntity3 = info.VehicleEntity;
			CharacterAnimationComponent characterAnimationComponent = ((vehicleEntity3 != null) ? vehicleEntity3.GetComponent<CharacterAnimationComponent>() : null);
			UAnimInstance val2 = obj2?.MainAnimInstance ?? characterAnimationComponent?.MainAnimInstance;
			if (((UnrealObject)val).IsValid() && val2 != null && ((UnrealObject)val2).IsValid())
			{
				val.RegisterExtraFollowOwnerAnimInstance(val2);
			}
		}
	}

	protected override void UnregisterExtraFollow(VehiclePassengerInfo info)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (((int)VehicleType.GetValueOrDefault() != 5 && (int)VehicleType.GetValueOrDefault() != 7 && (int)VehicleType.GetValueOrDefault() != 9) || !GetUeGameplayTypeFromVehicleType(VehicleType.Value).HasValue)
		{
			return;
		}
		MoveComp.IsRegionMoveMode = false;
		CharacterActorComponent? actorComp = ActorComp;
		object obj;
		if (actorComp == null)
		{
			obj = null;
		}
		else
		{
			TsBaseCharacter actor = actorComp.Actor;
			if (actor == null)
			{
				obj = null;
			}
			else
			{
				USkeletalMeshComponent mesh = ((ACharacter)actor).Mesh;
				obj = ((mesh != null) ? mesh.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_GAMEPLAY) : null);
			}
		}
		UKuroAnimInstance val = (UKuroAnimInstance)((obj is UKuroAnimInstance) ? obj : null);
		if (val != null)
		{
			if (((UnrealObject)val).IsValid())
			{
				val.RegisterExtraFollowOwnerAnimInstance((UAnimInstance)null);
			}
			CharacterLinkedAnimInstComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterLinkedAnimInstComponent>();
			if (!(!(EntityComponent)(object)component))
			{
				component.SyncLinkGameplayAnimBlueprint(EGameplayABPType.None);
			}
		}
	}

	protected override bool OnEnd()
	{
		long creatureDataId = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
		VehicleModel instance = VehicleModel.Instance;
		EntityVehicleInfo entityVehicleData = instance.GetEntityVehicleData(creatureDataId);
		if (entityVehicleData != null)
		{
			EntityVehicleInfo entityVehicleInfo = entityVehicleData.DeepCopy();
			entityVehicleInfo.Seat = -1;
			instance.PostUpdateVehicleEntityData(entityVehicleInfo);
		}
		return base.OnEnd();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		NpcDriveVehicleComponent npcDriveVehicleComponent = (NpcDriveVehicleComponent)(object)componentTemplate;
		if (npcDriveVehicleComponent.NpcPerformComp == null)
		{
			NpcPerformComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)NpcPerformComp), "NpcPerformComp"))
		{
			return false;
		}
		if (npcDriveVehicleComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		return true;
	}
}
