using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IPlotHandBookItem
{
	protected Aki.TDConfigMgr.Quest.Fb.IPlotHandBookItem? FbInstance;

	protected IPlotHandBookItem_SetValue? PocoInterface;

	private List<IPlotHandBookNode> _NodesCache;

	private bool _NodesInited;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual List<IPlotHandBookNode> Nodes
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
				List<Aki.TDConfigMgr.Quest.Fb.IPlotHandBookNode> nodes = FbInstance.Nodes;
				if (nodes != null)
				{
					_NodesCache = new List<IPlotHandBookNode>(nodes.Count);
					for (int i = 0; i < nodes.Count; i++)
					{
						_NodesCache.Add(IPlotHandBookNode.Create(nodes[i]));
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

	private IPlotHandBookItem_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlotHandBookItem 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlotHandBookItem_SetValue());
	}

	public static IPlotHandBookItem Create(Aki.TDConfigMgr.Quest.Fb.IPlotHandBookItem? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlotHandBookItem
		{
			FbInstance = instance
		};
	}

	public static IPlotHandBookItem CreateFromSetValue(IPlotHandBookItem_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlotHandBookItem
		{
			PocoInterface = value
		};
	}

	public IPlotHandBookItem_SetValue ToSetValue()
	{
		return new IPlotHandBookItem_SetValue
		{
			Id = Id,
			Nodes = Nodes
		};
	}
}
