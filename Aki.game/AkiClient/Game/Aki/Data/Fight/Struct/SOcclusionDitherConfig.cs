using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.Struct;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Fight/Struct/SOcclusionDitherConfig.SOcclusionDitherConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SOcclusionDitherConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/Struct/SOcclusionDitherConfig.SOcclusionDitherConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bEnableOcclusionDither;

	internal static int __PropertyOffset_OcclusionDitherValue;

	internal static int __PropertyOffset_OcclusionDitherInterpSpeed;

	internal static int __PropertyOffset_IgnoreOcclusionDitherTag;

	public unsafe bool bEnableOcclusionDither
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableOcclusionDither);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableOcclusionDither) = value;
		}
	}

	public unsafe float OcclusionDitherValue
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OcclusionDitherValue);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OcclusionDitherValue) = value;
		}
	}

	public unsafe float OcclusionDitherInterpSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OcclusionDitherInterpSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OcclusionDitherInterpSpeed) = value;
		}
	}

	public unsafe FGameplayTag IgnoreOcclusionDitherTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreOcclusionDitherTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreOcclusionDitherTag), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/Struct/SOcclusionDitherConfig.SOcclusionDitherConfig", ref _ScriptStructPtr));
	}

	public SOcclusionDitherConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SOcclusionDitherConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SOcclusionDitherConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SOcclusionDitherConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SOcclusionDitherConfig(Pointer, MemoryOwner);
	}
}
