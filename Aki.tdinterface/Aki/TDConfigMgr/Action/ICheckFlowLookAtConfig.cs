using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICheckFlowLookAtConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ICheckFlowLookAtConfig? FbInstance;

	protected ICheckFlowLookAtConfig_SetValue? PocoInterface;

	private PlayFlow _FlowCache;

	private bool _FlowInited;

	private IEntityLookAtPerform _EntityLookAtPerformCache;

	private bool _EntityLookAtPerformInited;

	public virtual PlayFlow Flow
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
				_FlowCache = PlayFlow.Create(FbInstance.Flow);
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

	public virtual ICheckFlowLookAtTarget Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			return PocoInterface?.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	public virtual IEntityLookAtPerform? EntityLookAtPerform
	{
		get
		{
			if (_EntityLookAtPerformInited)
			{
				return _EntityLookAtPerformCache;
			}
			_EntityLookAtPerformInited = true;
			if (FbInstance != null)
			{
				_EntityLookAtPerformCache = IEntityLookAtPerform.Create(FbInstance.EntityLookAtPerform);
			}
			else
			{
				_EntityLookAtPerformCache = PocoInterface?.EntityLookAtPerform;
			}
			return _EntityLookAtPerformCache;
		}
		set
		{
			GetOrCreatePoco().EntityLookAtPerform = value;
			_EntityLookAtPerformInited = false;
		}
	}

	private ICheckFlowLookAtConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckFlowLookAtConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckFlowLookAtConfig_SetValue());
	}

	public static ICheckFlowLookAtConfig Create(Aki.TDConfigMgr.Action.Fb.ICheckFlowLookAtConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckFlowLookAtConfig
		{
			FbInstance = instance
		};
	}

	public static ICheckFlowLookAtConfig CreateFromSetValue(ICheckFlowLookAtConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckFlowLookAtConfig
		{
			PocoInterface = value
		};
	}

	public ICheckFlowLookAtConfig_SetValue ToSetValue()
	{
		return new ICheckFlowLookAtConfig_SetValue
		{
			Flow = Flow,
			Target = Target,
			EntityLookAtPerform = EntityLookAtPerform
		};
	}
}
