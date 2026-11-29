using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrackRuleFindFirstNotMatchState : ITrackRuleTypeBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITrackRuleFindFirstNotMatchState? FbInstance;

	protected new ITrackRuleFindFirstNotMatchState_SetValue? PocoInterface;

	public override ETrackRuleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETrackRuleType.FindLastMatchState;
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

	private ITrackRuleFindFirstNotMatchState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrackRuleFindFirstNotMatchState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrackRuleFindFirstNotMatchState_SetValue());
	}

	public static ITrackRuleFindFirstNotMatchState Create(Aki.TDConfigMgr.Quest.Fb.ITrackRuleFindFirstNotMatchState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrackRuleFindFirstNotMatchState
		{
			FbInstance = instance
		};
	}

	public static ITrackRuleFindFirstNotMatchState CreateFromSetValue(ITrackRuleFindFirstNotMatchState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrackRuleFindFirstNotMatchState
		{
			PocoInterface = value
		};
	}

	public new ITrackRuleFindFirstNotMatchState_SetValue ToSetValue()
	{
		return new ITrackRuleFindFirstNotMatchState_SetValue
		{
			Type = Type,
			State = State
		};
	}
}
