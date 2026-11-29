using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowStateIndex : IFlowIndex
{
	protected new Aki.TDConfigMgr.Action.Fb.IFlowStateIndex? FbInstance;

	protected new IFlowStateIndex_SetValue? PocoInterface;

	public override string FlowListName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FlowListName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.FlowListName;
		}
		set
		{
			GetOrCreatePoco().FlowListName = value;
		}
	}

	public override int FlowId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FlowId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FlowId;
		}
		set
		{
			GetOrCreatePoco().FlowId = value;
		}
	}

	public virtual int StateId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StateId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.StateId;
		}
		set
		{
			GetOrCreatePoco().StateId = value;
		}
	}

	private IFlowStateIndex_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowStateIndex 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowStateIndex_SetValue());
	}

	public static IFlowStateIndex Create(Aki.TDConfigMgr.Action.Fb.IFlowStateIndex? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowStateIndex
		{
			FbInstance = instance
		};
	}

	public static IFlowStateIndex CreateFromSetValue(IFlowStateIndex_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowStateIndex
		{
			PocoInterface = value
		};
	}

	public new IFlowStateIndex_SetValue ToSetValue()
	{
		return new IFlowStateIndex_SetValue
		{
			FlowListName = FlowListName,
			FlowId = FlowId,
			StateId = StateId
		};
	}
}
