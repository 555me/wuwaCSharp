using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class FlowComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.FlowComponent? FbInstance;

	protected new FlowComponent_SetValue? PocoInterface;

	private PlayFlow _InitStateCache;

	private bool _InitStateInited;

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

	public virtual PlayFlow InitState
	{
		get
		{
			if (_InitStateInited)
			{
				return _InitStateCache;
			}
			_InitStateInited = true;
			if (FbInstance != null)
			{
				_InitStateCache = PlayFlow.Create(FbInstance.InitState);
			}
			else
			{
				_InitStateCache = PocoInterface?.InitState;
			}
			return _InitStateCache;
		}
		set
		{
			GetOrCreatePoco().InitState = value;
			_InitStateInited = false;
		}
	}

	private FlowComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FlowComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FlowComponent_SetValue());
	}

	public static FlowComponent Create(Aki.TDConfigMgr.Component.Fb.FlowComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FlowComponent
		{
			FbInstance = instance
		};
	}

	public static FlowComponent CreateFromSetValue(FlowComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FlowComponent
		{
			PocoInterface = value
		};
	}

	public new FlowComponent_SetValue ToSetValue()
	{
		return new FlowComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			InitState = InitState
		};
	}
}
