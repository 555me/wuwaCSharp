using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract.Point;

namespace Aki.Game.LevelGamePlay.SceneInteract;

public class SceneInteractPointManager : Singleton
{
	private readonly HashSet<Action<int>> PointRemovedListeners = new HashSet<Action<int>>();

	private readonly Dictionary<int, ISceneInteractPoint> Points = new Dictionary<int, ISceneInteractPoint>();

	private readonly Dictionary<ISceneInteractPointSource, List<int>> SourcePointIds = new Dictionary<ISceneInteractPointSource, List<int>>();

	private readonly HashSet<ISceneInteractPointSource> Sources = new HashSet<ISceneInteractPointSource>();

	private readonly Dictionary<int, ISceneInteractPoint> StatePoints = new Dictionary<int, ISceneInteractPoint>();

	private readonly Dictionary<int, IEntityPartInteractPoint> EntityPartPoints = new Dictionary<int, IEntityPartInteractPoint>();

	private int NextPointId = 1;

	private WeakMap<ISceneInteractPoint, int> PointIds = new WeakMap<ISceneInteractPoint, int>();

	private static SceneInteractPointManager? _instance;

	public int PointSize => Points.Count;

	public int StatePointSize => StatePoints.Count;

	public static SceneInteractPointManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SceneInteractPointManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool Register(ISceneInteractPointSource source)
	{
		if (!Sources.Add(source))
		{
			return false;
		}
		List<int> list = new List<int>();
		foreach (ISceneInteractPoint interactPoint in source.GetInteractPoints())
		{
			int num = NextPointId++;
			Points[num] = interactPoint;
			PointIds.Set(interactPoint, num);
			list.Add(num);
			interactPoint.Init();
			if (interactPoint is IScenePointInteractState)
			{
				StatePoints[num] = interactPoint;
			}
			if (interactPoint is IEntityPartInteractPoint value)
			{
				EntityPartPoints[num] = value;
			}
		}
		SourcePointIds[source] = list;
		return true;
	}

	public void Unregister(ISceneInteractPointSource source)
	{
		if (!Sources.Remove(source) || !SourcePointIds.TryGetValue(source, out List<int> value))
		{
			return;
		}
		foreach (int item in value)
		{
			StatePoints.Remove(item);
			EntityPartPoints.Remove(item);
			Points.TryGetValue(item, out ISceneInteractPoint value2);
			Points.Remove(item);
			NotifyPointRemoved(item);
			if (value2 != null)
			{
				value2.Clear();
				PointIds.Remove(value2);
			}
		}
		SourcePointIds.Remove(source);
	}

	public IEnumerable<ISceneInteractPointSource> GetSources()
	{
		return Sources;
	}

	public IReadOnlyDictionary<int, ISceneInteractPoint> GetPoints()
	{
		return Points;
	}

	public IReadOnlyDictionary<int, ISceneInteractPoint> GetStatePoints()
	{
		return StatePoints;
	}

	public IReadOnlyDictionary<int, IEntityPartInteractPoint> GetEntityPartPoints()
	{
		return EntityPartPoints;
	}

	public ISceneInteractPoint? GetPoint(int pointId)
	{
		return Points.GetValueOrDefault(pointId);
	}

	public int? GetPointId(ISceneInteractPoint point)
	{
		int value = default;
		if (!PointIds.TryGetValue(point, ref value))
		{
			return null;
		}
		return value;
	}

	public void AddPointRemovedListener(Action<int> listener)
	{
		PointRemovedListeners.Add(listener);
	}

	public void RemovePointRemovedListener(Action<int> listener)
	{
		PointRemovedListeners.Remove(listener);
	}

	public void Clear()
	{
		foreach (KeyValuePair<int, ISceneInteractPoint> point in Points)
		{
			int key = point.Key;
			ISceneInteractPoint value = point.Value;
			NotifyPointRemoved(key);
			value.Clear();
		}
		Sources.Clear();
		StatePoints.Clear();
		EntityPartPoints.Clear();
		Points.Clear();
		PointIds = new WeakMap<ISceneInteractPoint, int>();
		SourcePointIds.Clear();
		PointRemovedListeners.Clear();
		NextPointId = 1;
	}

	private void NotifyPointRemoved(int pointId)
	{
		foreach (Action<int> pointRemovedListener in PointRemovedListeners)
		{
			pointRemovedListener(pointId);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SceneInteractPointManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static SceneInteractPointManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
