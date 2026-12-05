using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class Graph3dComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.Graph3dComponent? FbInstance;

	protected new Graph3dComponent_SetValue? PocoInterface;

	private IGraph3dNormal _GraphConfigCache;

	private bool _GraphConfigInited;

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

	public virtual IGraph3dNormal GraphConfig
	{
		get
		{
			if (_GraphConfigInited)
			{
				return _GraphConfigCache;
			}
			_GraphConfigInited = true;
			if (FbInstance != null)
			{
				_GraphConfigCache = IGraph3dNormal.Create(FbInstance.GraphConfig);
			}
			else
			{
				_GraphConfigCache = PocoInterface?.GraphConfig;
			}
			return _GraphConfigCache;
		}
		set
		{
			GetOrCreatePoco().GraphConfig = value;
			_GraphConfigInited = false;
		}
	}

	private Graph3dComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("Graph3dComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new Graph3dComponent_SetValue());
	}

	public static Graph3dComponent Create(Aki.TDConfigMgr.Component.Fb.Graph3dComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new Graph3dComponent
		{
			FbInstance = instance
		};
	}

	public static Graph3dComponent CreateFromSetValue(Graph3dComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new Graph3dComponent
		{
			PocoInterface = value
		};
	}

	public new Graph3dComponent_SetValue ToSetValue()
	{
		return new Graph3dComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			GraphConfig = GraphConfig
		};
	}
}
