using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGraph3dBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGraph3dBase Instance;

	private List<IGraph3dNodeBase> _NodesCache;

	private bool _NodesInited;

	private List<IGraph3dEdgeBase> _EdgesCache;

	private bool _EdgesInited;

	public virtual EGraph3dType Type => (EGraph3dType)Instance.Type;

	public virtual List<IGraph3dNodeBase> Nodes
	{
		get
		{
			if (_NodesInited)
			{
				return _NodesCache;
			}
			_NodesInited = true;
			int nodesLength = Instance.NodesLength;
			_NodesCache = new List<IGraph3dNodeBase>(nodesLength);
			for (int i = 0; i < nodesLength; i++)
			{
				_NodesCache.Add(IGraph3dNodeBase.Create(Instance.Nodes(i)));
			}
			return _NodesCache;
		}
	}

	public virtual List<IGraph3dEdgeBase> Edges
	{
		get
		{
			if (_EdgesInited)
			{
				return _EdgesCache;
			}
			_EdgesInited = true;
			int edgesLength = Instance.EdgesLength;
			_EdgesCache = new List<IGraph3dEdgeBase>(edgesLength);
			for (int i = 0; i < edgesLength; i++)
			{
				_EdgesCache.Add(IGraph3dEdgeBase.Create(Instance.Edges(i)));
			}
			return _EdgesCache;
		}
	}

	public static IGraph3dBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IGraph3dBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGraph3dBase
		{
			Instance = instance.Value
		};
	}
}
