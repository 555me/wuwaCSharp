using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Niagara.NiagaraGlobalInfoInHUD")]
[UnrealStructLayout(32, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FNiagaraGlobalInfoInHUD : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Niagara.NiagaraGlobalInfoInHUD";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_GlobalTotalActive;

	internal static int __PropertyOffset_GlobalTotalScalability;

	internal static int __PropertyOffset_GlobalTotalEmitters;

	internal static int __PropertyOffset_GlobalTotalParticles;

	internal static int __PropertyOffset_GlobalTotalBatchActive;

	internal static int __PropertyOffset_GlobalTotalBatchScalability;

	internal static int __PropertyOffset_GlobalTotalBatchEmitters;

	internal static int __PropertyOffset_GlobalTotalBatchParticles;

	public unsafe int GlobalTotalActive
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GlobalTotalActive);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GlobalTotalActive) = value;
		}
	}

	public unsafe int GlobalTotalScalability
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GlobalTotalScalability);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GlobalTotalScalability) = value;
		}
	}

	public unsafe int GlobalTotalEmitters
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GlobalTotalEmitters);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GlobalTotalEmitters) = value;
		}
	}

	public unsafe int GlobalTotalParticles
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GlobalTotalParticles);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GlobalTotalParticles) = value;
		}
	}

	public unsafe int GlobalTotalBatchActive
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GlobalTotalBatchActive);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GlobalTotalBatchActive) = value;
		}
	}

	public unsafe int GlobalTotalBatchScalability
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GlobalTotalBatchScalability);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GlobalTotalBatchScalability) = value;
		}
	}

	public unsafe int GlobalTotalBatchEmitters
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GlobalTotalBatchEmitters);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GlobalTotalBatchEmitters) = value;
		}
	}

	public unsafe int GlobalTotalBatchParticles
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GlobalTotalBatchParticles);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GlobalTotalBatchParticles) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Niagara.NiagaraGlobalInfoInHUD", ref _ScriptStructPtr);
	}

	public FNiagaraGlobalInfoInHUD()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FNiagaraGlobalInfoInHUD(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FNiagaraGlobalInfoInHUD(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FNiagaraGlobalInfoInHUD(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FNiagaraGlobalInfoInHUD(Pointer, MemoryOwner);
	}
}
