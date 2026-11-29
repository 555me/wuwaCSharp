using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Map.Misc;

namespace CSharpScript.Game.Module.Map.Base;

public class MapComponentContainer
{
	private const int COMPONENT_TYPE_COUNT = 12;

	private readonly Dictionary<int, MapComponent> ComponentIdMap = new Dictionary<int, MapComponent>();

	private readonly List<MapComponent>?[] ComponentTypeArray = new List<MapComponent>[12];

	private readonly List<MapComponent> TickSnapshot = new List<MapComponent>();

	public T? AddComponent<T>(EMapComponent componentType, Nullable parent = null) where T : MapComponent
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		OneOf<MapComponent, MapComponentContainer, MapEntity> val = parent ?? OneOf<MapComponent, MapComponentContainer, MapEntity>.op_Implicit(this);
		T val2 = (T)Activator.CreateInstance(typeof(T), val);
		if (val2 != null && AddInternal(componentType, val2))
		{
			return val2;
		}
		return null;
	}

	private bool AddInternal(EMapComponent componentType, MapComponent component)
	{
		int componentId = component.ComponentId;
		if (!ComponentIdMap.TryAdd(componentId, component))
		{
			MapLogger.WarnOnce(componentId, (ELogAuthor)87, "[世界地图]MapComponentContainer.AddInternal->添加组件失败，重复组件Id", ("componentId", (object)componentId));
			return false;
		}
		List<MapComponent> list = ComponentTypeArray[(int)componentType];
		if (list == null)
		{
			list = new List<MapComponent>(4);
			ComponentTypeArray[(int)componentType] = list;
		}
		list.Add(component);
		component.Add();
		component.Enable = true;
		return true;
	}

	public T? GetComponent<T>(EMapComponent componentType) where T : MapComponent
	{
		List<MapComponent> list = ComponentTypeArray[(int)componentType];
		if (list == null || list.Count == 0)
		{
			return null;
		}
		if (list[0] is T result)
		{
			return result;
		}
		for (int i = 1; i < list.Count; i++)
		{
			if (list[i] is T result2)
			{
				return result2;
			}
		}
		return null;
	}

	public void RemoveComponent(EMapComponent componentType)
	{
		List<MapComponent> list = ComponentTypeArray[(int)componentType];
		if (list != null && list.Count != 0)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				MapComponent mapComponent = list[num];
				ComponentIdMap.Remove(mapComponent.ComponentId);
				mapComponent.Enable = false;
				mapComponent.Remove();
			}
			list.Clear();
		}
	}

	public void RemoveById(int componentId)
	{
		if (!ComponentIdMap.Remove(componentId, out MapComponent value))
		{
			return;
		}
		int componentType = (int)value.ComponentType;
		List<MapComponent> list = ComponentTypeArray[componentType];
		if (list != null)
		{
			int num = -1;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] == value)
				{
					num = i;
					break;
				}
			}
			if (num >= 0)
			{
				int num2 = list.Count - 1;
				if (num < num2)
				{
					list[num] = list[num2];
				}
				list.RemoveAt(num2);
			}
		}
		value.Enable = false;
		value.Remove();
	}

	public void RemoveAll()
	{
		foreach (MapComponent value in ComponentIdMap.Values)
		{
			value.Enable = false;
			value.Remove();
		}
		ComponentIdMap.Clear();
		for (int i = 0; i < 12; i++)
		{
			ComponentTypeArray[i]?.Clear();
		}
	}

	public void Init()
	{
		TickSnapshot.Clear();
		TickSnapshot.AddRange(ComponentIdMap.Values);
		for (int i = 0; i < TickSnapshot.Count; i++)
		{
			TickSnapshot[i].Init();
		}
		TickSnapshot.Clear();
	}

	public void Tick(float delta)
	{
		TickSnapshot.Clear();
		TickSnapshot.AddRange(ComponentIdMap.Values);
		for (int i = 0; i < TickSnapshot.Count; i++)
		{
			TickSnapshot[i].Tick(delta);
		}
		TickSnapshot.Clear();
	}

	public void Update()
	{
		TickSnapshot.Clear();
		TickSnapshot.AddRange(ComponentIdMap.Values);
		for (int i = 0; i < TickSnapshot.Count; i++)
		{
			TickSnapshot[i].Update();
		}
		TickSnapshot.Clear();
	}
}
