using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Teleport;
using UnrealEngine;

public class CharacterWalkOnAirComponent : EntityComponent
{
	private const int STRENGTH_THREADHOLD = 10;

	private const int FRAME_INTERNAL = 2;

	private const int BOX_LENGTH = 200;

	private const int SWITCH_DISTANCE_SQUARE = 22500;

	private static readonly FVectorDouble DefaultBoxExtent = new FVectorDouble(200.0, 200.0, 1.0);

	private CharacterActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private ITagTask? OnWalkOnAirTagNewOrRemove;

	private ITagTask? OnForegroundTagNewOrRemove;

	private ITagTask? OnSkillTagNewOrRemove;

	private bool IsActive;

	private bool IsWalkOnAir;

	private List<AActor> AirFloor = new List<AActor>();

	private List<UBoxComponent> BoxComp = new List<UBoxComponent>();

	private int ValidAirFloorIndex;

	private readonly Vector AirFloorPos = Vector.Create(0.0, 0.0, 0.0);

	private double AirFloorHeight;

	private TsBaseCharacter? BaseCharacter;

	private CharacterUnifiedStateComponent? StateComp;

	private int ChangeStateFrame;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		BaseCharacter = ActorComp.Actor;
		TagComp = component;
		CharacterMoveComponent component2 = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		if (component2 == null || !((EntityComponent)component2).Valid)
		{
			return false;
		}
		RegisterEvent();
		StateComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		return true;
	}

	private void RegisterEvent()
	{
		OnWalkOnAirTagNewOrRemove = TagComp.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.空中行走"], OnStateTagsChanged);
		OnForegroundTagNewOrRemove = TagComp.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"], OnForegroundTagsChanged);
		OnSkillTagNewOrRemove = TagComp.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"], OnDoSkill);
		EventSystem.Instance.AddWithTarget<ECharPositionState, ECharPositionState>(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, OnPositionStateChanged);
		EventSystem.Instance.AddWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnCharacterMovementModeChanged);
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
	}

	private void OnDoSkill(int tagId, bool tagExists)
	{
		if (tagExists && IsWalkOnAir)
		{
			SetIsWalkOnAir(bStart: false);
		}
	}

	private void UnregisterEvent()
	{
		OnWalkOnAirTagNewOrRemove?.EndTask();
		OnForegroundTagNewOrRemove?.EndTask();
		OnSkillTagNewOrRemove?.EndTask();
		EventSystem.Instance.RemoveWithTarget<ECharPositionState, ECharPositionState>(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, OnPositionStateChanged);
		EventSystem.Instance.RemoveWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnCharacterMovementModeChanged);
		EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
	}

	private void OnStateTagsChanged(int tagId, bool tagExists)
	{
		IsActive = tagExists;
		if (!IsActive)
		{
			SetIsWalkOnAir(bStart: false);
		}
	}

	private void OnForegroundTagsChanged(int tagId, bool tagExists)
	{
		if (!tagExists)
		{
			SetIsWalkOnAir(bStart: false);
		}
	}

	private void OnPositionStateChanged(ECharPositionState oldPositionState, ECharPositionState newPositionState)
	{
		if (newPositionState == ECharPositionState.Ground && IsWalkOnAir)
		{
			StateComp.SetPositionSubState(ECharPositionSubState.WalkOnAir);
		}
	}

	private void OnStateInherit(Entity other, bool notInheritMoveAndAnim)
	{
		if (other != null && ((ObjectBase)other).Valid)
		{
			IsActive = TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.空中行走"]);
			if (!IsActive)
			{
				SetIsWalkOnAir(bStart: false);
			}
		}
	}

	private void OnTeleportComplete(TeleportContext? teleportContext)
	{
		if (IsActive && IsWalkOnAir)
		{
			StateComp.SetPositionSubState(ECharPositionSubState.WalkOnAir);
		}
	}

	private void OnCharacterMovementModeChanged(int charId, EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		if (!IsActive || ChangeStateFrame >= Time.Instance.Frame)
		{
			return;
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台"]) && (int)prevMovementMode == 1 && (int)newMovementMode == 3 && !ActorComp.InputDirectProxy.IsNearlyZero(9.999999747378752E-05))
		{
			TsBaseCharacter? baseCharacter = BaseCharacter;
			if ((baseCharacter == null || !((ACharacter)baseCharacter).IsKuroForceFlying()) && !TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]) && FormationAttributeController.Instance.GetValue(EFormationAttributeId.Strength) > 10f)
			{
				CharacterUnifiedStateComponent? stateComp = StateComp;
				if (stateComp != null && stateComp.IsWalkMode)
				{
					CreateAirFloor();
					SetIsWalkOnAir(bStart: true);
					ChangeStateFrame = Time.Instance.Frame + 2;
					return;
				}
			}
		}
		if ((int)newMovementMode != 1)
		{
			SetIsWalkOnAir(bStart: false);
		}
	}

	private void CreateOneAirFloor(int index)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ActorSystem.Instance.Get(AActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
		if (val == null)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Move, ((EntityComponent)this).Entity, "空中行走创建地面失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UActorComponent val2 = val.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBoxComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
		UBoxComponent val3 = (UBoxComponent)(object)((val2 is UBoxComponent) ? val2 : null);
		val3.D_SetBoxExtent(DefaultBoxExtent, true);
		((UPrimitiveComponent)val3).SetCollisionObjectType(KuroCollisionChannel.WorldStaticIgnoreBullet);
		((UPrimitiveComponent)val3).SetCollisionResponseToAllChannels((ECollisionResponse)0);
		((UPrimitiveComponent)val3).SetCollisionResponseToChannel(KuroCollisionChannel.PawnPlayer, (ECollisionResponse)2);
		while (AirFloor.Count <= index)
		{
			AirFloor.Add(null);
		}
		AirFloor[index] = val;
		while (BoxComp.Count <= index)
		{
			BoxComp.Add(null);
		}
		BoxComp[index] = val3;
	}

	private void CreateAirFloor()
	{
		if (AirFloor.Count > 0)
		{
			return;
		}
		ValidAirFloorIndex = 0;
		CreateOneAirFloor(0);
		if (BoxComp.Count > 0)
		{
			UBoxComponent val = BoxComp[0];
			if (val != null)
			{
				((UPrimitiveComponent)val).SetCollisionEnabled((ECollisionEnabled)1);
			}
		}
		CreateOneAirFloor(1);
		if (BoxComp.Count > 1)
		{
			UBoxComponent val2 = BoxComp[1];
			if (val2 != null)
			{
				((UPrimitiveComponent)val2).SetCollisionEnabled((ECollisionEnabled)0);
			}
		}
	}

	private void SetIsWalkOnAir(bool bStart)
	{
		if (bStart == IsWalkOnAir)
		{
			if (bStart)
			{
				UpdateAirFloorPos();
			}
			return;
		}
		IsWalkOnAir = bStart;
		if (bStart)
		{
			UpdateAirFloorPos();
			if (ValidAirFloorIndex >= 0 && ValidAirFloorIndex < BoxComp.Count)
			{
				UBoxComponent val = BoxComp[ValidAirFloorIndex];
				if (val != null)
				{
					((UPrimitiveComponent)val).SetCollisionEnabled((ECollisionEnabled)1);
				}
			}
			StateComp.SetPositionSubState(ECharPositionSubState.WalkOnAir);
			return;
		}
		if (ValidAirFloorIndex >= 0 && ValidAirFloorIndex < BoxComp.Count)
		{
			UBoxComponent val2 = BoxComp[ValidAirFloorIndex];
			if (val2 != null)
			{
				((UPrimitiveComponent)val2).SetCollisionEnabled((ECollisionEnabled)0);
			}
		}
		StateComp.SetPositionSubState(ECharPositionSubState.None);
	}

	private void UpdateAirFloorPos(bool bUseRecordHeight = false)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		Vector floorLocation = ActorComp.FloorLocation;
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, floorLocation, 0.0 - DefaultBoxExtent.Z);
		AirFloorPos.DeepCopy(floorLocation);
		Vector gravityDirectForActor = GravityUtils.Instance.GetGravityDirectForActor(ActorComp);
		if (bUseRecordHeight)
		{
			double num = floorLocation.DotProduct(gravityDirectForActor);
			floorLocation.AdditionEqual(gravityDirectForActor.Multiply(AirFloorHeight - num, MathUtils.Instance.CommonTempVector));
		}
		else
		{
			AirFloorHeight = floorLocation.DotProduct(gravityDirectForActor);
		}
		FHitResult val = new FHitResult();
		if (ValidAirFloorIndex >= 0 && ValidAirFloorIndex < AirFloor.Count)
		{
			AActor val2 = AirFloor[ValidAirFloorIndex];
			if (val2 != null)
			{
				val2.D_K2_SetActorLocationAndRotation(floorLocation.ToUeVector(false), ActorComp.ActorRotation, false, ref val, false);
			}
		}
	}

	private void SwitchAirFloor()
	{
		if (ValidAirFloorIndex >= 0 && ValidAirFloorIndex < BoxComp.Count)
		{
			UBoxComponent val = BoxComp[ValidAirFloorIndex];
			if (val != null)
			{
				((UPrimitiveComponent)val).SetCollisionEnabled((ECollisionEnabled)0);
			}
		}
		ValidAirFloorIndex ^= 1;
		if (ValidAirFloorIndex >= 0 && ValidAirFloorIndex < BoxComp.Count)
		{
			UBoxComponent val2 = BoxComp[ValidAirFloorIndex];
			if (val2 != null)
			{
				((UPrimitiveComponent)val2).SetCollisionEnabled((ECollisionEnabled)1);
			}
		}
	}

	protected override void OnTick(float delta)
	{
		if (IsWalkOnAir)
		{
			if (Vector.DistSquared(AirFloorPos, ActorComp.FloorLocation) > 22500.0)
			{
				SwitchAirFloor();
				UpdateAirFloorPos(bUseRecordHeight: true);
			}
			if (ChangeStateFrame < Time.Instance.Frame && (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.行走"]) || FormationAttributeController.Instance.GetValue(EFormationAttributeId.Strength) <= 0f))
			{
				SetIsWalkOnAir(bStart: false);
				ChangeStateFrame = Time.Instance.Frame + 2;
			}
		}
	}

	protected override bool OnEnd()
	{
		UnregisterEvent();
		return true;
	}

	protected override bool OnClear()
	{
		foreach (AActor item in AirFloor)
		{
			ActorSystem.Instance.Put("OnClearWalkOnAir", item, (TClearFunction)null);
		}
		AirFloor.Clear();
		BoxComp.Clear();
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterWalkOnAirComponent characterWalkOnAirComponent = (CharacterWalkOnAirComponent)(object)componentTemplate;
		if (characterWalkOnAirComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterWalkOnAirComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterWalkOnAirComponent.OnWalkOnAirTagNewOrRemove == null)
		{
			OnWalkOnAirTagNewOrRemove = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnWalkOnAirTagNewOrRemove), "OnWalkOnAirTagNewOrRemove"))
		{
			return false;
		}
		if (characterWalkOnAirComponent.OnForegroundTagNewOrRemove == null)
		{
			OnForegroundTagNewOrRemove = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnForegroundTagNewOrRemove), "OnForegroundTagNewOrRemove"))
		{
			return false;
		}
		if (characterWalkOnAirComponent.OnSkillTagNewOrRemove == null)
		{
			OnSkillTagNewOrRemove = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnSkillTagNewOrRemove), "OnSkillTagNewOrRemove"))
		{
			return false;
		}
		IsActive = characterWalkOnAirComponent.IsActive;
		IsWalkOnAir = characterWalkOnAirComponent.IsWalkOnAir;
		if (characterWalkOnAirComponent.AirFloor == null)
		{
			AirFloor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AirFloor), "AirFloor"))
		{
			return false;
		}
		if (characterWalkOnAirComponent.BoxComp == null)
		{
			BoxComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BoxComp), "BoxComp"))
		{
			return false;
		}
		ValidAirFloorIndex = characterWalkOnAirComponent.ValidAirFloorIndex;
		if (characterWalkOnAirComponent.AirFloorPos != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AirFloorPos), "AirFloorPos"))
		{
			return false;
		}
		AirFloorHeight = characterWalkOnAirComponent.AirFloorHeight;
		if (characterWalkOnAirComponent.BaseCharacter == null)
		{
			BaseCharacter = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BaseCharacter), "BaseCharacter"))
		{
			return false;
		}
		if (characterWalkOnAirComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		ChangeStateFrame = characterWalkOnAirComponent.ChangeStateFrame;
		return true;
	}

	static CharacterWalkOnAirComponent()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
	}
}
