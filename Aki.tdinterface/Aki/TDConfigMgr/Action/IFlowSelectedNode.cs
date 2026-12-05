using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowSelectedNode
{
	protected Aki.TDConfigMgr.Action.Fb.IFlowSelectedNode? FbInstance;

	protected IFlowSelectedNode_SetValue? PocoInterface;

	public virtual int FlowId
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

	public virtual int? StateId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StateId;
			}
			return PocoInterface?.StateId;
		}
		set
		{
			GetOrCreatePoco().StateId = value;
		}
	}

	private IFlowSelectedNode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowSelectedNode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowSelectedNode_SetValue());
	}

	public static IFlowSelectedNode Create(Aki.TDConfigMgr.Action.Fb.IFlowSelectedNode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowSelectedNode
		{
			FbInstance = instance
		};
	}

	public static IFlowSelectedNode CreateFromSetValue(IFlowSelectedNode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowSelectedNode
		{
			PocoInterface = value
		};
	}

	public IFlowSelectedNode_SetValue ToSetValue()
	{
		return new IFlowSelectedNode_SetValue
		{
			FlowId = FlowId,
			StateId = StateId
		};
	}
}
