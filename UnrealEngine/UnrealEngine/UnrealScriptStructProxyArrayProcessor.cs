#define SHARPHEREAL_ASSERT_ENABLED
using System.Reflection;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class UnrealScriptStructProxyArrayProcessor<T> : NativeArrayProcessorBase<T>, IScriptStructProcessor where T : UnrealScriptStructProxy, IUnrealScriptStructProxy, new()
{
	public UnrealScriptStructProxyArrayProcessor()
	{
		IsStructProxyProcessor = true;
		RequireConstructAndDestruct = true;
		HasGetTypeHash = typeof(T).IsDefined(typeof(HasGetTypeHashAttribute));
		UnrealReflectionUtils.GetUScriptStructProps(((IUnrealScriptStruct)T/*cast due to constrained. prefix*/).StaticStruct(), out Size, out MinAlignment, out var _);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UScriptStructStackOnlyPtr GetNativeScriptStructPtr()
	{
		return ((IUnrealScriptStruct)T/*cast due to constrained. prefix*/).StaticStruct();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override T Get(nint Data, int Index)
	{
		return ((IUnrealScriptStructProxy)T/*cast due to constrained. prefix*/).CreateFromPointer(Data + Index * Size) as T;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override T GetRef_Unsafe(nint Data, int Index, UnrealObject Caller)
	{
		return ((IUnrealScriptStructProxy)T/*cast due to constrained. prefix*/).CreateReferenceFromPointer(Data + Index * Size, Caller) as T;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override void Set(nint Data, int Index, T? Value)
	{
		SharpherealAssert.Assert(Value != null, "Struct Value is null");
		UnrealReflectionUtils.CopyNativeStruct(((IUnrealScriptStruct)T/*cast due to constrained. prefix*/).StaticStruct(), Data + Index * Size, Value._NativePtr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override int FindIndex(nint Data, int Num, T? Value)
	{
		SharpherealAssert.Assert(Value != null, "Struct Value is null");
		return UnrealReflectionUtils.FindNativeStructIndexInArray(((IUnrealScriptStruct)T/*cast due to constrained. prefix*/).StaticStruct(), Data, Value._NativePtr, Num);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void ConstructValues(nint Data, int Index, int Count)
	{
		UnrealReflectionUtils.InitializeStruct(((IUnrealScriptStruct)T/*cast due to constrained. prefix*/).StaticStruct(), (void*)(Data + Index * Size), Count);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void DestructValues(nint Data, int Index, int Count)
	{
		UnrealReflectionUtils.DestroyStruct(((IUnrealScriptStruct)T/*cast due to constrained. prefix*/).StaticStruct(), (void*)(Data + Index * Size), Count);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override void CopyTo(nint Data, nint Dest, int Num)
	{
		UnrealReflectionUtils.CopyNativeStruct(((IUnrealScriptStruct)T/*cast due to constrained. prefix*/).StaticStruct(), Dest, Data, Num, bShouldInitialize: true);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void* GetElementPtr(ref T Value, ref bool bRequireToDelete)
	{
		return (void*)Value._NativePtr;
	}
}
