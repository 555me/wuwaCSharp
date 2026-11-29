using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using UnrealEngine;

public class CharacterHoverComponent : EntityComponent, IMoveDebugToggle
{
	[StaticVariableRuleIgnore]
	private const float NEAR_GROUND_TRACE_DISTANCE = 10f;

	[StaticVariableRuleIgnore]
	private const string NEAR_GROUND_PROFILE_KEY = "HoverNearGroundTrace";

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComponent;

	protected CharacterInputComponent? InputComponent;

	private BaseUnifiedStateComponent? UnifiedStateComp;

	private BaseTagComponent? TagComponent;

	private UKuroCustomMovementHover? HoverExtension;

	[StaticVariableRuleIgnore]
	private static readonly Type[] DisabledComponents = new Type[4]
	{
		typeof(CharacterSwimComponent),
		typeof(CharacterWalkOnWaterComponent),
		typeof(CharacterClimbComponent),
		typeof(CharacterGlideComponent)
	};

	private readonly Dictionary<Type, int> DisableHandles = new Dictionary<Type, int>();

	private int EnterHoverProcessId;

	private int? SelfDisableHandle;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpDirection = Vector.Create(0.0, 0.0, 0.0);

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpDirection2 = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector BlockNormal = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector TracePoint = Vector.Create(0.0, 0.0, 0.0);

	private UTraceSphereElement? GroundTrace;

	private bool IsNearGround;

	private int LastVerticalDirection;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		MoveComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterMoveComponent>();
		InputComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterInputComponent>();
		UnifiedStateComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseUnifiedStateComponent>();
		TagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		GroundTrace = new UTraceSphereElement();
		((UTraceBaseElement)GroundTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		((UTraceBaseElement)GroundTrace).bIsSingle = true;
		((UTraceBaseElement)GroundTrace).bIgnoreSelf = true;
		((UTraceBaseElement)GroundTrace).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		CharacterMoveComponent? moveComponent = MoveComponent;
		object obj;
		if (moveComponent == null)
		{
			obj = null;
		}
		else
		{
			UCharacterMovementComponent? characterMovement = moveComponent.CharacterMovement;
			obj = ((characterMovement != null) ? characterMovement.KuroRegisterCustomMovementExtension((byte)16, TSubclassOf<UKuroCustomMovementExtension>.op_Implicit(UKuroCustomMovementHover.StaticClass()), false) : null);
		}
		HoverExtension = (UKuroCustomMovementHover?)((obj is UKuroCustomMovementHover) ? obj : null);
		MoveComponent?.RegisterDebugToggle(this);
		DisableRelatedComponents();
		EventSystem.Instance.AddWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnMovementModeChanged);
		if (!IsAllowedMode())
		{
			EnterHoverState();
		}
		RefreshSelfEnable();
		return true;
	}

	protected override bool OnEnd()
	{
		LastVerticalDirection = 0;
		MoveComponent?.UnregisterDebugToggle(this);
		EventSystem.Instance.RemoveWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, OnMovementModeChanged);
		if (EnterHoverProcessId != 0)
		{
			TickProcessSystem.Instance.UnregisterTickProcess(EnterHoverProcessId);
			EnterHoverProcessId = 0;
		}
		EnableRelatedComponents();
		SetNearGround(nearGround: false);
		UTraceSphereElement? groundTrace = GroundTrace;
		if (groundTrace != null)
		{
			((UTraceBaseElement)groundTrace).Dispose();
		}
		GroundTrace = null;
		ActorComp = null;
		MoveComponent = null;
		InputComponent = null;
		UnifiedStateComp = null;
		TagComponent = null;
		return true;
	}

	public void SetMoveDebug(bool debugLog, bool debugDraw)
	{
		UKuroCustomMovementHover? hoverExtension = HoverExtension;
		if (hoverExtension != null && ((UnrealObject)hoverExtension).IsValid())
		{
			HoverExtension.bDebugLog = debugLog;
			HoverExtension.bDebugDraw = debugDraw;
		}
	}

	protected override void OnActivate()
	{
		CharacterConfigComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterConfigComponent>();
		if (component != null && HoverExtension != null)
		{
			string customMovementDataTablePath = CharacterConfigComponent.GetCustomMovementDataTablePath(MoveComponent, (EKuroCustomMovementMode)16);
			if (string.IsNullOrEmpty(customMovementDataTablePath))
			{
				Log.Instance.Warn((ELogModule)85, (ELogAuthor)6, "[CharacterHoverComponent] CustomMovmentDataTable 无效，仅初始化 ConfigHelper", default(ReadOnlySpan<(string, object)>));
			}
			component.RegisterConfig(HoverExtension.HoverConfigHelper, (UObject?)(object)HoverExtension, customMovementDataTablePath);
		}
	}

	protected override void OnEnable()
	{
		RefreshInput();
	}

	protected override void OnDisable(string reason)
	{
		LastVerticalDirection = 0;
		SetNearGround(nearGround: false);
	}

	protected override void OnTick(float deltaTime)
	{
		if (IsOwnMode())
		{
			RefreshInput();
			SetNearGround(CheckNearGround());
			return;
		}
		LastVerticalDirection = 0;
		SetNearGround(nearGround: false);
		if (IsFallingMode() && HasVerticalInput())
		{
			EnterHoverState("CharacterHoverComponentFalling输入");
			RefreshInput();
		}
	}

	private bool CheckNearGround()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent val = MoveComponent?.CharacterMovement;
		if (val == null)
		{
			return false;
		}
		Vector blockNormal = BlockNormal;
		FVector val2 = val.Kuro_GetBlockDirectWhenMove();
		blockNormal.FromUeVector(ref val2);
		if (GravityUtils.Instance.GetZnInGravityForActor(ActorComp, BlockNormal) > 0.0)
		{
			return true;
		}
		return TraceNearGround();
	}

	private bool TraceNearGround()
	{
		if (GroundTrace == null)
		{
			return false;
		}
		CharacterActorComponent actorComp = ActorComp;
		float scaledRadius = actorComp.ScaledRadius;
		TracePoint.DeepCopy(actorComp.ActorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(actorComp, TracePoint, scaledRadius - actorComp.ScaledHalfHeight);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)GroundTrace, (IVector)(object)TracePoint);
		GravityUtils.Instance.AddZnInGravityForActor(actorComp, TracePoint, -10.0);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)GroundTrace, (IVector)(object)TracePoint);
		GroundTrace.Radius = scaledRadius;
		return TraceElementCommon.Instance.SphereTrace(GroundTrace, "HoverNearGroundTrace");
	}

	private void SetNearGround(bool nearGround)
	{
		if (IsNearGround != nearGround)
		{
			IsNearGround = nearGround;
			if (nearGround)
			{
				TagComponent?.AddTag(CharacterHoverComponentConstant.NEAR_GROUND_TAG_ID);
			}
			else
			{
				TagComponent?.RemoveTag(CharacterHoverComponentConstant.NEAR_GROUND_TAG_ID);
			}
		}
	}

	private bool HasVerticalInput()
	{
		if (!InputComponent.IsJumpPressing)
		{
			return InputComponent.IsDropPressing;
		}
		return true;
	}

	private void RefreshInput()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (HoverExtension != null)
		{
			Vector tmpDirection = TmpDirection;
			tmpDirection.DeepCopy(ActorComp.InputDirectProxy);
			int num = 0;
			if (InputComponent.IsJumpPressing)
			{
				num++;
			}
			if (InputComponent.IsDropPressing)
			{
				num--;
			}
			if (num != 0 && MoveComponent != null)
			{
				MoveComponent.GravityUp.Multiply((double)num, TmpDirection2);
				tmpDirection.AdditionEqual(TmpDirection2);
			}
			UKuroCustomMovementHover? hoverExtension = HoverExtension;
			FVector val = tmpDirection.ToUeVectorOld();
			hoverExtension.SetDirectionInput(ref val);
			UKuroCustomMovementHover? hoverExtension2 = HoverExtension;
			FQuat val2 = ActorComp.InputQuatProxy.ToUeQuat();
			hoverExtension2.SetFacingInput(ref val2);
			if (IsOwnMode() && LastVerticalDirection != num)
			{
				LastVerticalDirection = num;
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharHoverVerticalDirectionChanged, num);
			}
		}
	}

	private void DisableRelatedComponents()
	{
		Type[] disabledComponents = DisabledComponents;
		foreach (Type type in disabledComponents)
		{
			EntityComponent component = ((EntityComponent)this).Entity.GetComponent(type);
			int? num = ((component != null) ? new int?(component.Disable("CharacterHoverComponent")) : ((int?)null));
			if (num.HasValue)
			{
				DisableHandles[type] = num.Value;
			}
		}
	}

	private void EnableRelatedComponents()
	{
		foreach (var (type2, value) in DisableHandles)
		{
			EntityComponent component = ((EntityComponent)this).Entity.GetComponent(type2);
			if (component != null)
			{
				component.Enable((int?)value, "CharacterHoverComponent");
			}
		}
		DisableHandles.Clear();
	}

	private bool IsAllowedMode()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent val = MoveComponent?.CharacterMovement;
		if (val == null)
		{
			return true;
		}
		if (val.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6))
		{
			return CharacterHoverComponentConstant.ALLOWED_CUSTOM_MOVEMENT_MODES.Contains(val.CustomMovementMode);
		}
		return CharacterHoverComponentConstant.ALLOWED_MOVEMENT_MODES.Contains(TEnumAsByte<EMovementMode>.op_Implicit(val.MovementMode));
	}

	private void OnMovementModeChanged(int charId, EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if ((int)newMovementMode != 6 || newCustomMode != 16)
		{
			LastVerticalDirection = 0;
		}
		RefreshSelfEnable();
		if (!(((int)newMovementMode == 6) ? CharacterHoverComponentConstant.ALLOWED_CUSTOM_MOVEMENT_MODES.Contains(newCustomMode) : CharacterHoverComponentConstant.ALLOWED_MOVEMENT_MODES.Contains(newMovementMode)) && EnterHoverProcessId == 0)
		{
			EnterHoverProcessId = TickProcessSystem.Instance.RegisterOnceTickProcess((ETickingGroup)5, true, (Action<float>)OnDeferredEnterHover);
		}
	}

	private void OnDeferredEnterHover(float deltaTime)
	{
		EnterHoverProcessId = 0;
		if (!IsAllowedMode())
		{
			EnterHoverState();
		}
	}

	private bool IsOwnMode()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent val = MoveComponent?.CharacterMovement;
		if (val == null)
		{
			return false;
		}
		if (val.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6))
		{
			return val.CustomMovementMode == 16;
		}
		return false;
	}

	private bool IsFallingMode()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent val = MoveComponent?.CharacterMovement;
		if (val == null)
		{
			return false;
		}
		return val.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)3);
	}

	private void RefreshSelfEnable()
	{
		bool flag = IsOwnMode() || IsFallingMode();
		bool hasValue = SelfDisableHandle.HasValue;
		if (flag & hasValue)
		{
			((EntityComponent)this).Enable(SelfDisableHandle, "CharacterHoverComponent自身进入Hover/Falling模式");
			SelfDisableHandle = null;
		}
		else if (!flag && !hasValue)
		{
			SelfDisableHandle = ((EntityComponent)this).Disable("CharacterHoverComponent自身离开Hover/Falling模式");
		}
	}

	public void EnterHoverState(string context = "CharacterHoverComponent")
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 16,
			Context = context
		});
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterHoverComponent characterHoverComponent = (CharacterHoverComponent)(object)componentTemplate;
		if (characterHoverComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterHoverComponent.MoveComponent == null)
		{
			MoveComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComponent), "MoveComponent"))
		{
			return false;
		}
		if (characterHoverComponent.InputComponent == null)
		{
			InputComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComponent), "InputComponent"))
		{
			return false;
		}
		if (characterHoverComponent.UnifiedStateComp == null)
		{
			UnifiedStateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComp), "UnifiedStateComp"))
		{
			return false;
		}
		if (characterHoverComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (characterHoverComponent.HoverExtension == null)
		{
			HoverExtension = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HoverExtension), "HoverExtension"))
		{
			return false;
		}
		if (characterHoverComponent.DisableHandles != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisableHandles), "DisableHandles"))
		{
			return false;
		}
		EnterHoverProcessId = characterHoverComponent.EnterHoverProcessId;
		SelfDisableHandle = characterHoverComponent.SelfDisableHandle;
		if (characterHoverComponent.BlockNormal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BlockNormal), "BlockNormal"))
		{
			return false;
		}
		if (characterHoverComponent.TracePoint != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TracePoint), "TracePoint"))
		{
			return false;
		}
		if (characterHoverComponent.GroundTrace == null)
		{
			GroundTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GroundTrace), "GroundTrace"))
		{
			return false;
		}
		IsNearGround = characterHoverComponent.IsNearGround;
		LastVerticalDirection = characterHoverComponent.LastVerticalDirection;
		return true;
	}
}
