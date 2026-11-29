using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class NoiseRemovalComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.NoiseRemovalComponent? FbInstance;

	protected new NoiseRemovalComponent_SetValue? PocoInterface;

	private List<INoiseRemovalNode> _NodesCache;

	private bool _NodesInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual List<INoiseRemovalNode> Nodes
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
				List<Aki.TDConfigMgr.Component.Fb.INoiseRemovalNode> nodes = FbInstance.Nodes;
				if (nodes != null)
				{
					_NodesCache = new List<INoiseRemovalNode>(nodes.Count);
					for (int i = 0; i < nodes.Count; i++)
					{
						_NodesCache.Add(INoiseRemovalNode.Create(nodes[i]));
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

	public virtual string CompleteState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CompleteState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.CompleteState;
		}
		set
		{
			GetOrCreatePoco().CompleteState = value;
		}
	}

	public virtual INoiseRemovalBoarderBase? NoiseRemovalBoarder
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NoiseRemovalBoarder;
			}
			return PocoInterface?.NoiseRemovalBoarder;
		}
		set
		{
			GetOrCreatePoco().NoiseRemovalBoarder = value;
		}
	}

	public virtual int? RotationAngle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RotationAngle;
			}
			return PocoInterface?.RotationAngle;
		}
		set
		{
			GetOrCreatePoco().RotationAngle = value;
		}
	}

	private NoiseRemovalComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("NoiseRemovalComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new NoiseRemovalComponent_SetValue());
	}

	public static NoiseRemovalComponent Create(Aki.TDConfigMgr.Component.Fb.NoiseRemovalComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new NoiseRemovalComponent
		{
			FbInstance = instance
		};
	}

	public static NoiseRemovalComponent CreateFromSetValue(NoiseRemovalComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new NoiseRemovalComponent
		{
			PocoInterface = value
		};
	}

	public new NoiseRemovalComponent_SetValue ToSetValue()
	{
		return new NoiseRemovalComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Nodes = Nodes,
			CompleteState = CompleteState,
			NoiseRemovalBoarder = NoiseRemovalBoarder,
			RotationAngle = RotationAngle
		};
	}
}
