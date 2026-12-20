using System;
using System.Runtime.CompilerServices;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using Cysharp.Threading.Tasks;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyCatapultToTarget.TsAnimNotifyCatapultToTarget_C")]
public class TsAnimNotifyCatapultToTarget : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	[StaticVariableRuleIgnore]
	private static readonly Vector TmpPos = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpOffset = Vector.Create();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyCatapultToTarget.TsAnimNotifyCatapultToTarget_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_LocationOffset;

	private static int __PropertyOffset_Time;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector LocationOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationOffset), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Time
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Time);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Time) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override bool K2_Notify(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter { CharacterActorComponent: var characterActorComponent }))
		{
			return false;
		}
		Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		CharacterActionComponent characterActionComponent = ((val != null) ? val.GetComponent<CharacterActionComponent>() : null);
		if (characterActionComponent == null)
		{
			return false;
		}
		Vector val2 = ((val != null) ? val.GetComponent<CharacterExploreComponent>() : null)?.GetInteractingTargetLocation();
		if (val2 == null)
		{
			return false;
		}
		Vector tmpPos = TmpPos;
		tmpPos.DeepCopy(val2);
		Vector tmpOffset = TmpOffset;
		FVector locationOffset = LocationOffset;
		tmpOffset.FromUeVector(ref locationOffset);
		UniTaskExtensions.Forget<bool>(characterActionComponent.StartCatapultToTargetByTime(tmpPos, tmpOffset, Time));
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public override string GetNotifyName()
	{
		return "角色弹射到目标";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyCatapultToTarget.TsAnimNotifyCatapultToTarget_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyCatapultToTarget()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyCatapultToTarget(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyCatapultToTarget(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = ((UKuroAnimNotify)this).K2_Notify(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName());
	}
}
