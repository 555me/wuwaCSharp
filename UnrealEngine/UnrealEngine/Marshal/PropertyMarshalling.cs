using System;
using System.Runtime.CompilerServices;

namespace UnrealEngine.Marshal;

internal static class PropertyMarshalling
{
	internal static int SizeOf<T>()
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle.IsValueType || typeFromHandle.StructLayoutAttribute != null)
		{
			return UnmanagedTypeMarshallingProcessor<T>.Size;
		}
		if (typeFromHandle.IsSubclassOf(typeof(UnrealUObject)))
		{
			return UnrealUObjectMarshallingProcessor<T>.Size;
		}
		if (typeFromHandle.IsSubclassOf(typeof(UnrealProxyObject)))
		{
			return UnrealStructObjectMarshallingProcessor<T>.Size;
		}
		throw new NotSupportedException($"{typeFromHandle} is not supported");
	}

	internal static int SizeOf<T1, T2>()
	{
		return SizeOf<T1>() + SizeOf<T2>();
	}

	internal static int SizeOf<T1, T2, T3>()
	{
		return SizeOf<T1>() + SizeOf<T2>() + SizeOf<T3>();
	}

	internal static int SizeOf<T1, T2, T3, T4>()
	{
		return SizeOf<T1>() + SizeOf<T2>() + SizeOf<T3>() + SizeOf<T4>();
	}

	internal static int SizeOf<T1, T2, T3, T4, T5>()
	{
		return SizeOf<T1>() + SizeOf<T2>() + SizeOf<T3>() + SizeOf<T4>() + SizeOf<T5>();
	}

	internal static int SizeOf<T1, T2, T3, T4, T5, T6>()
	{
		return SizeOf<T1>() + SizeOf<T2>() + SizeOf<T3>() + SizeOf<T4>() + SizeOf<T5>() + SizeOf<T6>();
	}

	internal static int SizeOf<T1, T2, T3, T4, T5, T6, T7>()
	{
		return SizeOf<T1>() + SizeOf<T2>() + SizeOf<T3>() + SizeOf<T4>() + SizeOf<T5>() + SizeOf<T6>() + SizeOf<T7>();
	}

	internal static int SizeOf<T1, T2, T3, T4, T5, T6, T7, T8>()
	{
		return SizeOf<T1>() + SizeOf<T2>() + SizeOf<T3>() + SizeOf<T4>() + SizeOf<T5>() + SizeOf<T6>() + SizeOf<T7>() + SizeOf<T8>();
	}

	internal static int SizeOf<T1, T2, T3, T4, T5, T6, T7, T8, T9>()
	{
		return SizeOf<T1>() + SizeOf<T2>() + SizeOf<T3>() + SizeOf<T4>() + SizeOf<T5>() + SizeOf<T6>() + SizeOf<T7>() + SizeOf<T8>() + SizeOf<T9>();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Write<T>(byte* buffer, ref int offset, in T value)
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle.IsValueType || typeFromHandle.StructLayoutAttribute != null)
		{
			UnmanagedTypeMarshallingProcessor<T>.Write(buffer, ref offset, in value);
		}
		else if (typeFromHandle.IsSubclassOf(typeof(UnrealUObject)))
		{
			UnrealUObjectMarshallingProcessor<T>.Write(buffer, ref offset, in value);
		}
		else if (typeFromHandle.IsSubclassOf(typeof(UnrealProxyObject)))
		{
			UnrealStructObjectMarshallingProcessor<T>.Write(buffer, ref offset, in value);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Write<T1, T2>(byte* buffer, ref int offset, in T1 v1, in T2 v2)
	{
		Write(buffer, ref offset, in v1);
		Write(buffer, ref offset, in v2);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Write<T1, T2, T3>(byte* buffer, ref int offset, in T1 v1, in T2 v2, in T3 v3)
	{
		Write(buffer, ref offset, in v1);
		Write(buffer, ref offset, in v2);
		Write(buffer, ref offset, in v3);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Write<T1, T2, T3, T4>(byte* buffer, ref int offset, in T1 v1, in T2 v2, in T3 v3, in T4 v4)
	{
		Write(buffer, ref offset, in v1);
		Write(buffer, ref offset, in v2);
		Write(buffer, ref offset, in v3);
		Write(buffer, ref offset, in v4);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Write<T1, T2, T3, T4, T5>(byte* buffer, ref int offset, in T1 v1, in T2 v2, in T3 v3, in T4 v4, in T5 v5)
	{
		Write(buffer, ref offset, in v1);
		Write(buffer, ref offset, in v2);
		Write(buffer, ref offset, in v3);
		Write(buffer, ref offset, in v4);
		Write(buffer, ref offset, in v5);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Write<T1, T2, T3, T4, T5, T6>(byte* buffer, ref int offset, in T1 v1, in T2 v2, in T3 v3, in T4 v4, in T5 v5, in T6 v6)
	{
		Write(buffer, ref offset, in v1);
		Write(buffer, ref offset, in v2);
		Write(buffer, ref offset, in v3);
		Write(buffer, ref offset, in v4);
		Write(buffer, ref offset, in v5);
		Write(buffer, ref offset, in v6);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Write<T1, T2, T3, T4, T5, T6, T7>(byte* buffer, ref int offset, in T1 v1, in T2 v2, in T3 v3, in T4 v4, in T5 v5, in T6 v6, in T7 v7)
	{
		Write(buffer, ref offset, in v1);
		Write(buffer, ref offset, in v2);
		Write(buffer, ref offset, in v3);
		Write(buffer, ref offset, in v4);
		Write(buffer, ref offset, in v5);
		Write(buffer, ref offset, in v6);
		Write(buffer, ref offset, in v7);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Write<T1, T2, T3, T4, T5, T6, T7, T8>(byte* buffer, ref int offset, in T1 v1, in T2 v2, in T3 v3, in T4 v4, in T5 v5, in T6 v6, in T7 v7, in T8 v8)
	{
		Write(buffer, ref offset, in v1);
		Write(buffer, ref offset, in v2);
		Write(buffer, ref offset, in v3);
		Write(buffer, ref offset, in v4);
		Write(buffer, ref offset, in v5);
		Write(buffer, ref offset, in v6);
		Write(buffer, ref offset, in v7);
		Write(buffer, ref offset, in v8);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Write<T1, T2, T3, T4, T5, T6, T7, T8, T9>(byte* buffer, ref int offset, in T1 v1, in T2 v2, in T3 v3, in T4 v4, in T5 v5, in T6 v6, in T7 v7, in T8 v8, in T9 v9)
	{
		Write(buffer, ref offset, in v1);
		Write(buffer, ref offset, in v2);
		Write(buffer, ref offset, in v3);
		Write(buffer, ref offset, in v4);
		Write(buffer, ref offset, in v5);
		Write(buffer, ref offset, in v6);
		Write(buffer, ref offset, in v7);
		Write(buffer, ref offset, in v8);
		Write(buffer, ref offset, in v9);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Read<T>(byte* buffer, ref int offset, out T? value)
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle.IsValueType || typeFromHandle.StructLayoutAttribute != null)
		{
			value = UnmanagedTypeMarshallingProcessor<T>.Read(buffer, ref offset);
		}
		else if (typeFromHandle.IsSubclassOf(typeof(UnrealUObject)))
		{
			value = UnrealUObjectMarshallingProcessor<T>.Read(buffer, ref offset);
		}
		else if (typeFromHandle.IsSubclassOf(typeof(UnrealProxyObject)))
		{
			value = UnrealStructObjectMarshallingProcessor<T>.Read(buffer, ref offset);
		}
		throw new NotSupportedException($"{typeFromHandle} is not supported");
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Read<T1, T2>(byte* buffer, ref int offset, out T1? v1, out T2? v2)
	{
		Read<T1>(buffer, ref offset, out v1);
		Read<T2>(buffer, ref offset, out v2);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Read<T1, T2, T3>(byte* buffer, ref int offset, out T1? v1, out T2? v2, out T3? v3)
	{
		Read<T1>(buffer, ref offset, out v1);
		Read<T2>(buffer, ref offset, out v2);
		Read<T3>(buffer, ref offset, out v3);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Read<T1, T2, T3, T4>(byte* buffer, ref int offset, out T1? v1, out T2? v2, out T3? v3, out T4? v4)
	{
		Read<T1>(buffer, ref offset, out v1);
		Read<T2>(buffer, ref offset, out v2);
		Read<T3>(buffer, ref offset, out v3);
		Read<T4>(buffer, ref offset, out v4);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Read<T1, T2, T3, T4, T5>(byte* buffer, ref int offset, out T1? v1, out T2? v2, out T3? v3, out T4? v4, out T5? v5)
	{
		Read<T1>(buffer, ref offset, out v1);
		Read<T2>(buffer, ref offset, out v2);
		Read<T3>(buffer, ref offset, out v3);
		Read<T4>(buffer, ref offset, out v4);
		Read<T5>(buffer, ref offset, out v5);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Read<T1, T2, T3, T4, T5, T6>(byte* buffer, ref int offset, out T1? v1, out T2? v2, out T3? v3, out T4? v4, out T5? v5, out T6? v6)
	{
		Read<T1>(buffer, ref offset, out v1);
		Read<T2>(buffer, ref offset, out v2);
		Read<T3>(buffer, ref offset, out v3);
		Read<T4>(buffer, ref offset, out v4);
		Read<T5>(buffer, ref offset, out v5);
		Read<T6>(buffer, ref offset, out v6);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Read<T1, T2, T3, T4, T5, T6, T7>(byte* buffer, ref int offset, out T1? v1, out T2? v2, out T3? v3, out T4? v4, out T5? v5, out T6? v6, out T7? v7)
	{
		Read<T1>(buffer, ref offset, out v1);
		Read<T2>(buffer, ref offset, out v2);
		Read<T3>(buffer, ref offset, out v3);
		Read<T4>(buffer, ref offset, out v4);
		Read<T5>(buffer, ref offset, out v5);
		Read<T6>(buffer, ref offset, out v6);
		Read<T7>(buffer, ref offset, out v7);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Read<T1, T2, T3, T4, T5, T6, T7, T8>(byte* buffer, ref int offset, out T1? v1, out T2? v2, out T3? v3, out T4? v4, out T5? v5, out T6? v6, out T7? v7, out T8? v8)
	{
		Read<T1>(buffer, ref offset, out v1);
		Read<T2>(buffer, ref offset, out v2);
		Read<T3>(buffer, ref offset, out v3);
		Read<T4>(buffer, ref offset, out v4);
		Read<T5>(buffer, ref offset, out v5);
		Read<T6>(buffer, ref offset, out v6);
		Read<T7>(buffer, ref offset, out v7);
		Read<T8>(buffer, ref offset, out v8);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	internal unsafe static void Read<T1, T2, T3, T4, T5, T6, T7, T8, T9>(byte* buffer, ref int offset, out T1? v1, out T2? v2, out T3? v3, out T4? v4, out T5? v5, out T6? v6, out T7? v7, out T8? v8, out T9? v9)
	{
		Read<T1>(buffer, ref offset, out v1);
		Read<T2>(buffer, ref offset, out v2);
		Read<T3>(buffer, ref offset, out v3);
		Read<T4>(buffer, ref offset, out v4);
		Read<T5>(buffer, ref offset, out v5);
		Read<T6>(buffer, ref offset, out v6);
		Read<T7>(buffer, ref offset, out v7);
		Read<T8>(buffer, ref offset, out v8);
		Read<T9>(buffer, ref offset, out v9);
	}
}
