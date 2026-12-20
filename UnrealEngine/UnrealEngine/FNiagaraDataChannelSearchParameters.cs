using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Niagara.NiagaraDataChannelSearchParameters")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FNiagaraDataChannelSearchParameters : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Niagara.NiagaraDataChannelSearchParameters";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_OwningComponent;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_bOverrideLocation;

	internal static byte __PropertyMask_bOverrideLocation;

	public unsafe USceneComponent? OwningComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_OwningComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_OwningComponent), value);
		}
	}

	public unsafe FVector Location
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Location);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Location) = value;
		}
	}

	public unsafe bool bOverrideLocation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideLocation) & __PropertyMask_bOverrideLocation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideLocation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideLocation) & ~__PropertyMask_bOverrideLocation) | (value ? __PropertyMask_bOverrideLocation : 0));
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Niagara.NiagaraDataChannelSearchParameters", ref _ScriptStructPtr);
	}

	public FNiagaraDataChannelSearchParameters()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FNiagaraDataChannelSearchParameters(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FNiagaraDataChannelSearchParameters(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FNiagaraDataChannelSearchParameters(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FNiagaraDataChannelSearchParameters(Pointer, MemoryOwner);
	}
}
