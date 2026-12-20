using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishIdleOverrides")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FKuroNiagaraFishIdleOverrides : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishIdleOverrides";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bOverride_WanderFrequency;

	internal static int __PropertyOffset_WanderFrequency;

	internal static int __PropertyOffset_bOverride_AvoidPlayer;

	internal static int __PropertyOffset_bAvoidPlayer;

	internal static int __PropertyOffset_bOverride_FleeRadius;

	internal static int __PropertyOffset_FleeRadius;

	internal static int __PropertyOffset_bOverride_FleeTarget;

	internal static int __PropertyOffset_FleeTarget;

	internal static int __PropertyOffset_bOverride_ReactToAttacks;

	internal static int __PropertyOffset_bReactToAttacks;

	public unsafe bool bOverride_WanderFrequency
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_WanderFrequency);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_WanderFrequency) = value;
		}
	}

	public unsafe float WanderFrequency
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WanderFrequency);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WanderFrequency) = value;
		}
	}

	public unsafe bool bOverride_AvoidPlayer
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_AvoidPlayer);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_AvoidPlayer) = value;
		}
	}

	public unsafe bool bAvoidPlayer
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAvoidPlayer);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAvoidPlayer) = value;
		}
	}

	public unsafe bool bOverride_FleeRadius
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_FleeRadius);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_FleeRadius) = value;
		}
	}

	public unsafe float FleeRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FleeRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FleeRadius) = value;
		}
	}

	public unsafe bool bOverride_FleeTarget
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_FleeTarget);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_FleeTarget) = value;
		}
	}

	public unsafe AActor? FleeTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_FleeTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FleeTarget), value);
		}
	}

	public unsafe bool bOverride_ReactToAttacks
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_ReactToAttacks);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_ReactToAttacks) = value;
		}
	}

	public unsafe bool bReactToAttacks
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bReactToAttacks);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bReactToAttacks) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishIdleOverrides", ref _ScriptStructPtr);
	}

	public FKuroNiagaraFishIdleOverrides()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroNiagaraFishIdleOverrides(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroNiagaraFishIdleOverrides(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroNiagaraFishIdleOverrides(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroNiagaraFishIdleOverrides(Pointer, MemoryOwner);
	}
}
