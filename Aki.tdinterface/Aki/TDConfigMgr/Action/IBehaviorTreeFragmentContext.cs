using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBehaviorTreeFragmentContext : IVarContext
{
	protected new Aki.TDConfigMgr.Action.Fb.IBehaviorTreeFragmentContext? FbInstance;

	protected new IBehaviorTreeFragmentContext_SetValue? PocoInterface;

	public override EVarContext Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (EVarContext)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private IBehaviorTreeFragmentContext_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBehaviorTreeFragmentContext 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBehaviorTreeFragmentContext_SetValue());
	}

	public static IBehaviorTreeFragmentContext Create(Aki.TDConfigMgr.Action.Fb.IBehaviorTreeFragmentContext? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBehaviorTreeFragmentContext
		{
			FbInstance = instance
		};
	}

	public static IBehaviorTreeFragmentContext CreateFromSetValue(IBehaviorTreeFragmentContext_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBehaviorTreeFragmentContext
		{
			PocoInterface = value
		};
	}

	public new IBehaviorTreeFragmentContext_SetValue ToSetValue()
	{
		return new IBehaviorTreeFragmentContext_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
