using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class BehaviorFlowComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.BehaviorFlowComponent? FbInstance;

	protected new BehaviorFlowComponent_SetValue? PocoInterface;

	private IFlowInfo _FlowInfoCache;

	private bool _FlowInfoInited;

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

	public virtual bool? _Folded
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._Folded;
			}
			return PocoInterface?._folded;
		}
		set
		{
			GetOrCreatePoco()._folded = value;
		}
	}

	public virtual int InitStateId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitStateId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.InitStateId;
		}
		set
		{
			GetOrCreatePoco().InitStateId = value;
		}
	}

	public virtual IFlowInfo FlowInfo
	{
		get
		{
			if (_FlowInfoInited)
			{
				return _FlowInfoCache;
			}
			_FlowInfoInited = true;
			if (FbInstance != null)
			{
				_FlowInfoCache = IFlowInfo.Create(FbInstance.FlowInfo);
			}
			else
			{
				_FlowInfoCache = PocoInterface?.FlowInfo;
			}
			return _FlowInfoCache;
		}
		set
		{
			GetOrCreatePoco().FlowInfo = value;
			_FlowInfoInited = false;
		}
	}

	private BehaviorFlowComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("BehaviorFlowComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new BehaviorFlowComponent_SetValue());
	}

	public static BehaviorFlowComponent Create(Aki.TDConfigMgr.Component.Fb.BehaviorFlowComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new BehaviorFlowComponent
		{
			FbInstance = instance
		};
	}

	public static BehaviorFlowComponent CreateFromSetValue(BehaviorFlowComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new BehaviorFlowComponent
		{
			PocoInterface = value
		};
	}

	public new BehaviorFlowComponent_SetValue ToSetValue()
	{
		return new BehaviorFlowComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			_folded = _Folded,
			InitStateId = InitStateId,
			FlowInfo = FlowInfo
		};
	}
}
