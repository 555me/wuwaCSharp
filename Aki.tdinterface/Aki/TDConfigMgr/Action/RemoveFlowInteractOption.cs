using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RemoveFlowInteractOption : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RemoveFlowInteractOption? FbInstance;

	protected RemoveFlowInteractOption_SetValue? PocoInterface;

	private IFlowIndex _FlowCache;

	private bool _FlowInited;

	public virtual IFlowIndex Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			if (FbInstance != null)
			{
				_FlowCache = IFlowIndex.Create(FbInstance.Flow);
			}
			else
			{
				_FlowCache = PocoInterface?.Flow;
			}
			return _FlowCache;
		}
		set
		{
			GetOrCreatePoco().Flow = value;
			_FlowInited = false;
		}
	}

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

	public virtual string? InteractToken
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InteractToken;
			}
			return PocoInterface?.InteractToken;
		}
		set
		{
			GetOrCreatePoco().InteractToken = value;
		}
	}

	private RemoveFlowInteractOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RemoveFlowInteractOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RemoveFlowInteractOption_SetValue());
	}

	public static RemoveFlowInteractOption Create(Aki.TDConfigMgr.Action.Fb.RemoveFlowInteractOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RemoveFlowInteractOption
		{
			FbInstance = instance
		};
	}

	public static RemoveFlowInteractOption CreateFromSetValue(RemoveFlowInteractOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RemoveFlowInteractOption
		{
			PocoInterface = value
		};
	}

	public RemoveFlowInteractOption_SetValue ToSetValue()
	{
		return new RemoveFlowInteractOption_SetValue
		{
			Flow = Flow,
			EntityId = EntityId,
			InteractToken = InteractToken
		};
	}
}
