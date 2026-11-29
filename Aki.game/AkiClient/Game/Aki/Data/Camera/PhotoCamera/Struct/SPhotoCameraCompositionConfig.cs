using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Camera.PhotoCamera.Struct;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Camera/PhotoCamera/Struct/SPhotoCameraCompositionConfig.SPhotoCameraCompositionConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SPhotoCameraCompositionConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Camera/PhotoCamera/Struct/SPhotoCameraCompositionConfig.SPhotoCameraCompositionConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Enable;

	internal static int __PropertyOffset_BaseAspectRatio;

	internal static int __PropertyOffset_MaxCompensateDegree;

	internal static int __PropertyOffset_MinAnchorDistance;

	internal static int __PropertyOffset_AnchorOffset;

	public unsafe bool Enable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enable) = value;
		}
	}

	public unsafe float BaseAspectRatio
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BaseAspectRatio);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BaseAspectRatio) = value;
		}
	}

	public unsafe float MaxCompensateDegree
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxCompensateDegree);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxCompensateDegree) = value;
		}
	}

	public unsafe float MinAnchorDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinAnchorDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinAnchorDistance) = value;
		}
	}

	public unsafe FVectorDouble AnchorOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnchorOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnchorOffset), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Camera/PhotoCamera/Struct/SPhotoCameraCompositionConfig.SPhotoCameraCompositionConfig", ref _ScriptStructPtr));
	}

	public SPhotoCameraCompositionConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SPhotoCameraCompositionConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SPhotoCameraCompositionConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SPhotoCameraCompositionConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SPhotoCameraCompositionConfig(Pointer, MemoryOwner);
	}
}
