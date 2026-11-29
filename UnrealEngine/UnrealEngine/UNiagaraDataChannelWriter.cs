using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Niagara.NiagaraDataChannelWriter")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 72)]
public class UNiagaraDataChannelWriter : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Niagara.NiagaraDataChannelWriter";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UNiagaraDataChannelWriter()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UNiagaraDataChannelWriter(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void WriteVector4(FName VarName, int Index, FVector4 InData)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = InData;
		__WriteVector4_Internal(NativePtr, VarName, Index, in reference);
	}

	public void WriteVector2D(FName VarName, int Index, FVector2D InData)
	{
		__WriteVector2D_Internal(NativePtr, VarName, Index, InData);
	}

	public void WriteVector(FName VarName, int Index, FVector InData)
	{
		__WriteVector_Internal(NativePtr, VarName, Index, InData);
	}

	public unsafe void WriteQuat(FName VarName, int Index, FQuat InData)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = InData;
		__WriteQuat_Internal(NativePtr, VarName, Index, in reference);
	}

	public void WritePosition(FName VarName, int Index, FVector InData)
	{
		__WritePosition_Internal(NativePtr, VarName, Index, InData);
	}

	public void WriteLinearColor(FName VarName, int Index, FLinearColor InData)
	{
		__WriteLinearColor_Internal(NativePtr, VarName, Index, InData);
	}

	public void WriteInt(FName VarName, int Index, int InData)
	{
		__WriteInt_Internal(NativePtr, VarName, Index, InData);
	}

	public void WriteFloat(FName VarName, int Index, double InData)
	{
		__WriteFloat_Internal(NativePtr, VarName, Index, InData);
	}

	public void WriteEnum(FName VarName, int Index, byte InData)
	{
		__WriteEnum_Internal(NativePtr, VarName, Index, InData);
	}

	public void WriteBool(FName VarName, int Index, bool InData)
	{
		__WriteBool_Internal(NativePtr, VarName, Index, InData);
	}

	public int Num()
	{
		return __Num_Internal(NativePtr);
	}

	public unsafe bool InitWrite(FNiagaraDataChannelSearchParameters? SearchParams, int Count, bool bVisibleToGame, bool bVisibleToCPU, bool bVisibleToGPU, string DebugSource)
	{
		FString DebugSource2 = FString.AllocTemp(DebugSource);
		bool result = __InitWrite_Internal(NativePtr, (SearchParams ?? new FNiagaraDataChannelSearchParameters()).NativePtr, Count, bVisibleToGame, bVisibleToCPU, bVisibleToGPU, in DebugSource2);
		FString.NativeDestruct(&DebugSource2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WriteVector4_Internal(nint @this, FName VarName, int Index, in FVector4 InData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WriteVector2D_Internal(nint @this, FName VarName, int Index, FVector2D InData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WriteVector_Internal(nint @this, FName VarName, int Index, FVector InData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WriteQuat_Internal(nint @this, FName VarName, int Index, in FQuat InData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WritePosition_Internal(nint @this, FName VarName, int Index, FVector InData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WriteLinearColor_Internal(nint @this, FName VarName, int Index, FLinearColor InData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WriteInt_Internal(nint @this, FName VarName, int Index, int InData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WriteFloat_Internal(nint @this, FName VarName, int Index, double InData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WriteEnum_Internal(nint @this, FName VarName, int Index, byte InData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WriteBool_Internal(nint @this, FName VarName, int Index, bool InData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __Num_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __InitWrite_Internal(nint @this, nint SearchParams, int Count, bool bVisibleToGame, bool bVisibleToCPU, bool bVisibleToGPU, in FString DebugSource);

	static UNiagaraDataChannelWriter()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Niagara.NiagaraDataChannelWriter");
	}

	protected UNiagaraDataChannelWriter(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
