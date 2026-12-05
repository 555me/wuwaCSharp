using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SilentCategoryItem : UiPanelBase
{
	private enum ESilentCategoryDefine
	{
		ExtendToggle,
		TitleText,
		FlagSprite,
		RedDotItem
	}

	private UUIExtendToggle? ExtendToggle;

	private Action<int, UUIExtendToggle, bool>? CategoryCallback;

	private ISilentAreaTitleData? Data;

	private bool IsShowingSilentCategoryItem;

	public SilentCategoryItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickExtendToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ExtendToggle = GetExtendToggle(0);
		ExtendToggle.SetToggleState((EToggleState)0, false, false, false);
		ExtendToggle.OnPostAudioEvent.Bind((Action<string>)((string eventPath) =>
		{
			if (!string.IsNullOrEmpty(eventPath))
			{
				PostClickAudioEvent(eventPath);
			}
		}));
		ExtendToggle.OnPostAudioStateEvent.Bind((Action<EToggleAudioTransitionState, string>)((EToggleAudioTransitionState state, string eventPath) =>
		{
			if (!string.IsNullOrEmpty(eventPath))
			{
				PostClickAudioEvent(eventPath);
			}
		}));
	}

	protected override void OnBeforeDestroy()
	{
		UnbindRedDot();
		Data = null;
		((FScriptDelegate)ExtendToggle.OnPostAudioEvent).Unbind();
		((FScriptDelegate)ExtendToggle.OnPostAudioStateEvent).Unbind();
	}

	public void Update(ISilentAreaTitleData data, bool isShow)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		IsShowingSilentCategoryItem = isShow;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), Data.TitleName);
		GetExtendToggle(0).SetToggleState((EToggleState)(IsShowingSilentCategoryItem ? 1 : 0), false, false, false);
		BindRedDot();
	}

	private void BindRedDot()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.AdventureFirstAwardCategory, GetItem(3), null, Data.TypeDescription);
	}

	private void UnbindRedDot()
	{
		if (Data != null)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.AdventureFirstAwardCategory, GetItem(3), Data.TypeDescription);
		}
	}

	public void RefreshRedDot(bool isShow)
	{
		GetItem(3).SetUIActive(isShow);
	}

	public void BindCategoryCallback(Action<int, UUIExtendToggle, bool>? onCategoryCallback)
	{
		CategoryCallback = onCategoryCallback;
	}

	public void OnClickExtendToggle(EToggleState state)
	{
		IsShowingSilentCategoryItem = !IsShowingSilentCategoryItem;
		if (CategoryCallback != null)
		{
			CategoryCallback(Data.TypeDescription, ExtendToggle, IsShowingSilentCategoryItem);
		}
	}
}
