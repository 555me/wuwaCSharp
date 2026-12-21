using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class CharacterHoverComponent : EntityComponent, IMoveDebugToggle
{
	[StaticVariableRuleIgnore]
	private const float NEAR_GROUND_HEIGHT = 25f;

	[StaticVariableRuleIgnore]
	private const float LOW_ALTITUDE_HEIGHT = 500f;

	[StaticVariableRuleIgnore]
	private const float GROUND_DETECT_MARGIN = 1f;

	[StaticVariableRuleIgnore]
	private const int EXIT_MECHA_SKILL_ID = 800097;

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComponent;

	protected CharacterInputComponent? InputComponent;

	private BaseUnifiedStateComponent? UnifiedStateComp;

	private BaseTagComponent? TagComponent;

	private ITagTask? EnergyDepletedTagTask;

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

	private int LastVerticalDirection;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		MoveComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterMoveComponent>();
		InputComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterInputComponent>();
		UnifiedStateComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseUnifiedStateComponent>();
		TagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		EnergyDepletedTagTask = TagComponent.ListenForTagAddOrRemove(CharacterHoverComponentConstant.ENERGY_DEPLETED_TAG_ID, OnEnergyDepletedTagChanged);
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
			TryEnterHoverState();
		}
		RefreshSelfEnable();
		OnEnergyDepletedTagChanged(CharacterHoverComponentConstant.ENERGY_DEPLETED_TAG_ID, TagComponent.HasTag(CharacterHoverComponentConstant.ENERGY_DEPLETED_TAG_ID));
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
		EnergyDepletedTagTask?.EndTask();
		EnergyDepletedTagTask = null;
		SetNearGround(nearGround: false);
		SetLowAltitude(lowAltitude: false);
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
		SetLowAltitude(lowAltitude: false);
	}

	protected override void OnTick(float deltaTime)
	{
		if (IsOwnMode())
		{
			RefreshInput();
			RefreshGroundTags();
			return;
		}
		LastVerticalDirection = 0;
		SetNearGround(nearGround: false);
		SetLowAltitude(lowAltitude: false);
		if (IsFallingMode() && HasVerticalInput())
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent == null || !tagComponent.HasTag(CharacterHoverComponentConstant.HIT_STUN_TIME_TAG_ID))
			{
				TryEnterHoverState("CharacterHoverComponentFalling输入");
				RefreshInput();
			}
		}
	}

	private void RefreshGroundTags()
	{
		SetLowAltitude(CheckLowAltitude());
		SetNearGround(CheckNearGround());
	}

	private bool CheckNearGround()
	{
		return (MoveComponent?.GetHeightAboveGround(26f) ?? 26f) <= 25f;
	}

	public bool CheckLowAltitude()
	{
		if (MoveComponent == null)
		{
			return false;
		}
		float heightDetect = 501f;
		float heightAboveGround = MoveComponent.GetHeightAboveGround(heightDetect);
		float heightAboveWater = MoveComponent.GetHeightAboveWater(heightDetect);
		return Math.Min(heightAboveGround, heightAboveWater) <= 500f;
	}

	private void SetLowAltitude(bool lowAltitude)
	{
		SetTag(CharacterHoverComponentConstant.LOW_ALTITUDE_TAG_ID, lowAltitude);
	}

	private void SetNearGround(bool nearGround)
	{
		SetTag(CharacterHoverComponentConstant.NEAR_GROUND_TAG_ID, nearGround);
	}

	private void SetTag(int tagId, bool active)
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent == null || tagComponent.HasTag(tagId) != active)
		{
			if (active)
			{
				TagComponent?.AddTag(tagId);
			}
			else
			{
				TagComponent?.RemoveTag(tagId);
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
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (HoverExtension == null)
		{
			return;
		}
		Vector tmpDirection = TmpDirection;
		tmpDirection.DeepCopy(ActorComp.InputDirectProxy);
		int num = 0;
		if (InputComponent.IsJumpPressing)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent == null || !tagComponent.HasTag(MechaWaterComponent.WaterTagId))
			{
				BaseTagComponent? tagComponent2 = TagComponent;
				if (tagComponent2 == null || !tagComponent2.HasTag(CharacterHoverComponentConstant.LOW_ALTITUDE_TAG_ID))
				{
					BaseTagComponent? tagComponent3 = TagComponent;
					if (tagComponent3 != null && tagComponent3.HasTag(CharacterHoverComponentConstant.ENERGY_DEPLETED_TAG_ID))
					{
						goto IL_0081;
					}
				}
			}
			num++;
		}
		goto IL_0081;
		IL_0081:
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
			TryEnterHoverState();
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

	private bool IsJetFlightMode()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent val = MoveComponent?.CharacterMovement;
		Nullable val2 = ((val != null) ? new Nullable(val.MovementMode) : ((Nullable)null));
		TEnumAsByte<EMovementMode> val3 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6);
		if (val2.HasValue && val2.GetValueOrDefault() == val3)
		{
			return val.CustomMovementMode == 17;
		}
		return false;
	}

	private void OnEnergyDepletedTagChanged(int tagId, bool tagExist)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (!tagExist)
		{
			return;
		}
		if (!CheckLowAltitude())
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent == null || !tagComponent.HasTag(MechaWaterComponent.WaterTagId))
			{
				BaseTagComponent? tagComponent2 = TagComponent;
				if (tagComponent2 != null && tagComponent2.HasTag(MechaWaterComponent.WaterTagId))
				{
					return;
				}
				BaseTagComponent? tagComponent3 = TagComponent;
				if (tagComponent3 == null || !tagComponent3.HasTag(CharacterHoverComponentConstant.FORBID_EXIT_MECHA_TAG_ID))
				{
					CharacterSkillComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
					if (component != null)
					{
						UniTaskExtensions.Forget<bool>(component.BeginSkillAsync(800097, new SkillParam
						{
							Reason = "CharacterHoverComponent.OnEnergyDepletedTagChanged"
						}));
					}
				}
				if (IsOwnMode() || IsJetFlightMode())
				{
					EnterFallingState("CharacterHoverComponent能量耗尽且不处于低空");
				}
				return;
			}
		}
		if (!IsOwnMode())
		{
			EnterHoverState("CharacterHoverComponent能量耗尽且处于低空");
		}
	}

	public bool IsEnergyDepletedAndNotLowAltitude()
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(CharacterHoverComponentConstant.ENERGY_DEPLETED_TAG_ID))
		{
			return !CheckLowAltitude();
		}
		return false;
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

	public void TryEnterHoverState(string context = "CharacterHoverComponent")
	{
		if (IsEnergyDepletedAndNotLowAltitude())
		{
			EnterFallingState(context + "：能量耗尽且不处于低空");
		}
		else
		{
			EnterHoverState(context);
		}
	}

	private void EnterHoverState(string context)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 16,
			Context = context
		});
	}

	private void EnterFallingState(string context)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)3,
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
		if (characterHoverComponent.EnergyDepletedTagTask == null)
		{
			EnergyDepletedTagTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EnergyDepletedTagTask), "EnergyDepletedTagTask"))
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
		LastVerticalDirection = characterHoverComponent.LastVerticalDirection;
		return true;
	}
}
