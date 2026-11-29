using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Level.Vehicle;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Level/Vehicle/SFloatThresholdAndCameraShake.SFloatThresholdAndCameraShake")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SFloatThresholdAndCameraShake : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Level/Vehicle/SFloatThresholdAndCameraShake.SFloatThresholdAndCameraShake";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Threshold;

	internal static int __PropertyOffset_CameraShakeAndForceFeedback;

	public unsafe float Threshold
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Threshold);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Threshold) = value;
		}
	}

	public unsafe TSubclassOf<BP_CameraShakeAndForceFeedback_C> CameraShakeAndForceFeedback
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<BP_CameraShakeAndForceFeedback_C>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShakeAndForceFeedback));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShakeAndForceFeedback), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Level/Vehicle/SFloatThresholdAndCameraShake.SFloatThresholdAndCameraShake", ref _ScriptStructPtr));
	}

	public SFloatThresholdAndCameraShake()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SFloatThresholdAndCameraShake(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SFloatThresholdAndCameraShake(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SFloatThresholdAndCameraShake(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SFloatThresholdAndCameraShake(Pointer, MemoryOwner);
	}
}
