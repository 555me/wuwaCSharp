using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_Condition.SCameraModifier_Condition")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCameraModifier_Condition : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_Condition.SCameraModifier_Condition";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ConditionType;

	internal static int __PropertyOffset_AnyTag;

	internal static int __PropertyOffset_TagToCheck;

	private FGameplayTagContainer? _TagToCheck;

	internal static int __PropertyOffset_ArmLengthMin;

	internal static int __PropertyOffset_ArmLengthMax;

	internal static int __PropertyOffset_LockTargetDeltaZMin;

	internal static int __PropertyOffset_LockTargetDeltaZMax;

	internal static int __PropertyOffset_LockTargetDeltaYawMin;

	internal static int __PropertyOffset_LockTargetDeltaYawMax;

	internal static int __PropertyOffset_LockTargetDeltaPitchMin;

	internal static int __PropertyOffset_LockTargetDeltaPitchMax;

	internal static int __PropertyOffset_Reverse;

	internal static int __PropertyOffset_MinLockDistance;

	internal static int __PropertyOffset_MaxLockDistance;

	internal static int __PropertyOffset_CameraTraceSocket;

	internal static int __PropertyOffset_CameraTraceRadius;

	internal static int __PropertyOffset_CameraTraceOffset;

	internal static int __PropertyOffset_CharacterDeltaYawMin;

	internal static int __PropertyOffset_CharacterDeltaYawMax;

	public unsafe TEnumAsByte<ECameraModifyConditionType> ConditionType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECameraModifyConditionType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConditionType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConditionType), value);
		}
	}

	public unsafe bool AnyTag
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnyTag);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnyTag) = value;
		}
	}

	public FGameplayTagContainer TagToCheck
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected Obj, but got Unknown
			//IL_0035: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _TagToCheck;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_TagToCheck, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
				FGameplayTagContainer val2 = val;
				_TagToCheck = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TagToCheck, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float ArmLengthMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthMin) = value;
		}
	}

	public unsafe float ArmLengthMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthMax) = value;
		}
	}

	public unsafe float LockTargetDeltaZMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockTargetDeltaZMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockTargetDeltaZMin) = value;
		}
	}

	public unsafe float LockTargetDeltaZMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockTargetDeltaZMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockTargetDeltaZMax) = value;
		}
	}

	public unsafe float LockTargetDeltaYawMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockTargetDeltaYawMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockTargetDeltaYawMin) = value;
		}
	}

	public unsafe float LockTargetDeltaYawMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockTargetDeltaYawMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockTargetDeltaYawMax) = value;
		}
	}

	public unsafe float LockTargetDeltaPitchMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockTargetDeltaPitchMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockTargetDeltaPitchMin) = value;
		}
	}

	public unsafe float LockTargetDeltaPitchMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockTargetDeltaPitchMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockTargetDeltaPitchMax) = value;
		}
	}

	public unsafe bool Reverse
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Reverse);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Reverse) = value;
		}
	}

	public unsafe float MinLockDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinLockDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinLockDistance) = value;
		}
	}

	public unsafe float MaxLockDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxLockDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxLockDistance) = value;
		}
	}

	public unsafe FName CameraTraceSocket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraTraceSocket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraTraceSocket), value);
		}
	}

	public unsafe float CameraTraceRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraTraceRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraTraceRadius) = value;
		}
	}

	public unsafe FVector CameraTraceOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraTraceOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraTraceOffset), value);
		}
	}

	public unsafe float CharacterDeltaYawMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterDeltaYawMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterDeltaYawMin) = value;
		}
	}

	public unsafe float CharacterDeltaYawMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterDeltaYawMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterDeltaYawMax) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_Condition.SCameraModifier_Condition", ref _ScriptStructPtr));
	}

	public SCameraModifier_Condition()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCameraModifier_Condition(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCameraModifier_Condition(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraModifier_Condition(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraModifier_Condition(Pointer, MemoryOwner);
	}
}
