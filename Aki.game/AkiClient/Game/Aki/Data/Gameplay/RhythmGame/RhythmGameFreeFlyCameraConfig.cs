using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Gameplay.RhythmGame;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/RhythmGame/RhythmGameFreeFlyCameraConfig.RhythmGameFreeFlyCameraConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class RhythmGameFreeFlyCameraConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/RhythmGame/RhythmGameFreeFlyCameraConfig.RhythmGameFreeFlyCameraConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_TargetLoc;

	internal static int __PropertyOffset_TargetRot;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_ChangeInterval;

	internal static int __PropertyOffset_InterpDuration;

	internal static int __PropertyOffset_EnterTime;

	internal static int __PropertyOffset_ExitTime;

	public unsafe FVectorDouble TargetLoc
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetLoc));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetLoc), value);
		}
	}

	public unsafe FRotator TargetRot
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetRot));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetRot), value);
		}
	}

	public unsafe float Radius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Radius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Radius) = value;
		}
	}

	public unsafe float ChangeInterval
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeInterval);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeInterval) = value;
		}
	}

	public unsafe float InterpDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InterpDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InterpDuration) = value;
		}
	}

	public unsafe float EnterTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterTime) = value;
		}
	}

	public unsafe float ExitTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExitTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExitTime) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Gameplay/RhythmGame/RhythmGameFreeFlyCameraConfig.RhythmGameFreeFlyCameraConfig", ref _ScriptStructPtr));
	}

	public RhythmGameFreeFlyCameraConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public RhythmGameFreeFlyCameraConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public RhythmGameFreeFlyCameraConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new RhythmGameFreeFlyCameraConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new RhythmGameFreeFlyCameraConfig(Pointer, MemoryOwner);
	}
}
