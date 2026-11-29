using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityGroupFailureArbitraryState : IEntityGroupFailureCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IEntityGroupFailureArbitraryState? FbInstance;

	protected new IEntityGroupFailureArbitraryState_SetValue? PocoInterface;

	public override EEntityGroupFailureCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEntityGroupFailureCondition.SequentialState;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	private IEntityGroupFailureArbitraryState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityGroupFailureArbitraryState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityGroupFailureArbitraryState_SetValue());
	}

	public static IEntityGroupFailureArbitraryState Create(Aki.TDConfigMgr.Component.Fb.IEntityGroupFailureArbitraryState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityGroupFailureArbitraryState
		{
			FbInstance = instance
		};
	}

	public static IEntityGroupFailureArbitraryState CreateFromSetValue(IEntityGroupFailureArbitraryState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityGroupFailureArbitraryState
		{
			PocoInterface = value
		};
	}

	public new IEntityGroupFailureArbitraryState_SetValue ToSetValue()
	{
		return new IEntityGroupFailureArbitraryState_SetValue
		{
			Type = Type,
			State = State
		};
	}
}
