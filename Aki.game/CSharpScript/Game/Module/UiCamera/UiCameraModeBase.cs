using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.UiCamera;

public abstract class UiCameraModeBase
{
	private readonly Dictionary<Type, UiCameraComponent> Components = new Dictionary<Type, UiCameraComponent>();

	private readonly List<UiCameraComponent> ComponentOrder = new List<UiCameraComponent>();

	private UiCameraHandleData? LastAppliedData;

	protected UiCamera Owner { get; private set; }

	public bool IsEntered { get; private set; }

	internal void Initialize(UiCamera owner)
	{
		Owner = owner;
		RegisterComponents();
		OnInitialize();
	}

	public void Enter()
	{
		if (IsEntered)
		{
			return;
		}
		IsEntered = true;
		foreach (UiCameraComponent item in ComponentOrder)
		{
			item.EnterMode();
		}
		OnEnter();
	}

	public void Exit()
	{
		if (IsEntered)
		{
			OnExit();
			for (int num = ComponentOrder.Count - 1; num >= 0; num--)
			{
				ComponentOrder[num].ExitMode();
			}
			IsEntered = false;
		}
	}

	public void Tick(float deltaTime)
	{
		OnTick(deltaTime);
		foreach (UiCameraComponent item in ComponentOrder)
		{
			item.Tick(deltaTime);
		}
	}

	public void Apply(UiCameraHandleData data)
	{
		LastAppliedData = data;
		OnApply(data);
		foreach (UiCameraComponent item in ComponentOrder)
		{
			item.Apply(data);
		}
	}

	public T GetComponent<T>() where T : UiCameraComponent
	{
		if (Components.TryGetValue(typeof(T), out UiCameraComponent value))
		{
			return (T)value;
		}
		throw new InvalidOperationException($"UiCamera component {typeof(T).Name} is not registered in {GetType().Name}.");
	}

	public T? TryGetComponent<T>() where T : UiCameraComponent
	{
		if (!Components.TryGetValue(typeof(T), out UiCameraComponent value))
		{
			return null;
		}
		return value as T;
	}

	public UiCameraHandleData? TryGetLastAppliedData()
	{
		return LastAppliedData;
	}

	public void Clear()
	{
		Exit();
		foreach (UiCameraComponent item in ComponentOrder)
		{
			item.Clear();
		}
		Components.Clear();
		ComponentOrder.Clear();
		LastAppliedData = null;
		OnClear();
	}

	protected void RegisterComponent(UiCameraComponent component)
	{
		component.Initialize(Owner, this);
		Components.Add(component.GetType(), component);
		ComponentOrder.Add(component);
	}

	protected abstract void RegisterComponents();

	protected virtual void OnInitialize()
	{
	}

	protected virtual void OnEnter()
	{
	}

	protected virtual void OnExit()
	{
	}

	protected virtual void OnTick(float deltaTime)
	{
	}

	protected virtual void OnApply(UiCameraHandleData data)
	{
	}

	protected virtual void OnClear()
	{
	}
}
