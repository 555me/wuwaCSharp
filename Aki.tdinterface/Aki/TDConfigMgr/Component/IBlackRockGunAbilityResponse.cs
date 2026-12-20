using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBlackRockGunAbilityResponse
{
	protected Aki.TDConfigMgr.Component.Fb.IBlackRockGunAbilityResponse? FbInstance;

	protected IBlackRockGunAbilityResponse_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _ResponseActionsCache;

	private bool _ResponseActionsInited;

	public virtual IBlackRockGunAbilityBase Ability
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Ability;
			}
			return PocoInterface?.Ability;
		}
		set
		{
			GetOrCreatePoco().Ability = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> ResponseActions
	{
		get
		{
			if (_ResponseActionsInited)
			{
				return _ResponseActionsCache;
			}
			_ResponseActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> responseActions = FbInstance.ResponseActions;
				if (responseActions != null)
				{
					_ResponseActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(responseActions.Count);
					for (int i = 0; i < responseActions.Count; i++)
					{
						_ResponseActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(responseActions[i]));
					}
				}
			}
			else
			{
				_ResponseActionsCache = PocoInterface?.ResponseActions;
			}
			return _ResponseActionsCache;
		}
		set
		{
			GetOrCreatePoco().ResponseActions = value;
			_ResponseActionsInited = false;
		}
	}

	private IBlackRockGunAbilityResponse_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IBlackRockGunAbilityResponse_SetValue());
	}

	public static IBlackRockGunAbilityResponse Create(Aki.TDConfigMgr.Component.Fb.IBlackRockGunAbilityResponse? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBlackRockGunAbilityResponse
		{
			FbInstance = instance
		};
	}

	public static IBlackRockGunAbilityResponse CreateFromSetValue(IBlackRockGunAbilityResponse_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBlackRockGunAbilityResponse
		{
			PocoInterface = value
		};
	}

	public IBlackRockGunAbilityResponse_SetValue ToSetValue()
	{
		return new IBlackRockGunAbilityResponse_SetValue
		{
			Ability = Ability,
			ResponseActions = ResponseActions
		};
	}
}
