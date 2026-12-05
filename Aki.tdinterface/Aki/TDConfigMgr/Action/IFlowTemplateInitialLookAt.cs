using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowTemplateInitialLookAt
{
	protected Aki.TDConfigMgr.Action.Fb.IFlowTemplateInitialLookAt? FbInstance;

	protected IFlowTemplateInitialLookAt_SetValue? PocoInterface;

	public virtual int ActorIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActorIndex;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ActorIndex;
		}
		set
		{
			GetOrCreatePoco().ActorIndex = value;
		}
	}

	public virtual IActorLookAtData Target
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

	private IFlowTemplateInitialLookAt_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowTemplateInitialLookAt 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowTemplateInitialLookAt_SetValue());
	}

	public static IFlowTemplateInitialLookAt Create(Aki.TDConfigMgr.Action.Fb.IFlowTemplateInitialLookAt? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowTemplateInitialLookAt
		{
			FbInstance = instance
		};
	}

	public static IFlowTemplateInitialLookAt CreateFromSetValue(IFlowTemplateInitialLookAt_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowTemplateInitialLookAt
		{
			PocoInterface = value
		};
	}

	public IFlowTemplateInitialLookAt_SetValue ToSetValue()
	{
		return new IFlowTemplateInitialLookAt_SetValue
		{
			ActorIndex = ActorIndex,
			Target = Target
		};
	}
}
