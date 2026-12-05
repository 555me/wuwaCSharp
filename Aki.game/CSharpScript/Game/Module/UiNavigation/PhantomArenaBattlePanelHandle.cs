using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiNavigation;

public class PhantomArenaBattlePanelHandle : SpecialPanelHandleBase
{
	private PhantomArenaBattleProxy ProxyInternal;

	private PhantomArenaBattleProxy Proxy
	{
		get
		{
			if (ProxyInternal == null)
			{
				ProxyInternal = UiManager.Instance.GetViewByName(EUiViewName.PhantomArenaBattleView)?.OpenParam as PhantomArenaBattleProxy;
			}
			return ProxyInternal;
		}
	}

	public PhantomArenaBattlePanelHandle(string type)
		: base(type)
	{
	}

	protected override List<TsUiNavigationBehaviorListener> OnGetSuitableNavigationListenerList(bool isDefault)
	{
		if (Proxy == null)
		{
			return new List<TsUiNavigationBehaviorListener>();
		}
		if (Proxy.SkillTriggerMask.IsInSkillInteract)
		{
			return GetListenerListBySkillInteract();
		}
		if (Proxy.IsInPanelInteract)
		{
			return GetListenerListByPanelInteract();
		}
		if (PhantomArenaBattleModel.Instance.OwnData.GetHandCardIdList().Count == 0)
		{
			return GetListenerListByBattle();
		}
		return GetListenerListByHand();
	}

	private List<TsUiNavigationBehaviorListener> GetListenerListBySkillInteract()
	{
		List<TsUiNavigationBehaviorListener> navigationListenerListByTypeList = GetNavigationListenerListByTypeList(new ENavigationSelectableDefine[2]
		{
			ENavigationSelectableDefine.PhantomArenaOpponentBattleToggle,
			ENavigationSelectableDefine.PhantomArenaOwnBattleToggle
		}, "GroupTarget");
		if (navigationListenerListByTypeList == null)
		{
			return new List<TsUiNavigationBehaviorListener>();
		}
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		foreach (TsUiNavigationBehaviorListener item in navigationListenerListByTypeList)
		{
			NavigationSelectableBase navigationComponent = item.GetNavigationComponent();
			switch (navigationComponent.GetType())
			{
			case ENavigationSelectableDefine.PhantomArenaOpponentBattleToggle:
				if (navigationComponent is NavigationPhantomArenaOpponentBattleToggle { IsInSkillInteract: not false })
				{
					list.Add(item);
				}
				break;
			case ENavigationSelectableDefine.PhantomArenaOwnBattleToggle:
				if (navigationComponent is NavigationPhantomArenaOwnBattleToggle { IsInSkillInteract: not false })
				{
					list.Add(item);
				}
				break;
			}
		}
		return list;
	}

	private List<TsUiNavigationBehaviorListener> GetListenerListByPanelInteract()
	{
		if (Proxy == null)
		{
			return new List<TsUiNavigationBehaviorListener>();
		}
		if (!Proxy.IsMainInVisible)
		{
			return new List<TsUiNavigationBehaviorListener>();
		}
		return GetNavigationListenerListByType(ENavigationSelectableDefine.PhantomArenaOwnBattleToggle);
	}

	private List<TsUiNavigationBehaviorListener> GetListenerListByBattle()
	{
		return GetNavigationListenerListByType(ENavigationSelectableDefine.PhantomArenaOwnBattleToggle);
	}

	private List<TsUiNavigationBehaviorListener> GetListenerListByHand()
	{
		return GetNavigationListenerListByType(ENavigationSelectableDefine.PhantomArenaOwnHandToggle);
	}

	public List<TsUiNavigationBehaviorListener> GetNavigationListenerListByType(ENavigationSelectableDefine type, string groupName = "GroupNor")
	{
		NavigationGroup navigationGroup = GetNavigationGroup(groupName);
		if (navigationGroup == null)
		{
			return new List<TsUiNavigationBehaviorListener>();
		}
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		foreach (TsUiNavigationBehaviorListener listener in navigationGroup.ListenerList)
		{
			if (listener.GetNavigationComponent().GetType() == type)
			{
				list.Add(listener);
			}
		}
		return list;
	}

	public List<TsUiNavigationBehaviorListener> GetNavigationListenerListByTypeList(ENavigationSelectableDefine[] typeList, string groupName)
	{
		NavigationGroup navigationGroup = GetNavigationGroup(groupName);
		if (navigationGroup == null)
		{
			return new List<TsUiNavigationBehaviorListener>();
		}
		List<TsUiNavigationBehaviorListener> list = new List<TsUiNavigationBehaviorListener>();
		foreach (TsUiNavigationBehaviorListener listener in navigationGroup.ListenerList)
		{
			ENavigationSelectableDefine type = listener.GetNavigationComponent().GetType();
			if (Array.IndexOf(typeList, type) >= 0)
			{
				list.Add(listener);
			}
		}
		return list;
	}
}
