using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

public class SceneInteractPointManager : Singleton
{
	private int NextPointId = 1;

	private readonly HashSet<ISceneInteractPointSource> Sources = new HashSet<ISceneInteractPointSource>();

	private readonly Dictionary<int, ISceneInteractPoint> Points = new Dictionary<int, ISceneInteractPoint>();

	private WeakMap<ISceneInteractPoint, int> PointIds = new WeakMap<ISceneInteractPoint, int>();

	private readonly Dictionary<ISceneInteractPointSource, List<int>> SourcePointIds = new Dictionary<ISceneInteractPointSource, List<int>>();

	private readonly HashSet<Action<int>> PointRemovedListeners = new HashSet<Action<int>>();

	private static SceneInteractPointManager? _instance;

	public int PointSize => Points.Count;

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

	public void Register(ISceneInteractPointSource source)
	{
		if (!Sources.Add(source))
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (ISceneInteractPoint interactPoint in source.GetInteractPoints())
		{
			int num = NextPointId++;
			Points[num] = interactPoint;
			PointIds.Set(interactPoint, num);
			list.Add(num);
			interactPoint.Init();
		}
		SourcePointIds[source] = list;
	}

	public void Unregister(ISceneInteractPointSource source)
	{
		if (!Sources.Remove(source) || !SourcePointIds.TryGetValue(source, out List<int> value))
		{
			return;
		}
		foreach (int item in value)
		{
			if (Points.TryGetValue(item, out ISceneInteractPoint value2))
			{
				value2.Clear();
				PointIds.Remove(value2);
			}
			Points.Remove(item);
			NotifyPointRemoved(item);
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
			point.Value.Clear();
			NotifyPointRemoved(key);
		}
		Sources.Clear();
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
