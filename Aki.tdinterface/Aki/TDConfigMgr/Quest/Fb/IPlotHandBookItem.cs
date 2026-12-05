using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IPlotHandBookItem
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IPlotHandBookItem Instance;

	private List<IPlotHandBookNode> _NodesCache;

	private bool _NodesInited;

	public virtual int Id => Instance.Id;

	public virtual List<IPlotHandBookNode> Nodes
	{
		get
		{
			if (_NodesInited)
			{
				return _NodesCache;
			}
			_NodesInited = true;
			int nodesLength = Instance.NodesLength;
			_NodesCache = new List<IPlotHandBookNode>(nodesLength);
			for (int i = 0; i < nodesLength; i++)
			{
				_NodesCache.Add(IPlotHandBookNode.Create(Instance.Nodes(i)));
			}
			return _NodesCache;
		}
	}

	public static IPlotHandBookItem Create(Aki.UniverseEditor.Interface.Fbs.Quest.IPlotHandBookItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlotHandBookItem
		{
			Instance = instance.Value
		};
	}
}
