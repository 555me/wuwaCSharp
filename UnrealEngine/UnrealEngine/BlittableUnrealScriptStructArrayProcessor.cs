using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class BlittableUnrealScriptStructArrayProcessor<T> : PodBaseWithEqualityOperatorsArrayProcessor<T>, IScriptStructProcessor where T : unmanaged, IUnrealScriptStruct, IEqualityOperators<T, T, bool>
{
	public BlittableUnrealScriptStructArrayProcessor()
	{
		IsStructProxyProcessor = true;
		RequireConstructAndDestruct = true;
		HasGetTypeHash = typeof(T).IsDefined(typeof(HasGetTypeHashAttribute));
		UnrealReflectionUtils.GetUScriptStructProps(T.StaticStruct(), out Size, out MinAlignment, out var _);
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
	public UScriptStructStackOnlyPtr GetNativeScriptStructPtr()
	{
		return T.StaticStruct();
	}
}
