using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapMapComponentContainer
{
	private readonly Dictionary<int, TrapMapComponentBase> ComponentIdMap = new Dictionary<int, TrapMapComponentBase>();

	private readonly Dictionary<ETrapDefenseMapComponent, List<TrapMapComponentBase>> ComponentTypeMap = new Dictionary<ETrapDefenseMapComponent, List<TrapMapComponentBase>>();

	public TrapMapComponentBase? AddComponent(ETrapDefenseMapComponent componentType, TrapMapEntity parent)
	{
		TrapMapComponentBase trapMapComponentBase = TrapDefenseDefine.towerMapComponentConstructors[componentType](parent);
		AddInternal(componentType, trapMapComponentBase);
		return trapMapComponentBase;
	}

	private bool AddInternal(ETrapDefenseMapComponent componentType, TrapMapComponentBase component)
	{
		int componentId = component.ComponentId;
		if (ComponentIdMap.ContainsKey(componentId))
		{
			Log.Instance.Warn((ELogModule)175, (ELogAuthor)87, "[塔防地图]TrapMapComponentContainer.AddInternal->添加组件失败，重复组件Id", new ReadOnlySpan<(string, object)>(("componentId", (object)componentId)));
			return false;
		}
		ComponentIdMap[componentId] = component;
		if (!ComponentTypeMap.ContainsKey(componentType))
		{
			List<TrapMapComponentBase> value = new List<TrapMapComponentBase>();
			ComponentTypeMap[componentType] = value;
		}
		ComponentTypeMap[componentType].Add(component);
		component.Add();
		component.Enable = true;
		return true;
	}

	public T? GetComponent<T>(ETrapDefenseMapComponent componentType) where T : TrapMapComponentBase
	{
		List<T> allGeneric = GetAllGeneric<T>(componentType);
		if (allGeneric != null && allGeneric.Count > 0)
		{
			return allGeneric[0];
		}
		return null;
	}

	public TrapMapComponentBase? GetComponentById(int componentId)
	{
		if (!ComponentIdMap.ContainsKey(componentId))
		{
			Log.Instance.Warn((ELogModule)175, (ELogAuthor)87, "[塔防地图]TrapMapComponentContainer.GetById->获取组件失败，不存在该组件Id", new ReadOnlySpan<(string, object)>(("componentId", (object)componentId)));
			return null;
		}
		return ComponentIdMap[componentId];
	}

	public T? GetComponentByFilter<T>(ETrapDefenseMapComponent componentType, Func<T, bool> filterFunc) where T : TrapMapComponentBase
	{
		List<T> allGeneric = GetAllGeneric<T>(componentType);
		if (allGeneric != null)
		{
			for (int i = 0; i < allGeneric.Count; i++)
			{
				if (filterFunc(allGeneric[i]))
				{
					return allGeneric[i];
				}
			}
		}
		return null;
	}

	public List<T>? GetAllGeneric<T>(ETrapDefenseMapComponent componentType) where T : TrapMapComponentBase
	{
		List<TrapMapComponentBase> all = GetAll(componentType);
		if (all != null)
		{
			List<T> list = new List<T>();
			for (int i = 0; i < all.Count; i++)
			{
				if (all[i] is T item)
				{
					list.Add(item);
				}
			}
			return list;
		}
		return null;
	}

	public List<TrapMapComponentBase>? GetAll(ETrapDefenseMapComponent componentType)
	{
		if (!ComponentTypeMap.ContainsKey(componentType))
		{
			Log.Instance.Warn((ELogModule)175, (ELogAuthor)87, "[塔防地图]MapComponentContainer.Get->获取组件失败，不存在该类型组件", new ReadOnlySpan<(string, object)>(("componentType", (object)componentType)));
			return null;
		}
		List<TrapMapComponentBase> list = ComponentTypeMap[componentType];
		if (list.Count <= 0 && !ComponentTypeMap.ContainsKey(componentType))
		{
			Log.Instance.Warn((ELogModule)175, (ELogAuthor)87, "[塔防地图]MapComponentContainer.Get->获取组件失败，不存在该类型组件", new ReadOnlySpan<(string, object)>(("componentType", (object)componentType)));
			return null;
		}
		return list;
	}

	public void RemoveComponent(ETrapDefenseMapComponent componentType)
	{
		List<TrapMapComponentBase> all = GetAll(componentType);
		if (all != null)
		{
			for (int num = all.Count - 1; num >= 0; num--)
			{
				TrapMapComponentBase trapMapComponentBase = all[num];
				int componentId = trapMapComponentBase.ComponentId;
				ComponentIdMap.Remove(componentId);
				all.RemoveAt(num);
				trapMapComponentBase.Enable = false;
				trapMapComponentBase.Remove();
			}
		}
	}

	public void RemoveAll()
	{
		foreach (KeyValuePair<int, TrapMapComponentBase> item in ComponentIdMap)
		{
			item.Value.Enable = false;
			item.Value.Remove();
		}
		ComponentIdMap.Clear();
		ComponentTypeMap.Clear();
	}

	public void Init()
	{
		foreach (KeyValuePair<int, TrapMapComponentBase> item in ComponentIdMap)
		{
			item.Value.Init();
		}
	}

	public void Tick(float delta)
	{
		foreach (KeyValuePair<int, TrapMapComponentBase> item in ComponentIdMap)
		{
			item.Value.Tick(delta);
		}
	}
}
