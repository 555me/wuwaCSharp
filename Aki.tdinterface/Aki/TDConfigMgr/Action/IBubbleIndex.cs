using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBubbleIndex : IFlowIndex
{
	protected new Aki.TDConfigMgr.Action.Fb.IBubbleIndex? FbInstance;

	protected new IBubbleIndex_SetValue? PocoInterface;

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

	private IBubbleIndex_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBubbleIndex 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBubbleIndex_SetValue());
	}

	public static IBubbleIndex Create(Aki.TDConfigMgr.Action.Fb.IBubbleIndex? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBubbleIndex
		{
			FbInstance = instance
		};
	}

	public static IBubbleIndex CreateFromSetValue(IBubbleIndex_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBubbleIndex
		{
			PocoInterface = value
		};
	}

	public new IBubbleIndex_SetValue ToSetValue()
	{
		return new IBubbleIndex_SetValue
		{
			FlowListName = FlowListName,
			FlowId = FlowId,
			StateId = StateId
		};
	}
}
