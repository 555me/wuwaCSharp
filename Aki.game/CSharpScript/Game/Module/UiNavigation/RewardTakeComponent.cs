using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class RewardTakeComponent : HotKeyComponent
{
	private int IndexReward;

	private TsUiNavigationBehaviorListener? Listener;

	private RewardTakeDataCallback? LastNotTakenFunc;

	public RewardTakeComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	public void SetDataCallback(Func<object> callback)
	{
		LastNotTakenFunc = () => (int)callback();
	}

	protected override void OnPress(HotKeyMap config)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (Listener != null)
		{
			UUIItem uiItem = Listener.GetBehaviorComponent().RootUIComp.Get();
			UiNavigationNewController.Instance.SimulateClickItem(uiItem, null);
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (string.IsNullOrEmpty(bindButtonTag))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		int num = ((LastNotTakenFunc != null) ? LastNotTakenFunc() : 0);
		if (num <= 0)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			return;
		}
		if (IndexReward <= 0)
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
			List<TsUiNavigationBehaviorListener> activeListenerListByTag = viewHandle.GetActiveListenerListByTag(bindButtonTag);
			if (activeListenerListByTag.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < activeListenerListByTag.Count; i++)
			{
				TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = activeListenerListByTag[i];
				AActor owner = ((UActorComponent)tsUiNavigationBehaviorListener).GetOwner();
				if (IsLinkListener(owner))
				{
					IndexReward = i + 1;
					Listener = tsUiNavigationBehaviorListener;
					break;
				}
			}
		}
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, IndexReward == num);
	}

	protected override void OnClear()
	{
		base.OnClear();
		LastNotTakenFunc = null;
		IndexReward = 0;
		Listener = null;
	}
}
