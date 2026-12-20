using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/PhysicsCore.BodyInstanceCore")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FBodyInstanceCore : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/PhysicsCore.BodyInstanceCore";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bSimulatePhysics;

	internal static byte __PropertyMask_bSimulatePhysics;

	internal static int __PropertyOffset_bOverrideMass;

	internal static byte __PropertyMask_bOverrideMass;

	internal static int __PropertyOffset_bEnableGravity;

	internal static byte __PropertyMask_bEnableGravity;

	internal static int __PropertyOffset_bAutoWeld;

	internal static byte __PropertyMask_bAutoWeld;

	internal static int __PropertyOffset_bStartAwake;

	internal static byte __PropertyMask_bStartAwake;

	internal static int __PropertyOffset_bGenerateWakeEvents;

	internal static byte __PropertyMask_bGenerateWakeEvents;

	internal static int __PropertyOffset_bUpdateMassWhenScaleChanges;

	internal static byte __PropertyMask_bUpdateMassWhenScaleChanges;

	public unsafe bool bSimulatePhysics
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSimulatePhysics) & __PropertyMask_bSimulatePhysics) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSimulatePhysics) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSimulatePhysics) & ~__PropertyMask_bSimulatePhysics) | (value ? __PropertyMask_bSimulatePhysics : 0));
		}
	}

	public unsafe bool bOverrideMass
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideMass) & __PropertyMask_bOverrideMass) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideMass) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideMass) & ~__PropertyMask_bOverrideMass) | (value ? __PropertyMask_bOverrideMass : 0));
		}
	}

	public unsafe bool bEnableGravity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableGravity) & __PropertyMask_bEnableGravity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableGravity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableGravity) & ~__PropertyMask_bEnableGravity) | (value ? __PropertyMask_bEnableGravity : 0));
		}
	}

	public unsafe bool bAutoWeld
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoWeld) & __PropertyMask_bAutoWeld) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoWeld) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoWeld) & ~__PropertyMask_bAutoWeld) | (value ? __PropertyMask_bAutoWeld : 0));
		}
	}

	public unsafe bool bStartAwake
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStartAwake) & __PropertyMask_bStartAwake) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStartAwake) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStartAwake) & ~__PropertyMask_bStartAwake) | (value ? __PropertyMask_bStartAwake : 0));
		}
	}

	public unsafe bool bGenerateWakeEvents
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGenerateWakeEvents) & __PropertyMask_bGenerateWakeEvents) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGenerateWakeEvents) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGenerateWakeEvents) & ~__PropertyMask_bGenerateWakeEvents) | (value ? __PropertyMask_bGenerateWakeEvents : 0));
		}
	}

	public unsafe bool bUpdateMassWhenScaleChanges
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUpdateMassWhenScaleChanges) & __PropertyMask_bUpdateMassWhenScaleChanges) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUpdateMassWhenScaleChanges) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUpdateMassWhenScaleChanges) & ~__PropertyMask_bUpdateMassWhenScaleChanges) | (value ? __PropertyMask_bUpdateMassWhenScaleChanges : 0));
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/PhysicsCore.BodyInstanceCore", ref _ScriptStructPtr);
	}

	public FBodyInstanceCore()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FBodyInstanceCore(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FBodyInstanceCore(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FBodyInstanceCore(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FBodyInstanceCore(Pointer, MemoryOwner);
	}
}
