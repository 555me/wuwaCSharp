using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Niagara.NiagaraDataChannelLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UNiagaraDataChannelLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Niagara.NiagaraDataChannelLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UNiagaraDataChannelLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UNiagaraDataChannelLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void WriteToNiagaraDataChannelSingle(UObject? WorldContextObject, UNiagaraDataChannelAsset? Channel, FNiagaraDataChannelSearchParameters? SearchParams, bool bVisibleToBlueprint, bool bVisibleToNiagaraCPU, bool bVisibleToNiagaraGPU)
	{
		__WriteToNiagaraDataChannelSingle_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Channel?.NativePtr ?? IntPtr.Zero, (SearchParams ?? new FNiagaraDataChannelSearchParameters()).NativePtr, bVisibleToBlueprint, bVisibleToNiagaraCPU, bVisibleToNiagaraGPU);
	}

	public unsafe static UNiagaraDataChannelWriter? WriteToNiagaraDataChannel(UObject? WorldContextObject, UNiagaraDataChannelAsset? Channel, FNiagaraDataChannelSearchParameters? SearchParams, int Count, bool bVisibleToGame, bool bVisibleToCPU, bool bVisibleToGPU, string DebugSource)
	{
		FString DebugSource2 = FString.AllocTemp(DebugSource);
		UNiagaraDataChannelWriter? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UNiagaraDataChannelWriter>(__WriteToNiagaraDataChannel_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Channel?.NativePtr ?? IntPtr.Zero, (SearchParams ?? new FNiagaraDataChannelSearchParameters()).NativePtr, Count, bVisibleToGame, bVisibleToCPU, bVisibleToGPU, in DebugSource2));
		FString.NativeDestruct(&DebugSource2);
		return orCreateUObjectByNativePointer;
	}

	public static int GetDataChannelElementCount(UObject? WorldContextObject, UNiagaraDataChannelAsset? Channel, FNiagaraDataChannelSearchParameters? SearchParams, bool bReadPreviousFrame)
	{
		return __GetDataChannelElementCount_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Channel?.NativePtr ?? IntPtr.Zero, (SearchParams ?? new FNiagaraDataChannelSearchParameters()).NativePtr, bReadPreviousFrame);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WriteToNiagaraDataChannelSingle_Internal(nint WorldContextObject, nint Channel, nint SearchParams, bool bVisibleToBlueprint, bool bVisibleToNiagaraCPU, bool bVisibleToNiagaraGPU);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WriteToNiagaraDataChannel_Internal(nint WorldContextObject, nint Channel, nint SearchParams, int Count, bool bVisibleToGame, bool bVisibleToCPU, bool bVisibleToGPU, in FString DebugSource);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetDataChannelElementCount_Internal(nint WorldContextObject, nint Channel, nint SearchParams, bool bReadPreviousFrame);

	static UNiagaraDataChannelLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Niagara.NiagaraDataChannelLibrary");
	}

	protected UNiagaraDataChannelLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
