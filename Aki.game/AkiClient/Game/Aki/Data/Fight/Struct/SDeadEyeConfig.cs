using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.Struct;

[UnrealObjectPath("/Game/Aki/Data/Fight/Struct/SDeadEyeConfig.SDeadEyeConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SDeadEyeConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/Struct/SDeadEyeConfig.SDeadEyeConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_AimToleranceDeg;

	internal static int __PropertyOffset_AimSpeedDegPerSec;

	internal static int __PropertyOffset_PostFireDelay;

	internal static int __PropertyOffset_EaseOut;

	internal static int __PropertyOffset_EaseIn;

	internal static int __PropertyOffset_ForceShortestRoute;

	internal static int __PropertyOffset_SkillId;

	internal static int __PropertyOffset_RotateOffset;

	public unsafe float AimToleranceDeg
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimToleranceDeg);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimToleranceDeg) = value;
		}
	}

	public unsafe float AimSpeedDegPerSec
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimSpeedDegPerSec);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimSpeedDegPerSec) = value;
		}
	}

	public unsafe float PostFireDelay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PostFireDelay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PostFireDelay) = value;
		}
	}

	public unsafe bool EaseOut
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EaseOut);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EaseOut) = value;
		}
	}

	public unsafe bool EaseIn
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EaseIn);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EaseIn) = value;
		}
	}

	public unsafe bool ForceShortestRoute
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceShortestRoute);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceShortestRoute) = value;
		}
	}

	public unsafe int SkillId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillId) = value;
		}
	}

	public unsafe FRotator RotateOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateOffset), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/Struct/SDeadEyeConfig.SDeadEyeConfig", ref _ScriptStructPtr));
	}

	public SDeadEyeConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SDeadEyeConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SDeadEyeConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SDeadEyeConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SDeadEyeConfig(Pointer, MemoryOwner);
	}
}
