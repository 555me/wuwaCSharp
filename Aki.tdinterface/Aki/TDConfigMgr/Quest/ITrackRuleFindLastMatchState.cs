using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrackRuleFindLastMatchState : ITrackRuleTypeBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.ITrackRuleFindLastMatchState? FbInstance;

	protected new ITrackRuleFindLastMatchState_SetValue? PocoInterface;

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

	private ITrackRuleFindLastMatchState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrackRuleFindLastMatchState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrackRuleFindLastMatchState_SetValue());
	}

	public static ITrackRuleFindLastMatchState Create(Aki.TDConfigMgr.Quest.Fb.ITrackRuleFindLastMatchState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrackRuleFindLastMatchState
		{
			FbInstance = instance
		};
	}

	public static ITrackRuleFindLastMatchState CreateFromSetValue(ITrackRuleFindLastMatchState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrackRuleFindLastMatchState
		{
			PocoInterface = value
		};
	}

	public new ITrackRuleFindLastMatchState_SetValue ToSetValue()
	{
		return new ITrackRuleFindLastMatchState_SetValue
		{
			Type = Type,
			State = State
		};
	}
}
