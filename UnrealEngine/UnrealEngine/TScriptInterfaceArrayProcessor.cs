using System.Reflection;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

public sealed class TScriptInterfaceArrayProcessor<T> : PodBaseWithEqualityOperatorsArrayProcessor<TScriptInterface<T>> where T : IUnrealInterface
{
	public unsafe TScriptInterfaceArrayProcessor()
	{
		HasGetTypeHash = false;
		Size = sizeof(FScriptInterface);
		MinAlignment = typeof(FScriptInterface).GetCustomAttribute<UnrealStructLayoutAttribute>().Pack;
	}
}
