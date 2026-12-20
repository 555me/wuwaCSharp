using System;
using Aki.Game.NewWorld.Character.Common.Component.Move;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateBudClimbingLaunchRotation.TsAnimNotifyStateBudClimbingLaunchRotation_C")]
public class TsAnimNotifyStateBudClimbingLaunchRotation : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateBudClimbingLaunchRotation.TsAnimNotifyStateBudClimbingLaunchRotation_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		if (!(((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null) is TsBaseCharacter { CharacterActorComponent: { } characterActorComponent } tsBaseCharacter) || !((EntityComponent)characterActorComponent).Valid)
		{
			return false;
		}
		UCharacterMovementComponent characterMovement = ((ACharacter)tsBaseCharacter).CharacterMovement;
		if (characterMovement == null || characterMovement.MovementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6) || characterMovement.CustomMovementMode != 20)
		{
			return false;
		}
		UKuroCustomMovementBudClimbing val = ((EntityComponent)tsBaseCharacter.CharacterActorComponent).Entity.GetComponent<CharacterBudClimbingComponent>()?.BudClimbingExtension;
		if (val == null || !((UnrealObject)val).IsValid() || ((int)val.GetPhase() != 2 && (int)val.GetPhase() != 7))
		{
			return false;
		}
		val.SetEnableRotationFixInLaunch(true);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		if (!(((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null) is TsBaseCharacter { CharacterActorComponent: { } characterActorComponent } tsBaseCharacter) || !((EntityComponent)characterActorComponent).Valid)
		{
			return false;
		}
		UKuroCustomMovementBudClimbing val = ((EntityComponent)tsBaseCharacter.CharacterActorComponent).Entity.GetComponent<CharacterBudClimbingComponent>()?.BudClimbingExtension;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return false;
		}
		val.SetEnableRotationFixInLaunch(false);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override string GetNotifyName()
	{
		return "花苞攀爬启动逻辑旋转窗口";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateBudClimbingLaunchRotation.TsAnimNotifyStateBudClimbingLaunchRotation_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateBudClimbingLaunchRotation()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateBudClimbingLaunchRotation(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateBudClimbingLaunchRotation(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyBegin(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = ((UKuroAnimNotifyState)this).K2_NotifyEnd(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName());
	}
}
