using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrackRuleTypeBase
{
	protected Aki.TDConfigMgr.Quest.Fb.ITrackRuleTypeBase? FbInstance;

	protected ITrackRuleTypeBase_SetValue? PocoInterface;

	public virtual ETrackRuleType Type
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

	private ITrackRuleTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrackRuleTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrackRuleTypeBase_SetValue());
	}

	public static ITrackRuleTypeBase Create(Aki.TDConfigMgr.Quest.Fb.ITrackRuleTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrackRuleTypeBase
		{
			FbInstance = instance
		};
	}

	public static ITrackRuleTypeBase CreateFromSetValue(ITrackRuleTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrackRuleTypeBase
		{
			PocoInterface = value
		};
	}

	public ITrackRuleTypeBase_SetValue ToSetValue()
	{
		return new ITrackRuleTypeBase_SetValue
		{
			Type = Type
		};
	}
}
