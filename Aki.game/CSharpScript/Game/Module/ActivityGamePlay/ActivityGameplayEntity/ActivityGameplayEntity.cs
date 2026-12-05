using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity.Component;

namespace CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity;

public class ActivityGameplayEntity
{
	private readonly List<ActivityGameplayComponentBase> Components = new List<ActivityGameplayComponentBase>();

	private readonly Dictionary<Type, ActivityGameplayComponentBase> ComponentMap = new Dictionary<Type, ActivityGameplayComponentBase>();

	private bool IsInit;

	private bool IsEnd;

	public bool NeedTick
	{
		get
		{
			foreach (ActivityGameplayComponentBase component in Components)
			{
				if (component.NeedTick)
				{
					return true;
				}
			}
			return false;
		}
	}

	public void Init()
	{
		if (IsInit)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)78, "Entity重复执行Init", new ReadOnlySpan<(string, object)>(("entity", (object)GetType().Name)));
			return;
		}
		IsInit = true;
		foreach (ActivityGameplayComponentBase component in Components)
		{
			component.Init();
		}
	}

	public void Tick(float deltaTime)
	{
		if (!IsInit || IsEnd)
		{
			return;
		}
		foreach (ActivityGameplayComponentBase component in Components)
		{
			component.Tick(deltaTime);
		}
	}

	public void End()
	{
		if (IsEnd)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)78, "Entity重复执行End", new ReadOnlySpan<(string, object)>(("entity", (object)GetType().Name)));
			return;
		}
		IsEnd = true;
		for (int num = Components.Count - 1; num >= 0; num--)
		{
			Components[num].End();
		}
		Components.Clear();
		ComponentMap.Clear();
	}

	public void AddComponent(Type ctor, object? args = null)
	{
		if (IsInit)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("entity", GetType().Name);
			buffer[1] = ("component", ctor.Name);
			instance.Error((ELogModule)9, (ELogAuthor)78, "实体已 Init，不能再添加组件", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Type[] componentDependencies = ActivityGameplayComponentConstant.GetComponentDependencies(ctor);
		if (componentDependencies != null)
		{
			Type[] array = componentDependencies;
			foreach (Type type in array)
			{
				if (!ComponentMap.ContainsKey(type))
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("entity", GetType().Name);
					buffer2[1] = ("component", ctor.Name);
					buffer2[2] = ("dependence", type.Name);
					instance2.Error((ELogModule)9, (ELogAuthor)78, "添加组件检查依赖失败", (ReadOnlySpan<(string, object)>)buffer2);
					return;
				}
			}
		}
		Type type2 = ctor;
		while (type2 != null && type2 != typeof(ActivityGameplayComponentBase) && (!type2.IsGenericType || !(type2.GetGenericTypeDefinition() == typeof(ActivityGameplayComponentBase<>))))
		{
			if (ComponentMap.TryGetValue(type2, out ActivityGameplayComponentBase value))
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
				buffer3[0] = ("entity", GetType().Name);
				buffer3[1] = ("AddComponent", ctor.Name);
				buffer3[2] = ("ExistComponent", value.GetType().Name);
				buffer3[3] = ("ConflictSlot", type2.Name);
				instance3.Error((ELogModule)9, (ELogAuthor)78, "添加组件失败：与已有组件在同一继承链上冲突", (ReadOnlySpan<(string, object)>)buffer3);
				return;
			}
			type2 = type2.BaseType;
		}
		ActivityGameplayComponentBase activityGameplayComponentBase = (ActivityGameplayComponentBase)Activator.CreateInstance(ctor);
		activityGameplayComponentBase.Create(this, args);
		Components.Add(activityGameplayComponentBase);
		type2 = ctor;
		while (type2 != null && type2 != typeof(ActivityGameplayComponentBase) && (!type2.IsGenericType || !(type2.GetGenericTypeDefinition() == typeof(ActivityGameplayComponentBase<>))))
		{
			ComponentMap[type2] = activityGameplayComponentBase;
			type2 = type2.BaseType;
		}
	}

	public T? GetComponent<T>() where T : ActivityGameplayComponentBase
	{
		if (!ComponentMap.TryGetValue(typeof(T), out ActivityGameplayComponentBase value))
		{
			return null;
		}
		return (T)value;
	}

	public T? CheckGetComponent<T>() where T : ActivityGameplayComponentBase
	{
		T? component = GetComponent<T>();
		if (component == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("entity", GetType().Name);
			buffer[1] = ("component", typeof(T).Name);
			instance.Error((ELogModule)9, (ELogAuthor)78, "获取组件失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		return component;
	}
}
