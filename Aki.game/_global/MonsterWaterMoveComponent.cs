using System;
using UnrealEngine;

public class MonsterWaterMoveComponent : EntityComponent
{
	private enum WaterState
	{
		OutWater,
		Middle,
		Bottom,
		Bubble
	}

	private sealed class WaterStateNode : StateBase<MonsterWaterMoveComponent, WaterState>
	{
		public WaterStateNode(MonsterWaterMoveComponent owner, WaterState state, StateMachine<MonsterWaterMoveComponent, WaterState> machine)
			: base(owner, state, machine)
		{
		}

		protected override void OnStart()
		{
			base.Owner.OnWaterStateTransition(base.State, base.State);
		}

		protected override void OnEnter(WaterState? lastState)
		{
			base.Owner.OnWaterStateTransition(lastState ?? base.State, base.State);
		}
	}

	private CharacterActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private bool ExtraAhead;

	private StateMachine<MonsterWaterMoveComponent, WaterState>? WaterStateMachine;

	private Nullable OriginalDefaultLandMovementMode;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CharacterActorComponent),
		typeof(BaseTagComponent)
	};

	public Nullable SafeWaterLocation { get; set; }

	public bool IsInWater
	{
		get
		{
			WaterState? waterState = WaterStateMachine?.CurrentState;
			if (waterState.HasValue)
			{
				WaterState valueOrDefault = waterState.GetValueOrDefault();
				if ((uint)(valueOrDefault - 1) <= 1u)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool IsInWaterMiddle
	{
		get
		{
			StateMachine<MonsterWaterMoveComponent, WaterState>? waterStateMachine = WaterStateMachine;
			if (waterStateMachine == null)
			{
				return false;
			}
			return waterStateMachine.CurrentState == WaterState.Middle;
		}
	}

	public bool IsInWaterBottom
	{
		get
		{
			StateMachine<MonsterWaterMoveComponent, WaterState>? waterStateMachine = WaterStateMachine;
			if (waterStateMachine == null)
			{
				return false;
			}
			return waterStateMachine.CurrentState == WaterState.Bottom;
		}
	}

	public bool IsInBubble
	{
		get
		{
			StateMachine<MonsterWaterMoveComponent, WaterState>? waterStateMachine = WaterStateMachine;
			if (waterStateMachine == null)
			{
				return false;
			}
			return waterStateMachine.CurrentState == WaterState.Bubble;
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (ActorComp == null || TagComp == null)
		{
			return false;
		}
		InitWaterStateMachine();
		if (MonsterDefine.WaterBottomTagId != 0)
		{
			TagComp.AddTagAddOrRemoveListener(MonsterDefine.WaterBottomTagId, OnWaterStateChanged);
		}
		if (MonsterDefine.WaterMiddleTagId != 0)
		{
			TagComp.AddTagAddOrRemoveListener(MonsterDefine.WaterMiddleTagId, OnWaterStateChanged);
		}
		if (MonsterDefine.WaterBubbleTagId != 0)
		{
			TagComp.AddTagAddOrRemoveListener(MonsterDefine.WaterBubbleTagId, OnWaterStateChanged);
		}
		return true;
	}

	protected override void OnActivate()
	{
		if (TagComp != null)
		{
			int initialWaterRuntimeTagId = MonsterDefine.GetInitialWaterRuntimeTagId(TagComp);
			if (TagComp.HasTag(MonsterDefine.WaterTagId))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId: ", CreatureModel.Instance.GetCreaturePbDataId(((ObjectBase)((EntityComponent)this).Entity).Id));
				buffer[1] = ("tag: ", TagComp.GetTagDebugStrings());
				instance.Error((ELogModule)35, (ELogAuthor)116, "[MonsterWaterMoveComponent] 出现非法初始tag", (ReadOnlySpan<(string, object)>)buffer);
			}
			if (initialWaterRuntimeTagId != 0 && !TagComp.HasTag(initialWaterRuntimeTagId))
			{
				TagComp.AddTag(initialWaterRuntimeTagId);
			}
		}
		RefreshWaterState();
	}

	protected override bool OnEnd()
	{
		if (TagComp != null)
		{
			if (MonsterDefine.WaterBottomTagId != 0)
			{
				TagComp.RemoveTagAddOrRemoveListener(MonsterDefine.WaterBottomTagId, OnWaterStateChanged);
			}
			if (MonsterDefine.WaterMiddleTagId != 0)
			{
				TagComp.RemoveTagAddOrRemoveListener(MonsterDefine.WaterMiddleTagId, OnWaterStateChanged);
			}
			if (MonsterDefine.WaterBubbleTagId != 0)
			{
				TagComp.RemoveTagAddOrRemoveListener(MonsterDefine.WaterBubbleTagId, OnWaterStateChanged);
			}
		}
		ClearWaterStateMachine();
		SafeWaterLocation = null;
		ExtraAhead = false;
		ActorComp = null;
		TagComp = null;
		return true;
	}

	public void Apply3DMoveInput(ECharMoveState moveState, FVectorDouble moveDirect, in FVectorDouble faceDirect, float turnSpeed, float waterSurfaceMargin = 0f)
	{
		if (ActorComp != null && ((EntityComponent)ActorComp).Valid)
		{
			if (!AiWaterHelper.TryClampMoveDirection(ActorComp, ref moveDirect, waterSurfaceMargin, allowReturnToSafePoint: true, ExtraAhead))
			{
				ExtraAhead = true;
				AiControllerLibrary.Set3DMoveFace(ActorComp, in faceDirect, turnSpeed);
				StopMoveAtWaterBoundary();
			}
			else
			{
				ExtraAhead = false;
				AiControllerLibrary.Apply3DMoveState(ActorComp, moveState, onlyIfStateChanged: true);
				AiControllerLibrary.Set3DMoveInputAndFace(ActorComp, in moveDirect, in faceDirect, turnSpeed);
			}
		}
	}

	private void StopMoveAtWaterBoundary()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		BaseMoveComponent moveComp = ActorComp.MoveComp;
		moveComp?.StopMoveToLocation("AiWaterHelper.StopMoveAtWaterBoundary");
		ActorComp.ClearInput();
		BaseUnifiedStateComponent component = ((EntityComponent)ActorComp).Entity.GetComponent<BaseUnifiedStateComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			goto IL_006c;
		}
		switch (component.MoveState)
		{
		case ECharMoveState.Walk:
		case ECharMoveState.Run:
		case ECharMoveState.Sprint:
			break;
		default:
			goto IL_006c;
		}
		bool flag = true;
		goto IL_006e;
		IL_006c:
		flag = false;
		goto IL_006e;
		IL_006e:
		if (flag)
		{
			component.SetMoveState(ECharMoveState.Stand);
		}
		if (moveComp != null)
		{
			moveComp.SetForceSpeed((IVector)(object)FVectorDouble.ZeroVector);
		}
		else
		{
			ActorComp.SetActorVelocity(Vector.op_Implicit(FVectorDouble.ZeroVector));
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null && ((EntityComponent)ActorComp).Valid && IsInWater)
		{
			FVectorDouble point = ActorComp.ActorLocation;
			if (AiWaterHelper.TryGetCenterBounds(ActorComp, in point, 0f, out var minZ, out var maxZ))
			{
				point.Z = MathUtils.Instance.Clamp(point.Z, minZ, maxZ);
				SafeWaterLocation = point;
			}
		}
	}

	internal bool TryGetUnderwaterState(out bool underwater)
	{
		if (TagComp != null)
		{
			StateMachine<MonsterWaterMoveComponent, WaterState>? waterStateMachine = WaterStateMachine;
			if (waterStateMachine != null && waterStateMachine.IsStarted)
			{
				underwater = IsInWater;
				return true;
			}
		}
		underwater = false;
		return false;
	}

	private void NotifyUnderwaterStateChanged()
	{
		if (TryGetUnderwaterState(out var underwater))
		{
			((EntityComponent)this).Entity.GetComponent<BaseAudioComponent>()?.OnUnderwaterStateChanged(underwater);
		}
	}

	private void InitWaterStateMachine()
	{
		StateMachine<MonsterWaterMoveComponent, WaterState> val = new StateMachine<MonsterWaterMoveComponent, WaterState>(this, (Action<WaterState, WaterState>)null);
		val.AddState<WaterStateNode>(WaterState.OutWater, (IEntityArgs)null);
		val.AddState<WaterStateNode>(WaterState.Middle, (IEntityArgs)null);
		val.AddState<WaterStateNode>(WaterState.Bottom, (IEntityArgs)null);
		val.AddState<WaterStateNode>(WaterState.Bubble, (IEntityArgs)null);
		WaterStateMachine = val;
	}

	private void ClearWaterStateMachine()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		UCharacterMovementComponent val = ((actorComp != null) ? ((ACharacter)actorComp.Actor).CharacterMovement : null);
		if (val != null && OriginalDefaultLandMovementMode.HasValue)
		{
			val.DefaultLandMovementMode = TEnumAsByte<EMovementMode>.op_Implicit(OriginalDefaultLandMovementMode.Value);
		}
		OriginalDefaultLandMovementMode = null;
		WaterStateMachine?.Destroy();
		WaterStateMachine = null;
	}

	private void OnWaterStateChanged(int tagId, bool tagExist)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Entity", CreatureModel.Instance.GetCreaturePbDataId(((ObjectBase)((EntityComponent)this).Entity).Id));
		buffer[1] = ("tagId", tagId);
		buffer[2] = ("exist", tagExist);
		instance.Info((ELogModule)85, (ELogAuthor)116, "[CharacterWaterMoveComponent] tag 变化", (ReadOnlySpan<(string, object)>)buffer);
		RefreshWaterState();
	}

	private bool HasWaterTag(int tagId)
	{
		if (tagId != 0 && TagComp != null)
		{
			return TagComp.HasTag(tagId);
		}
		return false;
	}

	private WaterState ResolveWaterState()
	{
		if (HasWaterTag(MonsterDefine.WaterBubbleTagId))
		{
			return WaterState.Bubble;
		}
		if (HasWaterTag(MonsterDefine.WaterBottomTagId))
		{
			return WaterState.Bottom;
		}
		if (!HasWaterTag(MonsterDefine.WaterMiddleTagId))
		{
			return WaterState.OutWater;
		}
		return WaterState.Middle;
	}

	private void RefreshWaterState()
	{
		StateMachine<MonsterWaterMoveComponent, WaterState> waterStateMachine = WaterStateMachine;
		if (waterStateMachine != null)
		{
			WaterState waterState = ResolveWaterState();
			if (!waterStateMachine.IsStarted)
			{
				waterStateMachine.Start(waterState);
			}
			else if (waterStateMachine.CurrentState != waterState)
			{
				waterStateMachine.Switch(waterState);
			}
			NotifyUnderwaterStateChanged();
		}
	}

	private void OnWaterStateTransition(WaterState previous, WaterState next)
	{
		SafeWaterLocation = null;
		ExtraAhead = false;
		ApplyMovementMode(previous, next);
	}

	private void ApplyMovementMode(WaterState previous, WaterState next)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Invalid comparison between Unknown and I4
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Invalid comparison between Unknown and I4
		TsBaseCharacter tsBaseCharacter = ActorComp?.Actor;
		UCharacterMovementComponent val = ((tsBaseCharacter != null) ? ((ACharacter)tsBaseCharacter).CharacterMovement : null);
		if (tsBaseCharacter == null || val == null)
		{
			return;
		}
		if (next != WaterState.OutWater)
		{
			EMovementMode valueOrDefault = OriginalDefaultLandMovementMode.GetValueOrDefault();
			if (!OriginalDefaultLandMovementMode.HasValue)
			{
				valueOrDefault = TEnumAsByte<EMovementMode>.op_Implicit(val.DefaultLandMovementMode);
				OriginalDefaultLandMovementMode = valueOrDefault;
			}
			val.DefaultLandMovementMode = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)((next != WaterState.Middle) ? 1 : 5));
		}
		else if (OriginalDefaultLandMovementMode.HasValue)
		{
			val.DefaultLandMovementMode = TEnumAsByte<EMovementMode>.op_Implicit(OriginalDefaultLandMovementMode.Value);
			OriginalDefaultLandMovementMode = null;
		}
		bool flag = (uint)(previous - 1) <= 2u;
		bool flag2 = flag;
		EMovementMode val2 = TEnumAsByte<EMovementMode>.op_Implicit(val.MovementMode);
		flag = val2 - 1 <= 2;
		bool flag3 = flag;
		switch (next)
		{
		case WaterState.Middle:
			if ((int)val2 != 5)
			{
				tsBaseCharacter.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)5,
					Context = "[MonsterWaterMoveComponent.水中→飞行]"
				});
			}
			break;
		case WaterState.Bottom:
			if (!flag3)
			{
				tsBaseCharacter.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)1,
					Context = "[MonsterWaterMoveComponent.水底→行走]"
				});
			}
			break;
		case WaterState.Bubble:
			if (flag3)
			{
				break;
			}
			goto IL_014f;
		case WaterState.OutWater:
			{
				if (!flag2 || !(TEnumAsByte<EMovementMode>.op_Implicit(val2) != val.DefaultLandMovementMode) || (int)val2 == 3)
				{
					break;
				}
				goto IL_014f;
			}
			IL_014f:
			tsBaseCharacter.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)3,
				Context = "[MonsterWaterMoveComponent.离开水域→下落]"
			});
			break;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MonsterWaterMoveComponent monsterWaterMoveComponent = (MonsterWaterMoveComponent)(object)componentTemplate;
		if (monsterWaterMoveComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (monsterWaterMoveComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		ExtraAhead = monsterWaterMoveComponent.ExtraAhead;
		SafeWaterLocation = monsterWaterMoveComponent.SafeWaterLocation;
		if (monsterWaterMoveComponent.WaterStateMachine == null)
		{
			WaterStateMachine = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaterStateMachine), "WaterStateMachine"))
		{
			return false;
		}
		OriginalDefaultLandMovementMode = monsterWaterMoveComponent.OriginalDefaultLandMovementMode;
		return true;
	}
}
