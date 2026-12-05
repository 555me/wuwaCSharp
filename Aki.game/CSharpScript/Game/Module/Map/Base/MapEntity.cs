using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Base;

public abstract class MapEntity
{
	protected readonly MapComponentContainer MapComponentContainer = new MapComponentContainer();

	protected PropertyMap<OneOf<int, string>, OneOf<Vector2D, FVector2D, int>> PropertyMap = new PropertyMap<OneOf<int, string>, OneOf<Vector2D, FVector2D, int>>();

	public void Init()
	{
		OnInit();
		MapComponentContainer.Init();
	}

	public void Tick(float delta)
	{
		MapComponentContainer.Tick(delta);
		OnTick();
	}

	public void Update()
	{
		MapComponentContainer.Update();
		OnUpdate();
	}

	public void Dispose()
	{
		MapComponentContainer.RemoveAll();
		OnDispose();
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnUpdate()
	{
	}

	protected virtual void OnTick()
	{
	}

	protected virtual void OnDispose()
	{
	}

	public T AddComponent<T>(EMapComponent componentType) where T : MapComponent
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return MapComponentContainer.AddComponent<T>(componentType, OneOf<MapComponent, CSharpScript.Game.Module.Map.Base.MapComponentContainer, MapEntity>.op_Implicit(this));
	}

	public T? GetComponent<T>(EMapComponent componentType) where T : MapComponent
	{
		return MapComponentContainer.GetComponent<T>(componentType);
	}

	public T GetOrAddComponent<T>(EMapComponent componentType) where T : MapComponent
	{
		T component = GetComponent<T>(componentType);
		if (component != null)
		{
			return component;
		}
		return AddComponent<T>(componentType);
	}

	public void EnsureComponent<T>(EMapComponent componentType) where T : MapComponent
	{
		GetOrAddComponent<T>(componentType);
	}

	public void RemoveComponent(EMapComponent componentType)
	{
		MapComponentContainer.RemoveComponent(componentType);
	}

	public void ReloadComponent<T>(EMapComponent componentType) where T : MapComponent
	{
		RemoveComponent(componentType);
		AddComponent<T>(componentType);
	}
}
