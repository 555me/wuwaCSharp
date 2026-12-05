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
		UnrealReflectionUtils.GetUScriptStructProps(T.StaticStruct(), out Size, out MinAlignment, out var _);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UScriptStructStackOnlyPtr GetNativeScriptStructPtr()
	{
		return T.StaticStruct();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override T Get(nint Data, int Index)
	{
		return T.CreateFromPointer(Data + Index * Size) as T;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override T GetRef_Unsafe(nint Data, int Index, UnrealObject Caller)
	{
		return T.CreateReferenceFromPointer(Data + Index * Size, Caller) as T;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override void Set(nint Data, int Index, T? Value)
	{
		SharpherealAssert.Assert(Value != null, "Struct Value is null");
		UnrealReflectionUtils.CopyNativeStruct(T.StaticStruct(), Data + Index * Size, Value._NativePtr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override int FindIndex(nint Data, int Num, T? Value)
	{
		SharpherealAssert.Assert(Value != null, "Struct Value is null");
		return UnrealReflectionUtils.FindNativeStructIndexInArray(T.StaticStruct(), Data, Value._NativePtr, Num);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void ConstructValues(nint Data, int Index, int Count)
	{
		UnrealReflectionUtils.InitializeStruct(T.StaticStruct(), (void*)(Data + Index * Size), Count);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void DestructValues(nint Data, int Index, int Count)
	{
		UnrealReflectionUtils.DestroyStruct(T.StaticStruct(), (void*)(Data + Index * Size), Count);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override void CopyTo(nint Data, nint Dest, int Num)
	{
		UnrealReflectionUtils.CopyNativeStruct(T.StaticStruct(), Dest, Data, Num, bShouldInitialize: true);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void* GetElementPtr(ref T Value, ref bool bRequireToDelete)
	{
		return (void*)Value._NativePtr;
	}
}
