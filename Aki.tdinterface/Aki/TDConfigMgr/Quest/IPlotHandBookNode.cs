using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IPlotHandBookNode
{
	protected Aki.TDConfigMgr.Quest.Fb.IPlotHandBookNode? FbInstance;

	protected IPlotHandBookNode_SetValue? PocoInterface;

	private IFlowStateIndex _FlowCache;

	private bool _FlowInited;

	public virtual string TidTip
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidTip;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidTip;
		}
		set
		{
			GetOrCreatePoco().TidTip = value;
		}
	}

	public virtual IFlowStateIndex Flow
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
				_FlowCache = IFlowStateIndex.Create(FbInstance.Flow);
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

	public virtual bool IsHideUi
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsHideUi;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsHideUi;
		}
		set
		{
			GetOrCreatePoco().IsHideUi = value;
		}
	}

	private IPlotHandBookNode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlotHandBookNode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlotHandBookNode_SetValue());
	}

	public static IPlotHandBookNode Create(Aki.TDConfigMgr.Quest.Fb.IPlotHandBookNode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlotHandBookNode
		{
			FbInstance = instance
		};
	}

	public static IPlotHandBookNode CreateFromSetValue(IPlotHandBookNode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlotHandBookNode
		{
			PocoInterface = value
		};
	}

	public IPlotHandBookNode_SetValue ToSetValue()
	{
		return new IPlotHandBookNode_SetValue
		{
			TidTip = TidTip,
			Flow = Flow,
			IsHideUi = IsHideUi
		};
	}
}
