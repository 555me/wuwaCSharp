using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SilentResultItem : UiPanelBase
{
	private enum ESilentResultDefine
	{
		ExtendToggle,
		TargetPic,
		NotFoundItem,
		LvlTxt,
		NameTxt,
		TargetingIco,
		RedDotItem
	}

	private Action<int, UUIExtendToggle>? ResultCallback;

	private SilentAreaDetectionRecord? Data;

	private UUIExtendToggle? ExtendToggle;

	public SilentResultItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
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

	public void Update(SilentAreaDetectionRecord data)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		UUIText text = GetText(4);
		SilentAreaDetection conf = data.Conf;
		string name = conf.Name;
		LguiUtil.Instance.SetLocalTextNew(text, name);
		((UUIItem)GetText(3)).SetUIActive(false);
		((UUIItem)GetTexture(1)).SetUIActive(false);
		UUIItem item = GetItem(2);
		if (data.IsLock)
		{
			item.SetUIActive(true);
			((UUIItem)text).SetUIActive(false);
		}
		else
		{
			item.SetUIActive(false);
			((UUIItem)text).SetUIActive(true);
		}
		((UUIItem)GetSprite(5)).SetUIActive(data.IsTargeting);
		BindRedDot();
	}

	private void BindRedDot()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		RedDotController instance = RedDotController.Instance;
		UUIItem? item = GetItem(6);
		SilentAreaDetection conf = Data.Conf;
		instance.BindRedDot(ERedDotName.AdventureFirstAwardResult, item, null, conf.Id);
	}

	private void UnbindRedDot()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			RedDotController instance = RedDotController.Instance;
			UUIItem? item = GetItem(6);
			SilentAreaDetection conf = Data.Conf;
			instance.UnBindGivenUi(ERedDotName.AdventureFirstAwardResult, item, conf.Id);
		}
	}

	public void BindResultCallback(Action<int, UUIExtendToggle>? onResultCallback)
	{
		ResultCallback = onResultCallback;
	}

	public void OnClickExtendToggle(EToggleState state)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (ResultCallback != null)
		{
			Action<int, UUIExtendToggle>? resultCallback = ResultCallback;
			SilentAreaDetection conf = Data.Conf;
			resultCallback(conf.Id, ExtendToggle);
		}
	}
}
