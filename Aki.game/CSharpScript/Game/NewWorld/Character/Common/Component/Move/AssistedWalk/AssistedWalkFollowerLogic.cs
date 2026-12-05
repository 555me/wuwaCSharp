using System;
using AkiClient.Game.Aki.Character.BaseCharacter.GameplayABP;
using AkiClient.Game.Aki.Data.Level.AssistedWalk;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.AttachMove;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.AssistedWalk;

public class AssistedWalkFollowerLogic : AttachMoveLogic
{
	private Entity? Entity;

	private CharacterActorComponent? ActorComp;

	private BaseMoveComponent? MoveComp;

	private CharacterAnimationComponent? AnimComp;

	private UeMovementTickManageComponent? UeMovementComp;

	private UKuroAnimInstanceChar? AnimInstance;

	private int AssistedWalkTagId;

	private CharacterCustomActionComponent? LeaderActionComp;

	private SightLockMode LastSightLockMode;

	protected new AssistedWalkParams? Params
	{
		get
		{
			return base.Params as AssistedWalkParams;
		}
		set
		{
			base.Params = value;
		}
	}

	public override bool IsMoving()
	{
		return InState;
	}

	public override void StopMove()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		Action exitCallback = ExitCallback;
		ExitCallback = null;
		if (!InState)
		{
			ClearFollowerAssistedWalkTag();
			ClearFollowerComponents();
			exitCallback?.Invoke();
			return;
		}
		ActorComp?.ClearInput();
		if (ArePartnerComponentsAlive())
		{
			ResetFollowerState();
			WriteFollowerAnimLogicParams(entering: false);
		}
		AnimInstance = null;
		AssistedWalkUtils.Instance.RestoreSightLockMode(ActorComp, LastSightLockMode);
		LeaderActionComp?.AddCustomSetPlayerControl(forbid: false);
		LeaderActionComp = null;
		ClearFollowerAssistedWalkTag();
		base.StopMove();
		ClearFollowerComponents();
		exitCallback?.Invoke();
	}

	public override void Dispose()
	{
		StopMove();
	}

	public void StartHelpedAssistedWalkWithData(Entity entity, CharacterActorComponent leader, BP_AssistedWalkConfig_C data, Action? endCallback = null, bool waitAnim = true)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		if (InState)
		{
			StopMove();
		}
		InitComponents(entity);
		if (MoveComp == null || AnimComp == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			instance.Error((ELogModule)83, (ELogAuthor)43, "[AttachMove][AssistedWalk][Follower] Start 组件无效", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		PrepareAttachMove(entity, data, endCallback);
		if (InState)
		{
			Params = new AssistedWalkParams(data);
			AddTags(TagComp, Params.GameplayTagList);
			UAnimInstance? mainAnimInstance = AnimComp.MainAnimInstance;
			AnimInstance = (UKuroAnimInstanceChar?)(object)((mainAnimInstance is UKuroAnimInstanceChar) ? mainAnimInstance : null);
			WriteFollowerAnimLogicParams(entering: true, waitAnim);
			ApplyFollowerEnterState(leader);
			Entity entity2 = ((EntityComponent)leader).Entity;
			LeaderActionComp = ((entity2 != null) ? entity2.GetComponent<CharacterCustomActionComponent>() : null);
			AssistedWalkTagId = GameplayTagDefine.EGameplayTagId["角色.Common.地区运动状态.搀扶行走.被搀扶"];
			SetOnlyTag(TagComp, AssistedWalkTagId, add: true, "[AttachMove][AssistedWalk][Follower] Start");
			LastSightLockMode = AssistedWalkUtils.Instance.SaveAndDisableSightLockMode(ActorComp);
			Log instance2 = Log.Instance;
			(string, object) reference2 = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			instance2.Info((ELogModule)83, (ELogAuthor)43, "[AttachMove][AssistedWalk][Follower] StartMove", new ReadOnlySpan<(string, object)>(in reference2));
		}
	}

	private void ApplyFollowerEnterState(CharacterActorComponent leader)
	{
		if (leader == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			instance.Error((ELogModule)83, (ELogAuthor)43, "[AttachMove][AssistedWalk][Follower] ApplyFollowerEnterState 缺少 Leader", new ReadOnlySpan<(string, object)>(in reference));
		}
		else
		{
			ActorComp?.MoveComp?.MoveController.EnableAutoSync(30);
			MoveComp.IsRegionMoveMode = true;
			AnimComp.DisableHumanIk = true;
			Entity.GetComponent<CharacterLinkedAnimInstComponent>()?.SyncLinkGameplayAnimBlueprint(EGameplayABPType.AssistedWalk);
		}
	}

	private void ResetFollowerState()
	{
		ActorComp?.MoveComp?.MoveController.DisableAutoSync();
		if (MoveComp != null)
		{
			MoveComp.IsRegionMoveMode = false;
		}
		if (AnimComp != null)
		{
			AnimComp.DisableHumanIk = false;
		}
		Entity? entity = Entity;
		((entity != null) ? entity.GetComponent<CharacterLinkedAnimInstComponent>() : null)?.SyncLinkGameplayAnimBlueprint(EGameplayABPType.None);
	}

	private void WriteFollowerAnimLogicParams(bool entering, bool waitAnim = true)
	{
		UKuroAnimInstanceChar? animInstance = AnimInstance;
		UAbpLogicParams val = ((animInstance != null) ? animInstance.LogicParams : null);
		if (val != null)
		{
			val.bHelpedAssistedWalk = entering;
			val.bSkipEnterAssistedWalkAnim = entering && !waitAnim;
			val.AssistedWalkAnimRate = 1f;
			val.bInAssistedWalking = false;
		}
	}

	private void InitComponents(Entity entity)
	{
		Entity = entity;
		ActorComp = entity.GetComponent<CharacterActorComponent>();
		MoveComp = entity.GetComponent<BaseMoveComponent>();
		AnimComp = entity.GetComponent<CharacterAnimationComponent>();
		TagComp = entity.GetComponent<BaseTagComponent>();
		UeMovementComp = entity.GetComponent<UeMovementTickManageComponent>();
	}

	private void ClearFollowerAssistedWalkTag()
	{
		if (AssistedWalkTagId != 0)
		{
			SetOnlyTag(TagComp, AssistedWalkTagId, add: false, "[AttachMove][AssistedWalk][Follower] StopMove");
			AssistedWalkTagId = 0;
		}
	}

	private void ClearFollowerComponents()
	{
		Entity = null;
		ActorComp = null;
		MoveComp = null;
		AnimComp = null;
		UeMovementComp = null;
		AnimInstance = null;
		LeaderActionComp = null;
	}

	private bool ArePartnerComponentsAlive()
	{
		AssistedWalkUtils instance = AssistedWalkUtils.Instance;
		CharacterActorComponent? actorComp = ActorComp;
		bool[] array = new bool[4];
		UeMovementTickManageComponent? ueMovementComp = UeMovementComp;
		array[0] = ueMovementComp == null || ((EntityComponent)ueMovementComp).Valid;
		BaseMoveComponent? moveComp = MoveComp;
		array[1] = moveComp == null || ((EntityComponent)moveComp).Valid;
		CharacterAnimationComponent? animComp = AnimComp;
		array[2] = animComp == null || ((EntityComponent)animComp).Valid;
		BaseTagComponent? tagComp = TagComp;
		array[3] = tagComp == null || ((EntityComponent)tagComp).Valid;
		return instance.ArePartnerComponentsAlive("[AttachMove][AssistedWalk][Follower] 兄弟组件已销毁，跳过状态恢复", actorComp, array);
	}
}
