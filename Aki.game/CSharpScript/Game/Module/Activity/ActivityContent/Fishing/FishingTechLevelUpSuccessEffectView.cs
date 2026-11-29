using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingTechLevelUpSuccessEffectView : UiViewBase
{
	private class ERoleSuccessEffectNode
	{
		public const int TextScrollLayout = 0;

		public const int TextItem = 1;

		public const int Title = 2;

		public const int TipsText = 3;

		public const int TipsButton = 4;

		public const int TipsButton2 = 5;
	}

	private LevelUpSuccessEffectData Data;

	private GenericScrollViewNew<SuccessDescriptionItem, SingleText> EffectTextLayout;

	public FishingTechLevelUpSuccessEffectView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickButton));
		num++;
		span2[num] = (5, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		if (OpenParam != null)
		{
			Data = OpenParam as LevelUpSuccessEffectData;
			SetAudio();
		}
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(1);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
		Func<SuccessDescriptionItem> gridProxyCreateFunction = CreateTextItem;
		AActor owner = ((UActorComponent)item).GetOwner();
		EffectTextLayout = new GenericScrollViewNew<SuccessDescriptionItem, SingleText>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	protected override void OnBeforeShow()
	{
		SetTitle();
		SetViewContent();
		SetTipsText();
	}

	private void SetAudio()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		string text = Data?.AudioId;
		if (!StringUtils.IsEmpty(text))
		{
			Nullable audioPath = AudioConfig.Instance.GetAudioPath(text);
			object obj;
			if (!audioPath.HasValue)
			{
				obj = null;
			}
			else
			{
				Audio valueOrDefault = audioPath.GetValueOrDefault();
				obj = valueOrDefault.Path;
			}
			string audioEvent = (string)obj;
			SetAudioEvent(audioEvent);
		}
	}

	private void OnClickButton()
	{
		(Data?.ClickFunction)?.Invoke();
		CloseMe();
	}

	private SuccessDescriptionItem CreateTextItem()
	{
		return new SuccessDescriptionItem();
	}

	private void SetTipsText()
	{
		string text = Data?.ClickText ?? "Text_BackToView_Text";
		GetText(3).ShowTextNew(text);
	}

	private void SetTitle()
	{
		string text = Data?.Title ?? "Text_ActivedSucceed_Text";
		GetText(2).ShowTextNew(text);
	}

	private void SetViewContent()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (EffectTextLayout != null)
		{
			List<SingleText> list = Data?.TextList;
			if (list != null)
			{
				((ULGUIBehaviour)GetScrollViewWithScrollbar(0)).RootUIComp.Get().SetUIActive(true);
				EffectTextLayout.RefreshByData(list);
			}
			else
			{
				((ULGUIBehaviour)GetScrollViewWithScrollbar(0)).RootUIComp.Get().SetUIActive(false);
			}
		}
	}
}
