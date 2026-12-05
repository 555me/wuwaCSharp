using System;
using System.Collections.Generic;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class CharacterFlowerFlyingComponent : EntityComponent
{
	private const int FOCUS_PITCH_LIMIT = 30;

	private const int FOCUS_YAW_LIMIT = 90;

	protected CharacterActorComponent? ActorComp;

	protected CharacterMoveComponent? MoveComponent;

	protected BaseTagComponent? TagComponent;

	protected CharacterInputComponent? InputComponent;

	public UKuroCustomMovementFlowerFlying? FlowerFlyingExtension;

	private int? selfDisableHandle;

	private readonly Rotator cameraRotator = new Rotator();

	private readonly Vector cameraForwardWorld = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector cameraForwardRelative = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector focusInput = Vector.Create(0.0, 0.0, 0.0);

	[StaticVariableRuleIgnore]
	private static readonly Type[] DisabledComponents = new Type[5]
	{
		typeof(CharacterSwimComponent),
		typeof(CharacterWalkOnWaterComponent),
		typeof(CharacterClimbComponent),
		typeof(CharacterGlideComponent),
		typeof(CharacterSlideComponent)
	};

	private readonly Dictionary<Type, int> disableHandles = new Dictionary<Type, int>();

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		MoveComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterMoveComponent>();
		TagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		InputComponent = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
		CharacterMoveComponent? moveComponent = MoveComponent;
		object obj;
		if (moveComponent == null)
		{
			obj = null;
		}
		else
		{
			UCharacterMovementComponent? characterMovement = moveComponent.CharacterMovement;
			obj = ((characterMovement != null) ? characterMovement.KuroRegisterCustomMovementExtension((byte)19, TSubclassOf<UKuroCustomMovementExtension>.op_Implicit(UKuroCustomMovementFlowerFlying.StaticClass()), false) : null);
		}
		FlowerFlyingExtension = (UKuroCustomMovementFlowerFlying?)((obj is UKuroCustomMovementFlowerFlying) ? obj : null);
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, (Delegate)new Action<int, EMovementMode, EMovementMode, byte, byte>(OnMovementModeChanged));
		RefreshSelfEnable();
		DisableRelatedComponents();
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, (Delegate)new Action<int, EMovementMode, EMovementMode, byte, byte>(OnMovementModeChanged));
		EnableRelatedComponents();
		ActorComp = null;
		MoveComponent = null;
		TagComponent = null;
		return true;
	}

	protected override void OnActivate()
	{
		CharacterConfigComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterConfigComponent>();
		if (component != null && FlowerFlyingExtension != null)
		{
			string customMovementDataTablePath = GetCustomMovementDataTablePath();
			if (customMovementDataTablePath == null)
			{
				Log.Instance.Error((ELogModule)83, (ELogAuthor)58, "[CharacterFlowerFlyingComponent] CustomMovementDataTable 无效，跳过配置注册", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				component.RegisterConfig(FlowerFlyingExtension.FlowerFlyingConfigHelper, (UObject?)(object)FlowerFlyingExtension, customMovementDataTablePath);
			}
		}
	}

	private string? GetCustomMovementDataTablePath()
	{
		TSoftObjectPtr<UDataTable> val = MoveComponent?.DefaultMovementDataReadonly?.CustomMovementDTMap.GetValueOrDefault((EKuroCustomMovementMode)19);
		if (val == (TSoftObjectPtr<UDataTable>)null)
		{
			return null;
		}
		return ((FSoftObjectPtr)val).ToAssetPathName();
	}

	protected override void OnEnable()
	{
		RefreshInput();
	}

	protected override void OnTick(float deltaTime)
	{
		RefreshInput();
	}

	private void RefreshInput()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (FlowerFlyingExtension != null)
		{
			if (IsInFocusMode() && !HasInput())
			{
				RefreshFocusInput();
				UKuroCustomMovementFlowerFlying? flowerFlyingExtension = FlowerFlyingExtension;
				FVectorDouble val = focusInput.ToUeVector(false);
				FVector val2 = FVectorDouble.op_Implicit(ref val);
				flowerFlyingExtension.SetDirectionInput(ref val2, true);
			}
			else
			{
				UKuroCustomMovementFlowerFlying? flowerFlyingExtension2 = FlowerFlyingExtension;
				FVectorDouble val = ActorComp.InputDirectProxy.ToUeVector(false);
				FVector val2 = FVectorDouble.op_Implicit(ref val);
				flowerFlyingExtension2.SetDirectionInput(ref val2, false);
			}
		}
	}

	private bool HasInput()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		FVector2D inputDeadZone = FlowerFlyingExtension.LocationParams.InputDeadZone;
		Vector inputDirectProxy = ActorComp.InputDirectProxy;
		if (!(Math.Abs(inputDirectProxy.X) > (double)inputDeadZone.X))
		{
			return Math.Abs(inputDirectProxy.Y) > (double)inputDeadZone.Y;
		}
		return true;
	}

	private bool IsInFocusMode()
	{
		return TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.花瓣飞行.专注模式"]) ?? false;
	}

	private void RefreshFocusInput()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.GetCameraRotation(cameraRotator);
		cameraRotator.Vector(cameraForwardWorld);
		ActorComp.ActorQuatProxy.UnRotateVector(cameraForwardWorld, cameraForwardRelative);
		Vector val = cameraForwardRelative;
		double angleByVector2D = MathUtils.Instance.GetAngleByVector2D((IVector)(object)val);
		double num = Math.Atan2(val.Z, Math.Sqrt(val.X * val.X + val.Y * val.Y)) * 57.295780181884766;
		FVector2D cameraPitchDeadZone = FlowerFlyingExtension.FocusParams.CameraPitchDeadZone;
		double num2 = ((num >= (double)cameraPitchDeadZone.X && num <= (double)cameraPitchDeadZone.Y) ? 0.0 : MathUtils.Instance.Clamp((num - (double)FlowerFlyingExtension.GetTargetPitchFirst()) / 30.0, -1.0, 1.0));
		double num3 = MathUtils.Instance.Clamp(angleByVector2D / 90.0, -1.0, 1.0);
		focusInput.Set(num2, num3, 0.0);
	}

	private void OnMovementModeChanged(int charId, EMovementMode prevMovementMode, EMovementMode newMovementMode, byte prevCustomMode, byte newCustomMode)
	{
		RefreshSelfEnable();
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
			return val.CustomMovementMode == 19;
		}
		return false;
	}

	private void RefreshSelfEnable()
	{
		bool flag = IsOwnMode();
		bool hasValue = selfDisableHandle.HasValue;
		if (flag & hasValue)
		{
			((EntityComponent)this).Enable(selfDisableHandle, "CharacterFlowerFlyingComponent自身进入喷射飞行模式");
			selfDisableHandle = null;
		}
		else if (!flag && !hasValue)
		{
			selfDisableHandle = ((EntityComponent)this).Disable("CharacterFlowerFlyingComponent自身离开喷射飞行模式");
		}
	}

	private void DisableRelatedComponents()
	{
		Type[] disabledComponents = DisabledComponents;
		foreach (Type type in disabledComponents)
		{
			EntityComponent component = ((EntityComponent)this).Entity.GetComponent(type);
			int? num = ((component != null) ? new int?(component.Disable("CharacterFlowerFlyingComponent")) : ((int?)null));
			if (num.HasValue)
			{
				disableHandles[type] = num.Value;
			}
		}
	}

	private void EnableRelatedComponents()
	{
		foreach (var (type2, value) in disableHandles)
		{
			EntityComponent component = ((EntityComponent)this).Entity.GetComponent(type2);
			if (component != null)
			{
				component.Enable((int?)value, "CharacterFlowerFlyingComponent");
			}
		}
		disableHandles.Clear();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterFlowerFlyingComponent characterFlowerFlyingComponent = (CharacterFlowerFlyingComponent)(object)componentTemplate;
		if (characterFlowerFlyingComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterFlowerFlyingComponent.MoveComponent == null)
		{
			MoveComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComponent), "MoveComponent"))
		{
			return false;
		}
		if (characterFlowerFlyingComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (characterFlowerFlyingComponent.InputComponent == null)
		{
			InputComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComponent), "InputComponent"))
		{
			return false;
		}
		if (characterFlowerFlyingComponent.FlowerFlyingExtension == null)
		{
			FlowerFlyingExtension = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FlowerFlyingExtension), "FlowerFlyingExtension"))
		{
			return false;
		}
		selfDisableHandle = characterFlowerFlyingComponent.selfDisableHandle;
		if (characterFlowerFlyingComponent.cameraRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)cameraRotator), "cameraRotator"))
		{
			return false;
		}
		if (characterFlowerFlyingComponent.cameraForwardWorld != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)cameraForwardWorld), "cameraForwardWorld"))
		{
			return false;
		}
		if (characterFlowerFlyingComponent.cameraForwardRelative != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)cameraForwardRelative), "cameraForwardRelative"))
		{
			return false;
		}
		if (characterFlowerFlyingComponent.focusInput != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)focusInput), "focusInput"))
		{
			return false;
		}
		if (characterFlowerFlyingComponent.disableHandles != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)disableHandles), "disableHandles"))
		{
			return false;
		}
		return true;
	}

	public CharacterFlowerFlyingComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}
}
