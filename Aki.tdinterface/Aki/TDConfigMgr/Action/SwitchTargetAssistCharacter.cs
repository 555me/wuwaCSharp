using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SwitchTargetAssistCharacter : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SwitchTargetAssistCharacter? FbInstance;

	protected SwitchTargetAssistCharacter_SetValue? PocoInterface;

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

	private SwitchTargetAssistCharacter_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new SwitchTargetAssistCharacter_SetValue());
	}

	public static SwitchTargetAssistCharacter Create(Aki.TDConfigMgr.Action.Fb.SwitchTargetAssistCharacter? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SwitchTargetAssistCharacter
		{
			FbInstance = instance
		};
	}

	public static SwitchTargetAssistCharacter CreateFromSetValue(SwitchTargetAssistCharacter_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SwitchTargetAssistCharacter
		{
			PocoInterface = value
		};
	}

	public SwitchTargetAssistCharacter_SetValue ToSetValue()
	{
		return new SwitchTargetAssistCharacter_SetValue
		{
			Id = Id
		};
	}
}
