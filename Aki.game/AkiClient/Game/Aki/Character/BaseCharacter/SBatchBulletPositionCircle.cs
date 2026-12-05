using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SBatchBulletPositionCircle.SBatchBulletPositionCircle")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SBatchBulletPositionCircle : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SBatchBulletPositionCircle.SBatchBulletPositionCircle";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_CenterKey;

	internal static int __PropertyOffset_RadiusKey;

	internal static int __PropertyOffset_ForwardKey;

	internal static int __PropertyOffset_Clockwise;

	internal static int __PropertyOffset_BeginAngle;

	internal static int __PropertyOffset_AngleIntervalKey;

	internal static int __PropertyOffset_BeginRotator;

	internal static int __PropertyOffset_StartPosKey;

	internal static int __PropertyOffset_DistToTarget;

	public unsafe string CenterKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterKey), value);
		}
	}

	public unsafe string RadiusKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RadiusKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RadiusKey), value);
		}
	}

	public unsafe string ForwardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardKey), value);
		}
	}

	public unsafe bool Clockwise
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Clockwise);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Clockwise) = value;
		}
	}

	public unsafe float BeginAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeginAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeginAngle) = value;
		}
	}

	public unsafe string AngleIntervalKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AngleIntervalKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AngleIntervalKey), value);
		}
	}

	public unsafe TEnumAsByte<EBatchBulletBeginRotator> BeginRotator
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EBatchBulletBeginRotator>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeginRotator));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeginRotator), value);
		}
	}

	public unsafe string StartPosKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartPosKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartPosKey), value);
		}
	}

	public unsafe string DistToTarget
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistToTarget));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistToTarget), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SBatchBulletPositionCircle.SBatchBulletPositionCircle", ref _ScriptStructPtr));
	}

	public SBatchBulletPositionCircle()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SBatchBulletPositionCircle(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SBatchBulletPositionCircle(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SBatchBulletPositionCircle(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SBatchBulletPositionCircle(Pointer, MemoryOwner);
	}
}
