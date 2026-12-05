using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Extension;

public class EntityComponentSystem : Singleton
{
	public readonly Dictionary<Type, EntityComponent> ComponentTemplates = new Dictionary<Type, EntityComponent>();

	public readonly Stat PerformanceStateClearComponent = Stat.Create("PerformanceStateClearComponent");

	private static EntityComponentSystem? _instance;

	public static EntityComponentSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new EntityComponentSystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool Initialize()
	{
		return true;
	}

	public EntityComponent? Create(Type type, Entity entity, IEntityArgs? args = null)
	{
		if (entity.UsePool && !ComponentTemplates.ContainsKey(type))
		{
			EntityComponent value = Activator.CreateInstance(type) as EntityComponent;
			ComponentTemplates.Add(type, value);
		}
		EntityComponent entityComponent = Activator.CreateInstance(type) as EntityComponent;
		if (!entityComponent.Create(entity, args))
		{
			return null;
		}
		return entityComponent;
	}

	public T? Create<T>(Entity entity, IEntityArgs? args = null) where T : EntityComponent, new()
	{
		if (entity.UsePool && !ComponentTemplates.ContainsKey(typeof(T)))
		{
			T value = new T();
			ComponentTemplates.Add(typeof(T), value);
		}
		T val = new T();
		if (!val.Create(entity, args))
		{
			return null;
		}
		return val;
	}

	public bool Destroy(Entity entity, EntityComponent component)
	{
		bool flag = component.Clear();
		if (!flag)
		{
			return false;
		}
		if (!entity.UsePool)
		{
			return flag;
		}
		return ClearComponent(component);
	}

	private bool ClearComponent(EntityComponent component)
	{
		Type type = component.GetType();
		ComponentTemplates.TryGetValue(type, out EntityComponent value);
		if (value == null)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)30, "清理不存在的组件类型", ("Component", (object)type.Name));
			return false;
		}
		return component.ClearComponent(value);
	}

	public static bool ClearObject(object? obj)
	{
		if ((obj == null || obj is Stat || obj is Delegate) ? true : false)
		{
			return true;
		}
		if (!(obj is IList list))
		{
			IClearable val = (IClearable)((obj is IClearable) ? obj : null);
			if (val == null)
			{
				if (!(obj is IDictionary dictionary))
				{
					if (obj is IClear clear)
					{
						return clear.ClearObject();
					}
					return false;
				}
				dictionary.Clear();
				return true;
			}
			val.Clear();
			return true;
		}
		list.Clear();
		return true;
	}

	public static bool ClearObject<TValue>(HashSet<TValue>? obj)
	{
		obj?.Clear();
		return true;
	}

	public static bool ClearObject<TValue>(TArray<TValue>? obj)
	{
		obj?.Empty(true);
		return true;
	}

	public static bool ClearObject<TValue>(TSet<TValue>? obj)
	{
		obj?.Empty(0);
		return true;
	}

	public static bool ClearObject<TKey, TValue>(TMap<TKey, TValue>? obj)
	{
		obj?.Empty(0);
		return true;
	}

	public static bool ClearObject<TKey, TValue>(ConditionalWeakTable<TKey, TValue>? obj) where TKey : class where TValue : class
	{
		return true;
	}

	public static bool ClearObject<T>(WeakSet<T>? obj) where T : class
	{
		return true;
	}

	public static bool ClearObject<TKey, TValue>(WeakMap<TKey, TValue>? obj) where TKey : class
	{
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		EntityComponentSystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static EntityComponentSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
