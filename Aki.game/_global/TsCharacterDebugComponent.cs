using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Component/TsCharacterDebugComponent.TsCharacterDebugComponent_C")]
public class TsCharacterDebugComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public class NavigationErrorData
	{
		public Vector? Start;

		public Vector? End;

		public List<FVectorDouble>? Results;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetMovementDebug_FunctionParams
	{
		[FieldOffset(0)]
		public bool newDebug;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ActivateDebugSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public bool activate;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetDebugRiseEnable_FunctionParams
	{
		[FieldOffset(0)]
		public bool enable;
	}

	private const int JUMPED_TURN_SPEED_THREADHOLD = 100;

	private const int ACTIVE_DISTANCE = 5000;

	[StaticVariableRuleIgnore]
	private static Vector tmpVector = Vector.Create();

	public TsBaseCharacter? BaseChar;

	protected float OriginWalkableAngle;

	private bool DebugRiseModeOn;

	private List<Vector>? DebugPatrolPoints;

	private List<NavigationErrorData>? DebugNavigationErrorPaths;

	public bool NoTop;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Component/TsCharacterDebugComponent.TsCharacterDebugComponent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MaxFixSpeed;

	private static int __PropertyOffset_StaticInit;

	private static int __PropertyOffset_StaticAttrId;

	private static int __PropertyOffset_StaticAiId;

	private static int __PropertyOffset_DebugCreatureId;

	private static int __PropertyOffset_DebugEntityId;

	private static int __PropertyOffset_TestRiseSpeed;

	private static int __PropertyOffset_DebugInteractCount;

	private static int __PropertyOffset_BehaviorTree;

	private static int __PropertyOffset_PatrolSpline;

	private static int __PropertyOffset_EnterClimbTrace;

	private static int __PropertyOffset_VaultClimbTrace;

	private static int __PropertyOffset_UpArriveClimbTrace;

	private static int __PropertyOffset_ClimbingTrace;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxFixSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxFixSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxFixSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool StaticInit
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticInit);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticInit) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int StaticAttrId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticAttrId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticAttrId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string StaticAiId
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticAiId));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticAiId), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe long DebugCreatureId
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugCreatureId);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugCreatureId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int DebugEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugEntityId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	protected unsafe float TestRiseSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TestRiseSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TestRiseSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int DebugInteractCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugInteractCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugInteractCount) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UBehaviorTree? BehaviorTree
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBehaviorTree>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BehaviorTree));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BehaviorTree), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AActor? PatrolSpline
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PatrolSpline));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PatrolSpline), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe TEnumAsByte<EDrawDebugTrace> EnterClimbTrace
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EDrawDebugTrace>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterClimbTrace));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterClimbTrace), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe TEnumAsByte<EDrawDebugTrace> VaultClimbTrace
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EDrawDebugTrace>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VaultClimbTrace));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VaultClimbTrace), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe TEnumAsByte<EDrawDebugTrace> UpArriveClimbTrace
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EDrawDebugTrace>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpArriveClimbTrace));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpArriveClimbTrace), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe TEnumAsByte<EDrawDebugTrace> ClimbingTrace
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EDrawDebugTrace>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClimbingTrace));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ClimbingTrace), value);
		}
	}

	public void Destroy()
	{
		BaseChar = null;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetMovementDebug(bool newDebug)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterDebugComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetMovementDebug"), StaticClass(), ref num, ref num2))
		{
			SetMovementDebug_Implementation(newDebug);
			return;
		}
		__SetMovementDebug_FunctionParams* ptr = (__SetMovementDebug_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->newDebug = newDebug;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetMovementDebug_Implementation(bool newDebug)
	{
		((EntityComponent)BaseChar.CharacterActorComponent).Entity.GetComponent<ActorDebugMovementComponent>().SetDebug(newDebug);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeEnterClimbTrace()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterDebugComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeEnterClimbTrace"), StaticClass(), ref num, ref num2))
		{
			ChangeEnterClimbTrace_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeEnterClimbTrace_Implementation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		EDrawDebugTrace val = TEnumAsByte<EDrawDebugTrace>.op_Implicit(EnterClimbTrace);
		if ((int)val != 0)
		{
			if ((int)val == 1)
			{
				EnterClimbTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit((EDrawDebugTrace)2);
			}
			else
			{
				EnterClimbTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit((EDrawDebugTrace)0);
			}
		}
		else
		{
			EnterClimbTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit((EDrawDebugTrace)1);
		}
		((EntityComponent)BaseChar.CharacterActorComponent).Entity.GetComponent<CharacterClimbComponent>().UpdateClimbDebug();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeVaultClimbTrace()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterDebugComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeVaultClimbTrace"), StaticClass(), ref num, ref num2))
		{
			ChangeVaultClimbTrace_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeVaultClimbTrace_Implementation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		EDrawDebugTrace val = TEnumAsByte<EDrawDebugTrace>.op_Implicit(VaultClimbTrace);
		if ((int)val != 0)
		{
			if ((int)val == 1)
			{
				VaultClimbTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit((EDrawDebugTrace)2);
			}
			else
			{
				VaultClimbTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit((EDrawDebugTrace)0);
			}
		}
		else
		{
			VaultClimbTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit((EDrawDebugTrace)1);
		}
		((EntityComponent)BaseChar.CharacterActorComponent).Entity.GetComponent<CharacterClimbComponent>().UpdateClimbDebug();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeUpArriveClimbTrace()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterDebugComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeUpArriveClimbTrace"), StaticClass(), ref num, ref num2))
		{
			ChangeUpArriveClimbTrace_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeUpArriveClimbTrace_Implementation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		EDrawDebugTrace val = TEnumAsByte<EDrawDebugTrace>.op_Implicit(UpArriveClimbTrace);
		if ((int)val != 0)
		{
			if ((int)val == 1)
			{
				UpArriveClimbTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit((EDrawDebugTrace)2);
			}
			else
			{
				UpArriveClimbTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit((EDrawDebugTrace)0);
			}
		}
		else
		{
			UpArriveClimbTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit((EDrawDebugTrace)1);
		}
		((EntityComponent)BaseChar.CharacterActorComponent).Entity.GetComponent<CharacterClimbComponent>().UpdateClimbDebug();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeClimbingTrace()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterDebugComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeClimbingTrace"), StaticClass(), ref num, ref num2))
		{
			ChangeClimbingTrace_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeClimbingTrace_Implementation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)TEnumAsByte<EDrawDebugTrace>.op_Implicit(ClimbingTrace) == 0)
		{
			ClimbingTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit((EDrawDebugTrace)1);
		}
		else
		{
			ClimbingTrace = TEnumAsByte<EDrawDebugTrace>.op_Implicit((EDrawDebugTrace)0);
		}
		((EntityComponent)BaseChar.CharacterActorComponent).Entity.GetComponent<CharacterClimbComponent>().UpdateClimbDebug();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ChangeNoTop()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterDebugComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ChangeNoTop"), StaticClass(), ref num, ref num2))
		{
			ChangeNoTop_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ChangeNoTop_Implementation()
	{
		NoTop = !NoTop;
		((EntityComponent)BaseChar.CharacterActorComponent).Entity.GetComponent<CharacterClimbComponent>().UpdateClimbDebug();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveBeginPlay()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterDebugComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveBeginPlay"), StaticClass(), ref num, ref num2))
		{
			ReceiveBeginPlay_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void ReceiveBeginPlay_Implementation()
	{
		AActor owner = ((UActorComponent)this).GetOwner();
		BaseChar = owner as TsBaseCharacter;
		if (BaseChar != null)
		{
			OriginWalkableAngle = ((ACharacter)BaseChar).CharacterMovement.K2_GetWalkableFloorAngle();
			DebugRiseModeOn = false;
			((UActorComponent)this).SetComponentTickEnabled(DebugRiseModeOn);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveTick(float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterDebugComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTick"), StaticClass(), ref num, ref num2))
		{
			ReceiveTick_Implementation(deltaSeconds);
			return;
		}
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveTick_FunctionParams)ptr).DeltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveTick_Implementation(float deltaSeconds)
	{
		DebugRising(deltaSeconds);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ActivateDebugSpeed(bool activate)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterDebugComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ActivateDebugSpeed"), StaticClass(), ref num, ref num2))
		{
			ActivateDebugSpeed_Implementation(activate);
			return;
		}
		__ActivateDebugSpeed_FunctionParams* ptr = (__ActivateDebugSpeed_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->activate = activate;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void ActivateDebugSpeed_Implementation(bool activate)
	{
		if (activate)
		{
			((ACharacter)BaseChar).CharacterMovement.SetWalkableFloorAngle(90f);
			if (MaxFixSpeed == 0f)
			{
				MaxFixSpeed = 5000f;
			}
		}
		else
		{
			((ACharacter)BaseChar).CharacterMovement.SetWalkableFloorAngle(OriginWalkableAngle);
			if (MaxFixSpeed != 0f)
			{
				MaxFixSpeed = 0f;
			}
		}
	}

	protected void DebugRising(float deltaSeconds)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (DebugRiseModeOn)
		{
			tmpVector.Reset();
			GravityUtils.Instance.AddZnInGravityForActor(BaseChar.CharacterActorComponent, tmpVector, TestRiseSpeed * deltaSeconds);
			BaseChar.CharacterActorComponent.AddActorWorldOffset(tmpVector.ToUeVector(false), "DebugRising", sweep: false);
			BaseChar.CharacterActorComponent.MoveComp.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void DebugDrawActivateArea()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterDebugComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("DebugDrawActivateArea"), StaticClass(), ref num, ref num2))
		{
			DebugDrawActivateArea_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void DebugDrawActivateArea_Implementation()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble actorLocation = BaseChar.CharacterActorComponent.ActorLocation;
		FVector val = FVectorDouble.op_Implicit(ref actorLocation);
		FVectorDouble val2 = new FVectorDouble(ref val);
		val2.Z += 100.0;
		UKismetSystemLibrary.D_DrawDebugCylinder((UObject)(object)this, actorLocation, val2, 5000f, 12, (Nullable)null, 0f, 0f);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetDebugRiseEnable(bool enable)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterDebugComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetDebugRiseEnable"), StaticClass(), ref num, ref num2))
		{
			SetDebugRiseEnable_Implementation(enable);
			return;
		}
		__SetDebugRiseEnable_FunctionParams* ptr = (__SetDebugRiseEnable_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->enable = enable;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetDebugRiseEnable_Implementation(bool enable)
	{
		if (DebugRiseModeOn != enable)
		{
			DebugRiseModeOn = enable;
			((UActorComponent)this).SetComponentTickEnabled(enable);
		}
	}

	public void SaveDebugPatrolPoint(FVector point)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SaveDebugPatrolPoint(Vector.Create((IVector)(object)point));
	}

	public void SaveDebugPatrolPoint(Vector point)
	{
		if (DebugPatrolPoints == null)
		{
			DebugPatrolPoints = new List<Vector>();
		}
		DebugPatrolPoints.Add(point);
	}

	public void ClearDebugPatrolPoints()
	{
		DebugPatrolPoints?.Clear();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void DrawDebugPatrolPoints()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterDebugComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("DrawDebugPatrolPoints"), StaticClass(), ref num, ref num2))
		{
			DrawDebugPatrolPoints_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void DrawDebugPatrolPoints_Implementation()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (DebugPatrolPoints != null && DebugPatrolPoints.Count != 0)
		{
			Vector val = DebugPatrolPoints[0];
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, val.ToUeVector(false), 18f, 12, (Nullable)ColorUtils.LinearCyan, 60f, 0f);
			int num = DebugPatrolPoints.Count - 1;
			for (int i = 1; i < num; i++)
			{
				Vector val2 = DebugPatrolPoints[i];
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, val2.ToUeVector(false), 6f, 4, (Nullable)ColorUtils.LinearGreen, 60f, 0f);
			}
			if (num > 0)
			{
				Vector val3 = DebugPatrolPoints[num];
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, val3.ToUeVector(false), 18f, 12, (Nullable)ColorUtils.LinearYellow, 60f, 0f);
			}
		}
	}

	public void SaveErrorNavigationPath(Vector start, Vector end, FVector[] results)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (DebugNavigationErrorPaths == null)
		{
			DebugNavigationErrorPaths = new List<NavigationErrorData>();
		}
		NavigationErrorData navigationErrorData = new NavigationErrorData();
		navigationErrorData.Start = Vector.Create((IVector)(object)start);
		navigationErrorData.End = Vector.Create((IVector)(object)end);
		navigationErrorData.Results = new List<FVectorDouble>();
		foreach (FVector val in results)
		{
			FVectorDouble item = new FVectorDouble();
			item.Set((double)val.X, (double)val.Y, (double)val.Z);
			navigationErrorData.Results.Add(item);
		}
		DebugNavigationErrorPaths.Add(navigationErrorData);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void DrawErrorNavigationPaths()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsCharacterDebugComponent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("DrawErrorNavigationPaths"), StaticClass(), ref num, ref num2))
		{
			DrawErrorNavigationPaths_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void DrawErrorNavigationPaths_Implementation()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (DebugNavigationErrorPaths == null)
		{
			return;
		}
		for (int i = 0; i < DebugNavigationErrorPaths.Count; i++)
		{
			NavigationErrorData navigationErrorData = DebugNavigationErrorPaths[i];
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, navigationErrorData.Start.ToUeVector(false), 18f, 12, (Nullable)ColorUtils.LinearCyan, 60f, 0f);
			if (navigationErrorData.Results != null)
			{
				for (int j = 0; j < navigationErrorData.Results.Count; j++)
				{
					FVectorDouble val = navigationErrorData.Results[j];
					UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, val, 6f, 4, (Nullable)ColorUtils.LinearRed, 60f, 0f);
				}
			}
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, navigationErrorData.End.ToUeVector(false), 18f, 12, (Nullable)ColorUtils.LinearYellow, 60f, 0f);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/Common/Blueprint/Component/TsCharacterDebugComponent.TsCharacterDebugComponent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsCharacterDebugComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsCharacterDebugComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsCharacterDebugComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_SetMovementDebug_Implementation(__SetMovementDebug_FunctionParams* __Params)
	{
		SetMovementDebug_Implementation(__Params->newDebug);
	}

	protected virtual void __CPPCALL_ChangeEnterClimbTrace_Implementation()
	{
		ChangeEnterClimbTrace_Implementation();
	}

	protected virtual void __CPPCALL_ChangeVaultClimbTrace_Implementation()
	{
		ChangeVaultClimbTrace_Implementation();
	}

	protected virtual void __CPPCALL_ChangeUpArriveClimbTrace_Implementation()
	{
		ChangeUpArriveClimbTrace_Implementation();
	}

	protected virtual void __CPPCALL_ChangeClimbingTrace_Implementation()
	{
		ChangeClimbingTrace_Implementation();
	}

	protected virtual void __CPPCALL_ChangeNoTop_Implementation()
	{
		ChangeNoTop_Implementation();
	}

	protected virtual void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		ReceiveBeginPlay_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveTick_Implementation(__ReceiveTick_FunctionParams* __Params)
	{
		ReceiveTick_Implementation(((__ReceiveTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected unsafe virtual void __CPPCALL_ActivateDebugSpeed_Implementation(__ActivateDebugSpeed_FunctionParams* __Params)
	{
		ActivateDebugSpeed_Implementation(__Params->activate);
	}

	protected virtual void __CPPCALL_DebugDrawActivateArea_Implementation()
	{
		DebugDrawActivateArea_Implementation();
	}

	protected unsafe virtual void __CPPCALL_SetDebugRiseEnable_Implementation(__SetDebugRiseEnable_FunctionParams* __Params)
	{
		SetDebugRiseEnable_Implementation(__Params->enable);
	}

	protected virtual void __CPPCALL_DrawDebugPatrolPoints_Implementation()
	{
		DrawDebugPatrolPoints_Implementation();
	}

	protected virtual void __CPPCALL_DrawErrorNavigationPaths_Implementation()
	{
		DrawErrorNavigationPaths_Implementation();
	}
}
