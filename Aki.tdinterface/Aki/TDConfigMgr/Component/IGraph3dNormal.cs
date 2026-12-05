using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGraph3dNormal : IGraph3dBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IGraph3dNormal? FbInstance;

	protected new IGraph3dNormal_SetValue? PocoInterface;

	private List<IGraph3dNodeBase> _NodesCache;

	private bool _NodesInited;

	private List<IGraph3dEdgeBase> _EdgesCache;

	private bool _EdgesInited;

	public override EGraph3dType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGraph3dType.Normal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override List<IGraph3dNodeBase> Nodes
	{
		get
		{
			if (_NodesInited)
			{
				return _NodesCache;
			}
			_NodesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IGraph3dNodeBase> nodes = FbInstance.Nodes;
				if (nodes != null)
				{
					_NodesCache = new List<IGraph3dNodeBase>(nodes.Count);
					for (int i = 0; i < nodes.Count; i++)
					{
						_NodesCache.Add(IGraph3dNodeBase.Create(nodes[i]));
					}
				}
			}
			else
			{
				_NodesCache = PocoInterface?.Nodes;
			}
			return _NodesCache;
		}
		set
		{
			GetOrCreatePoco().Nodes = value;
			_NodesInited = false;
		}
	}

	public override List<IGraph3dEdgeBase> Edges
	{
		get
		{
			if (_EdgesInited)
			{
				return _EdgesCache;
			}
			_EdgesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IGraph3dEdgeBase> edges = FbInstance.Edges;
				if (edges != null)
				{
					_EdgesCache = new List<IGraph3dEdgeBase>(edges.Count);
					for (int i = 0; i < edges.Count; i++)
					{
						_EdgesCache.Add(IGraph3dEdgeBase.Create(edges[i]));
					}
				}
			}
			else
			{
				_EdgesCache = PocoInterface?.Edges;
			}
			return _EdgesCache;
		}
		set
		{
			GetOrCreatePoco().Edges = value;
			_EdgesInited = false;
		}
	}

	private IGraph3dNormal_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGraph3dNormal 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGraph3dNormal_SetValue());
	}

	public static IGraph3dNormal Create(Aki.TDConfigMgr.Component.Fb.IGraph3dNormal? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGraph3dNormal
		{
			FbInstance = instance
		};
	}

	public static IGraph3dNormal CreateFromSetValue(IGraph3dNormal_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGraph3dNormal
		{
			PocoInterface = value
		};
	}

	public new IGraph3dNormal_SetValue ToSetValue()
	{
		return new IGraph3dNormal_SetValue
		{
			Type = Type,
			Nodes = Nodes,
			Edges = Edges
		};
	}
}
