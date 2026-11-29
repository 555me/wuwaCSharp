using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public class PathDrivenActorRuntimeContext
{
	public const int STAGNATION_SOURCE_ALL = 3;

	private readonly Dictionary<AActor, int> StagnatedActors = new Dictionary<AActor, int>();

	private int DataVersion;

	public int Version => DataVersion;

	public int StagnationCount => StagnatedActors.Count;

	public bool IsStagnated(AActor actor)
	{
		return StagnatedActors.ContainsKey(actor);
	}

	public bool MarkStagnated(AActor actor, EStagnationSource source)
	{
		int num = (StagnatedActors.TryGetValue(actor, out var value) ? value : 0);
		int num2 = num | (int)source;
		if (num2 == num)
		{
			return false;
		}
		StagnatedActors[actor] = num2;
		if (num != 0)
		{
			return false;
		}
		DataVersion++;
		return true;
	}

	public bool UnmarkStagnated(AActor actor, int sources)
	{
		if (!StagnatedActors.TryGetValue(actor, out var value))
		{
			return false;
		}
		int num = value & ~sources;
		if (num == value)
		{
			return false;
		}
		if (num != 0)
		{
			StagnatedActors[actor] = num;
			return false;
		}
		StagnatedActors.Remove(actor);
		DataVersion++;
		return true;
	}

	public void RemoveActor(AActor actor)
	{
		UnmarkStagnated(actor, 3);
	}

	public void Reset()
	{
		if (StagnatedActors.Count > 0)
		{
			StagnatedActors.Clear();
			DataVersion++;
		}
	}
}
