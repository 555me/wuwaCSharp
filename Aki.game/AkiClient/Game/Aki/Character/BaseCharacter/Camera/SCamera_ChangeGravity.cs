using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/SCamera_ChangeGravity.SCamera_ChangeGravity")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCamera_ChangeGravity : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/SCamera_ChangeGravity.SCamera_ChangeGravity";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_GravityMode;

	internal static int __PropertyOffset_TargetGravity;

	internal static int __PropertyOffset_LerpMode;

	internal static int __PropertyOffset_LerpTime;

	internal static int __PropertyOffset_LerpTimeCurve;

	internal static int __PropertyOffset_LerpAngleVelocity;

	internal static int __PropertyOffset_LerpAngleWhenFinish;

	public unsafe TEnumAsByte<ECameraGravityMode> GravityMode
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECameraGravityMode>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GravityMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GravityMode), value);
		}
	}

	public unsafe FVector TargetGravity
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetGravity));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetGravity), value);
		}
	}

	public unsafe TEnumAsByte<ECameraGravityLerpMode> LerpMode
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECameraGravityLerpMode>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpMode), value);
		}
	}

	public unsafe float LerpTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpTime) = value;
		}
	}

	public unsafe UCurveFloat? LerpTimeCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpTimeCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpTimeCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float LerpAngleVelocity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpAngleVelocity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpAngleVelocity) = value;
		}
	}

	public unsafe bool LerpAngleWhenFinish
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpAngleWhenFinish);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpAngleWhenFinish) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/SCamera_ChangeGravity.SCamera_ChangeGravity", ref _ScriptStructPtr));
	}

	public SCamera_ChangeGravity()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCamera_ChangeGravity(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCamera_ChangeGravity(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCamera_ChangeGravity(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCamera_ChangeGravity(Pointer, MemoryOwner);
	}
}
