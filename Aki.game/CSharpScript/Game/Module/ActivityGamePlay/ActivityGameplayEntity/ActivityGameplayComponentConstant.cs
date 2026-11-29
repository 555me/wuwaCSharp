using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity.Component;

namespace CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity;

public class ActivityGameplayComponentConstant : IStaticVariableResetter
{
	private static Dictionary<Type, Type[]?> CacheDependencies;

	static ActivityGameplayComponentConstant()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CacheDependencies = new Dictionary<Type, Type[]>();
	}

	public static void ResetStaticDefaultValue()
	{
		CacheDependencies = null;
	}

	public static Type[]? GetComponentDependencies(Type componentType)
	{
		if (!CacheDependencies.TryGetValue(componentType, out Type[] value))
		{
			if (!(RuntimeHelpers.GetUninitializedObject(componentType) is ActivityGameplayComponentBase activityGameplayComponentBase))
			{
				return null;
			}
			value = (CacheDependencies[componentType] = activityGameplayComponentBase.Dependencies);
		}
		return value;
	}
}
