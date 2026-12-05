using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowIndex
{
	protected Aki.TDConfigMgr.Action.Fb.IFlowIndex? FbInstance;

	protected IFlowIndex_SetValue? PocoInterface;

	public virtual string FlowListName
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

	private IFlowIndex_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowIndex 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowIndex_SetValue());
	}

	public static IFlowIndex Create(Aki.TDConfigMgr.Action.Fb.IFlowIndex? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowIndex
		{
			FbInstance = instance
		};
	}

	public static IFlowIndex CreateFromSetValue(IFlowIndex_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowIndex
		{
			PocoInterface = value
		};
	}

	public IFlowIndex_SetValue ToSetValue()
	{
		return new IFlowIndex_SetValue
		{
			FlowListName = FlowListName,
			FlowId = FlowId
		};
	}
}
