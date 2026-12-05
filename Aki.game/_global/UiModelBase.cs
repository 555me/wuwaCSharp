using System;
using System.Collections.Generic;
using UnrealEngine;

public class UiModelBase
{
	private readonly OrderedDictionary<Type, UiModelComponentBase> ComponentMap = new OrderedDictionary<Type, UiModelComponentBase>();

	public readonly EUiModelUseWay UseWay;

	public readonly int Id;

	private readonly List<IUiModelVisible> VisibleComponents = new List<IUiModelVisible>();

	private readonly List<IUiModelSetDitherEffect> DitherComponents = new List<IUiModelSetDitherEffect>();

	private readonly List<IUiModelRenderingMaterialChange> RenderingMaterialChangeComponents = new List<IUiModelRenderingMaterialChange>();

	private readonly List<IUiModelSetPlanarReflectionRenderOffset> PlanarReflectionRenderOffsetComponents = new List<IUiModelSetPlanarReflectionRenderOffset>();

	public UiModelBase(int id, EUiModelUseWay useWay)
	{
		Id = id;
		UseWay = useWay;
	}

	public T? GetComponent<T>() where T : UiModelComponentBase
	{
		if (ComponentMap.TryGetValue(typeof(T), out UiModelComponentBase value))
		{
			return value as T;
		}
		return null;
	}

	public T? GetComponentByCtor<T>() where T : UiModelComponentBase
	{
		foreach (KeyValuePair<Type, UiModelComponentBase> item in ComponentMap)
		{
			if (item.Value is T result)
			{
				return result;
			}
		}
		return null;
	}

	public T? CheckGetComponent<T>() where T : UiModelComponentBase
	{
		T? component = GetComponent<T>();
		if (component == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Id", Id);
			buffer[1] = ("uiModelName", GetType().Name);
			buffer[2] = ("component", typeof(T).Name);
			instance.Error((ELogModule)29, (ELogAuthor)44, "获取组件失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		return component;
	}

	public void AddComponent(Type componentType)
	{
		UiModelComponentHandler value;
		if (ComponentMap.ContainsKey(componentType))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("uiModelName", GetType().Name);
			buffer[1] = ("componentName", componentType.Name);
			instance.Error((ELogModule)69, (ELogAuthor)44, "添加组件失败：组件已存在，请勿重复添加！", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (UiModelComponentDefine.Handlers.TryGetValue(componentType, out value))
		{
			UiModelComponentBase uiModelComponentBase = value(this);
			ComponentMap[componentType] = uiModelComponentBase;
			if (uiModelComponentBase is IUiModelVisible item)
			{
				VisibleComponents.Add(item);
			}
			if (uiModelComponentBase is IUiModelSetDitherEffect item2)
			{
				DitherComponents.Add(item2);
			}
			if (uiModelComponentBase is IUiModelRenderingMaterialChange item3)
			{
				RenderingMaterialChangeComponents.Add(item3);
			}
			if (uiModelComponentBase is IUiModelSetPlanarReflectionRenderOffset item4)
			{
				PlanarReflectionRenderOffsetComponents.Add(item4);
			}
		}
	}

	public void Init()
	{
		foreach (KeyValuePair<Type, UiModelComponentBase> item in ComponentMap)
		{
			item.Value.Init();
		}
	}

	public void Start()
	{
		foreach (KeyValuePair<Type, UiModelComponentBase> item in ComponentMap)
		{
			item.Value.Start();
		}
	}

	public void Tick(float deltaTime)
	{
		foreach (KeyValuePair<Type, UiModelComponentBase> item in ComponentMap)
		{
			if (item.Value.NeedTick)
			{
				item.Value.Tick(deltaTime);
			}
		}
	}

	public void End()
	{
		foreach (KeyValuePair<Type, UiModelComponentBase> item in ComponentMap)
		{
			item.Value.End();
		}
	}

	public void Clear()
	{
		foreach (KeyValuePair<Type, UiModelComponentBase> item in ComponentMap)
		{
			item.Value.Clear();
		}
		VisibleComponents.Clear();
		DitherComponents.Clear();
		PlanarReflectionRenderOffsetComponents.Clear();
	}

	public void OnVisibleChange(bool visible)
	{
		VisibleComponents.ForEach((IUiModelVisible c) =>
		{
			c.OnModelVisibleChange(visible);
		});
	}

	public void OnSetDitherEffect(float value)
	{
		DitherComponents.ForEach((IUiModelSetDitherEffect c) =>
		{
			c.OnModelDitherEffectChange(value);
		});
	}

	public void OnPlanarReflectionRenderOffsetChange(bool enable, Nullable offset)
	{
		PlanarReflectionRenderOffsetComponents.ForEach((IUiModelSetPlanarReflectionRenderOffset c) =>
		{
			c.OnModelPlanarReflectionRenderOffsetChange(enable, offset);
		});
	}

	public void OnRenderingMaterialAdd(int materialId, UObject data, bool isGroup, bool withAnimObject)
	{
		RenderingMaterialChangeComponents.ForEach((IUiModelRenderingMaterialChange c) =>
		{
			c.OnRenderingMaterialAdd(materialId, data, isGroup, withAnimObject);
		});
	}

	public void OnRenderingMaterialRemove(int materialId, bool isGroup, bool withAnimObject)
	{
		RenderingMaterialChangeComponents.ForEach((IUiModelRenderingMaterialChange c) =>
		{
			c.OnRenderingMaterialRemove(materialId, isGroup, withAnimObject);
		});
	}
}
