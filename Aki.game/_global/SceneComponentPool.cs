using System.Collections.Generic;
using UnrealEngine;

public class SceneComponentPool<T> where T : USceneComponent
{
	private readonly List<T> BasePoolInternal = new List<T>();

	private readonly List<T> UsedPoolInternal = new List<T>();

	protected USceneComponent? AttachComponentInternal;

	protected AActor? ActorInternal;

	protected int MaxPoolSize;

	protected virtual void ActiveComponent(T component)
	{
	}

	protected virtual void CleanComponent(T component)
	{
	}

	protected virtual T? CreateComponent()
	{
		return default;
	}

	public List<T> GetComponents(int num, bool bIncludeUsed = true, bool bCleanUsed = false)
	{
		int num2 = num;
		num2 = ((num2 > MaxPoolSize) ? MaxPoolSize : num2);
		int num3 = ((!bIncludeUsed) ? num2 : 0);
		List<T> list = new List<T>();
		if (bIncludeUsed)
		{
			int num4 = num2;
			int count = UsedPoolInternal.Count;
			if (num2 > count)
			{
				num4 = count;
				num3 = num2 - count;
			}
			else
			{
				int num5 = count - num2;
				for (int i = 0; i < num5; i++)
				{
					T component = UsedPoolInternal[UsedPoolInternal.Count - 1];
					UsedPoolInternal.RemoveAt(UsedPoolInternal.Count - 1);
					BasePoolPush(component);
				}
			}
			for (int j = 0; j < num4; j++)
			{
				PoolPushInternal(UsedPoolInternal[j], list, bResetComponent: false);
				if (bCleanUsed)
				{
					CleanComponent(UsedPoolInternal[j]);
				}
			}
		}
		if (num3 > 0)
		{
			int num6 = 0;
			int count2 = BasePoolInternal.Count;
			if (num3 > count2)
			{
				num6 = num3 - count2;
				num3 = count2;
			}
			for (int k = 0; k < num3; k++)
			{
				T component2 = BasePoolInternal[BasePoolInternal.Count - 1];
				BasePoolInternal.RemoveAt(BasePoolInternal.Count - 1);
				PoolPushInternal(component2, list, bResetComponent: false);
				UsedPoolPush(component2);
			}
			for (int l = 0; l < num6; l++)
			{
				T val = CreateComponent();
				if (val != null)
				{
					PoolPushInternal(val, list, bResetComponent: false);
					UsedPoolPush(val);
				}
			}
		}
		foreach (T item in list)
		{
			ActiveComponent(item);
		}
		return list;
	}

	public bool BackComponent(List<T> components)
	{
		bool result = true;
		foreach (T component in components)
		{
			if (UsedPoolInternal.Contains(component))
			{
				int index = UsedPoolInternal.IndexOf(component);
				BasePoolInternal.Add(component);
				UsedPoolInternal.RemoveAt(index);
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	public void Init(int maxSize, USceneComponent attachComponent, AActor actor, List<T> components, bool bInUsed = false, bool bResetComponent = false)
	{
		if (attachComponent == null || actor == null || maxSize <= 0)
		{
			return;
		}
		ActorInternal = actor;
		MaxPoolSize = maxSize;
		AttachComponentInternal = attachComponent;
		int count = components.Count;
		int num = ((maxSize < count) ? maxSize : count);
		for (int i = 0; i < num; i++)
		{
			T val = components[i];
			MeshComponentUtils.RelativeAttachComponentOnSafe((USceneComponent)(object)val, AttachComponentInternal);
			if (!PoolPush(val, bInUsed, bResetComponent))
			{
				break;
			}
		}
	}

	protected bool CheckPoolRange()
	{
		return BasePoolInternal.Count + UsedPoolInternal.Count < MaxPoolSize;
	}

	protected bool PoolPush(T component, bool bInUsed = false, bool bResetComponent = true)
	{
		if (!CheckPoolRange())
		{
			return false;
		}
		if (bInUsed)
		{
			BasePoolPush(component, bResetComponent);
		}
		else
		{
			UsedPoolPush(component, bResetComponent);
		}
		return true;
	}

	protected void BasePoolPush(T component, bool bResetComponent = true)
	{
		PoolPushInternal(component, BasePoolInternal, bResetComponent);
	}

	protected void UsedPoolPush(T component, bool bResetComponent = false)
	{
		PoolPushInternal(component, UsedPoolInternal, bResetComponent);
	}

	protected void PoolPushInternal(T component, List<T> pool, bool bResetComponent = true)
	{
		pool.Add(component);
		if (bResetComponent)
		{
			CleanComponent(component);
		}
	}

	public void Shrink()
	{
		foreach (T item in BasePoolInternal)
		{
			((UActorComponent)(object)item).K2_DestroyComponent((UObject)(object)ActorInternal);
		}
		BasePoolInternal.Clear();
	}

	public int GetUsedLength()
	{
		return UsedPoolInternal.Count;
	}
}
