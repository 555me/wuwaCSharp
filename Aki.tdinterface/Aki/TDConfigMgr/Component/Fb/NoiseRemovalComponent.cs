using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class NoiseRemovalComponent : IComponentBase
{
	private INoiseRemovalComponent Instance;

	private List<INoiseRemovalNode> _NodesCache;

	private bool _NodesInited;

	private Aki.TDConfigMgr.Component.INoiseRemovalBoarderBase _NoiseRemovalBoarderCache;

	private bool _NoiseRemovalBoarderInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual List<INoiseRemovalNode> Nodes
	{
		get
		{
			if (_NodesInited)
			{
				return _NodesCache;
			}
			_NodesInited = true;
			int nodesLength = Instance.NodesLength;
			_NodesCache = new List<INoiseRemovalNode>(nodesLength);
			for (int i = 0; i < nodesLength; i++)
			{
				_NodesCache.Add(INoiseRemovalNode.Create(Instance.Nodes(i)));
			}
			return _NodesCache;
		}
	}

	public virtual string CompleteState => Instance.CompleteState;

	public virtual Aki.TDConfigMgr.Component.INoiseRemovalBoarderBase NoiseRemovalBoarder
	{
		get
		{
			if (_NoiseRemovalBoarderInited)
			{
				return _NoiseRemovalBoarderCache;
			}
			_NoiseRemovalBoarderInited = true;
			_NoiseRemovalBoarderCache = ComponentReadHelper.ReadNoiseRemovalComponent_NoiseRemovalBoarder(Instance);
			return _NoiseRemovalBoarderCache;
		}
	}

	public virtual int? RotationAngle
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.RotationAngle;
		}
	}

	public static NoiseRemovalComponent Create(INoiseRemovalComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new NoiseRemovalComponent
		{
			Instance = instance.Value
		};
	}
}
