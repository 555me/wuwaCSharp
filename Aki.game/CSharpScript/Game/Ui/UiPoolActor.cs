using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiPoolActor
{
	private AActor? ActorInternal;

	private readonly string PathInternal = "";

	private double EndTimeInternal;

	public AActor? Actor
	{
		get
		{
			return ActorInternal;
		}
		set
		{
			ActorInternal = value;
		}
	}

	public bool IsValid
	{
		get
		{
			AActor? actorInternal = ActorInternal;
			if (actorInternal == null)
			{
				return false;
			}
			return ((UnrealObject)actorInternal).IsValid();
		}
	}

	public UUIItem UiItem
	{
		get
		{
			AActor? actorInternal = ActorInternal;
			USceneComponent obj = ((actorInternal != null) ? actorInternal.RootComponent : null);
			return (UUIItem)(object)((obj is UUIItem) ? obj : null);
		}
	}

	public string Path => PathInternal;

	public double EndTime
	{
		get
		{
			return EndTimeInternal;
		}
		set
		{
			EndTimeInternal = value;
		}
	}

	public void Clear()
	{
		if (IsValid)
		{
			ActorSystem.Instance.Put("UiPoolActor.Clear", ActorInternal, (TClearFunction)null);
			ActorInternal = null;
		}
	}

	public UiPoolActor(string path)
	{
		PathInternal = path;
	}
}
