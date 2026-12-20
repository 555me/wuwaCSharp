using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBlackRockGunAbilityResponse
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBlackRockGunAbilityResponse Instance;

	private Aki.TDConfigMgr.Component.IBlackRockGunAbilityBase _AbilityCache;

	private bool _AbilityInited;

	private List<ActionInfo> _ResponseActionsCache;

	private bool _ResponseActionsInited;

	public virtual Aki.TDConfigMgr.Component.IBlackRockGunAbilityBase Ability
	{
		get
		{
			if (_AbilityInited)
			{
				return _AbilityCache;
			}
			_AbilityInited = true;
			_AbilityCache = ComponentReadHelper.ReadIBlackRockGunAbilityResponse_Ability(Instance);
			return _AbilityCache;
		}
	}

	public virtual List<ActionInfo> ResponseActions
	{
		get
		{
			if (_ResponseActionsInited)
			{
				return _ResponseActionsCache;
			}
			_ResponseActionsInited = true;
			int responseActionsLength = Instance.ResponseActionsLength;
			_ResponseActionsCache = new List<ActionInfo>(responseActionsLength);
			for (int i = 0; i < responseActionsLength; i++)
			{
				_ResponseActionsCache.Add(ActionInfo.Create(Instance.ResponseActions(i)));
			}
			return _ResponseActionsCache;
		}
	}

	public static IBlackRockGunAbilityResponse Create(Aki.UniverseEditor.Interface.Fbs.Component.IBlackRockGunAbilityResponse? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBlackRockGunAbilityResponse
		{
			Instance = instance.Value
		};
	}
}
