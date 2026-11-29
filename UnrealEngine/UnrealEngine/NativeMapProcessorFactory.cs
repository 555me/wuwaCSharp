using System;

namespace UnrealEngine;

public static class NativeMapProcessorFactory
{
	public static INativeMapProcessor<K, V> GetProcessor<K, V>()
	{
		if (typeof(K).IsValueType)
		{
			if (typeof(V).IsValueType)
			{
				return (INativeMapProcessor<K, V>)Activator.CreateInstance(typeof(Unmanaged_KV_MapProcessor<, >).MakeGenericType(typeof(K), typeof(V)));
			}
			return (INativeMapProcessor<K, V>)Activator.CreateInstance(typeof(Unmanaged_K_Managed_V_MapProcessor<, >).MakeGenericType(typeof(K), typeof(UnrealObject)));
		}
		if (typeof(V).IsValueType)
		{
			return (INativeMapProcessor<K, V>)Activator.CreateInstance(typeof(Managed_K_Unmanaged_V_MapProcessor<, >).MakeGenericType(typeof(UnrealObject), typeof(V)));
		}
		return (INativeMapProcessor<K, V>)Activator.CreateInstance(typeof(Managed_KV_MapProcessor<, >).MakeGenericType(typeof(UnrealObject), typeof(UnrealObject)));
	}
}
