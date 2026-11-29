namespace CSharpScript.Game.Module.TrapDefense;

public class TrapMapEntity
{
	protected readonly TrapMapComponentContainer MapComponentContainer = new TrapMapComponentContainer();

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

	public void Dispose()
	{
		MapComponentContainer.RemoveAll();
		OnDispose();
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnTick()
	{
	}

	protected virtual void OnDispose()
	{
	}

	public T? AddComponent<T>(ETrapDefenseMapComponent componentType) where T : TrapMapComponentBase
	{
		return MapComponentContainer.AddComponent(componentType, this) as T;
	}

	public T? GetComponent<T>(ETrapDefenseMapComponent componentType) where T : TrapMapComponentBase
	{
		return MapComponentContainer.GetComponent<T>(componentType);
	}

	public void RemoveComponent(ETrapDefenseMapComponent componentType)
	{
		MapComponentContainer.RemoveComponent(componentType);
	}
}
