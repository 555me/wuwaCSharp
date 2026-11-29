using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Common.Model;
using CSharpScript.Game.NewWorld.SceneItem.Interface;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Controller;

[Controller(0)]
public class SceneItemGraphController : ControllerBase
{
	private bool DebugDrawActive;

	private static SceneItemGraphController? _Instance;

	public static SceneItemGraphController Instance => _Instance;

	public void Register(int entityId, ISceneItemGraph sceneItemGraph)
	{
		if (GraphModel.Instance.SceneItemGraphs != null)
		{
			GraphModel.Instance.SceneItemGraphs[entityId] = sceneItemGraph;
			if (GraphModel.Instance.SceneItemGraphs.Count == 1)
			{
				EventSystem.Instance.Add(EEventName.OnChangeModuleDebugLevel, (Delegate)new Action<string, int>(OnChangeModuleDebugLevel));
			}
		}
		int debugLevel = GetDebugLevel();
		if (debugLevel >= 4)
		{
			sceneItemGraph.DebugDraw(debugLevel);
		}
	}

	public void Unregister(int entityId)
	{
		Dictionary<int, ISceneItemGraph>? sceneItemGraphs = GraphModel.Instance.SceneItemGraphs;
		if (sceneItemGraphs != null && sceneItemGraphs.Remove(entityId))
		{
			if (GraphModel.Instance.SceneItemGraphs.Count == 0)
			{
				EventSystem.Instance.Remove(EEventName.OnChangeModuleDebugLevel, (Delegate)new Action<string, int>(OnChangeModuleDebugLevel));
			}
			RedrawAll();
		}
	}

	private int GetDebugLevel()
	{
		return SundryModel.Instance?.GetModuleDebugLevel("SceneItemGraphComponent") ?? 0;
	}

	private void OnChangeModuleDebugLevel(string key, int level)
	{
		if (!(key != "SceneItemGraphComponent"))
		{
			RedrawAll();
		}
	}

	private void RedrawAll()
	{
		UWorld world = GlobalData.World;
		if (DebugDrawActive && world != null)
		{
			UKismetSystemLibrary.FlushPersistentDebugLines((UObject)(object)world);
			UKismetSystemLibrary.FlushDebugStrings((UObject)(object)world);
		}
		DebugDrawActive = false;
		int debugLevel = GetDebugLevel();
		if (debugLevel < 4)
		{
			return;
		}
		IEnumerable<ISceneItemGraph> enumerable = GraphModel.Instance.SceneItemGraphs?.Values;
		foreach (ISceneItemGraph item in enumerable ?? Array.Empty<ISceneItemGraph>())
		{
			item.DebugDraw(debugLevel);
		}
		DebugDrawActive = (GraphModel.Instance.SceneItemGraphs?.Count ?? 0) > 0;
	}

	public ISceneItemGraph? GetGraphByEntityId(int entityId)
	{
		return GraphModel.Instance.SceneItemGraphs?.GetValueOrDefault(entityId);
	}

	public ISceneItemGraph? FindNearestGraph(Vector location, float maxDistance = 0f)
	{
		ISceneItemGraph result = null;
		double num = ((maxDistance > 0f) ? ((double)(maxDistance * maxDistance)) : double.MaxValue);
		IEnumerable<ISceneItemGraph> enumerable = GraphModel.Instance.SceneItemGraphs?.Values;
		foreach (ISceneItemGraph item in enumerable ?? Array.Empty<ISceneItemGraph>())
		{
			double? nearestNodeDistSquared = item.GetNearestNodeDistSquared(location);
			if (nearestNodeDistSquared.HasValue && nearestNodeDistSquared < num)
			{
				num = nearestNodeDistSquared.Value;
				result = item;
			}
		}
		return result;
	}

	public List<int> CollectCandidates(ISceneItemGraph graph, Vector selfLocation, float onNodeRadius)
	{
		int? nodeIdAtLocation = graph.GetNodeIdAtLocation(selfLocation, onNodeRadius);
		if (nodeIdAtLocation.HasValue)
		{
			return graph.GetNeighborNodeIds(nodeIdAtLocation.Value);
		}
		(int, int)? currentEdge = graph.GetCurrentEdge(selfLocation);
		if (!currentEdge.HasValue)
		{
			return new List<int>();
		}
		int num = 2;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = currentEdge.Value.Item1;
		num2++;
		span[num2] = currentEdge.Value.Item2;
		return list;
	}

	public static SceneItemGraphController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new SceneItemGraphController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SceneItemGraphController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
