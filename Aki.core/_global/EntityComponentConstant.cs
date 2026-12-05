using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class EntityComponentConstant : IStaticVariableResetter
{
	public static Func<string, int> ComponentTypeToIndexHook;

	private static Dictionary<Type, Type[]?> CacheDependencies;

	private static Dictionary<Type, int> CacheIndex;

	static EntityComponentConstant()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CacheDependencies = new Dictionary<Type, Type[]>();
		CacheIndex = new Dictionary<Type, int>();
	}

	public static void ResetStaticDefaultValue()
	{
		ComponentTypeToIndexHook = null;
		CacheDependencies = null;
		CacheIndex = null;
	}

	public static Type[]? GetComponentDependencies(Type componentType)
	{
		if (!CacheDependencies.TryGetValue(componentType, out Type[] value))
		{
			if (!(RuntimeHelpers.GetUninitializedObject(componentType) is EntityComponent entityComponent))
			{
				return null;
			}
			value = (CacheDependencies[componentType] = entityComponent.Dependencies);
		}
		return value;
	}

	public static int GetComponentIndex(Type componentType)
	{
		if (!CacheIndex.TryGetValue(componentType, out var value))
		{
			value = (CacheIndex[componentType] = ComponentTypeToIndexHook?.Invoke(componentType.Name) ?? (-1));
		}
		return value;
	}
}
