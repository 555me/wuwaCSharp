using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Activity;

internal class TabItem : GridProxyAbstract<KurotatoRewardTab>
{
	private enum ETab
	{
		Name,
		Toggle,
		RedPoint
	}

	private int TabIndex = -1;

	private Action<int>? OnTabClickCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshKurotatoLimitRewardData, (Action)RefreshTabNameText);
	}

	protected override void OnBeforeHide()
	{
		UnBindRedDot();
		EventSystem.Instance.Remove(EEventName.OnRefreshKurotatoLimitRewardData, (Action)RefreshTabNameText);
	}

	public override void Refresh(KurotatoRewardTab data, bool isSelected, int gridIndex)
	{
		TabIndex = data.Id;
		(int, int) limitedTimeTabRewardProgress = KurotatoActivityController.Instance.GetActivityData().GetLimitedTimeTabRewardProgress(TabIndex);
		int item = limitedTimeTabRewardProgress.Item1;
		int item2 = limitedTimeTabRewardProgress.Item2;
		string multiText = TextConfig.Instance.GetMultiText(data.Name);
		string text = $"{multiText}（{item}/{item2}）";
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		BindRedDot(ERedDotName.RedDotKurotatoLimitRewardTabItem, TabIndex);
	}

	private void RefreshTabNameText()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		(int, int) limitedTimeTabRewardProgress = KurotatoActivityController.Instance.GetActivityData().GetLimitedTimeTabRewardProgress(TabIndex);
		int item = limitedTimeTabRewardProgress.Item1;
		int item2 = limitedTimeTabRewardProgress.Item2;
		Nullable rewardTabConfigById = KurotatoConfig.Instance.GetRewardTabConfigById(TabIndex);
		if (rewardTabConfigById.HasValue)
		{
			TextConfig instance = TextConfig.Instance;
			KurotatoRewardTab value = rewardTabConfigById.Value;
			string multiText = instance.GetMultiText(value.Name);
			string text = $"{multiText}（{item}/{item2}）";
			UUIText? text2 = GetText(0);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
		}
	}

	public void BindRedDot(ERedDotName redDotName, int uId)
	{
		RedDotController.Instance.BindRedDot(redDotName, GetItem(2), null, uId);
	}

	public void UnBindRedDot()
	{
		RedDotController.Instance.UnBindRedDot(ERedDotName.RedDotKurotatoLimitRewardTabItem);
	}

	private void OnClickToggle(EToggleState state)
	{
		OnTabClickCallBack?.Invoke(TabIndex);
	}

	public void SetTabClickCallback(Action<int> callback)
	{
		OnTabClickCallBack = callback;
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleSelect(isSelected: false, fireEvent: false);
	}

	public void SetToggleSelect(bool isSelected, bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
		}
	}
}
