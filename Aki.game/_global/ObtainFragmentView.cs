using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ObtainFragmentView : UiViewBase
{
	private class EComponents
	{
		public const int FragmentTexture = 0;

		public const int NameText = 1;

		public const int TimeText = 2;

		public const int ConfirmBtn = 3;
	}

	private FragmentMemoryCollectData? CurrentObtainCollectData;

	public ObtainFragmentView(UiViewInfo uiViewInfo)
		: base(uiViewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnConfirmBtnClick));
		BtnBindInfo = list2;
	}

	private void OnConfirmBtnClick()
	{
		if (CurrentObtainCollectData == null)
		{
			return;
		}
		FragmentMemoryTopicData topicData = CurrentObtainCollectData.GetTopicData();
		if (topicData == null)
		{
			return;
		}
		if (!topicData.GetUnlockState())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(topicData.GetConditionDesc());
			return;
		}
		CloseMe((bool _) =>
		{
			FragmentMemoryMainViewOpenData param = new FragmentMemoryMainViewOpenData
			{
				FragmentMemoryTopicData = CurrentObtainCollectData.GetTopicData(),
				CurrentSelectId = CurrentObtainCollectData.GetId()
			};
			FragmentMemoryModel.Instance.MemoryFragmentMainViewTryPlayAnimation = "Start02";
			UiManager.Instance.OpenView(EUiViewName.MemoryFragmentMainView, param);
		});
	}

	protected override void OnBeforeShow()
	{
		CommonPopViewBase commonPopViewBase = ChildPopView?.PopItem;
		if (commonPopViewBase != null && commonPopViewBase is FullScreenViewItem fullScreenViewItem)
		{
			fullScreenViewItem.SetCaptionTitleVisible(bVisible: false);
			fullScreenViewItem.SetCaptionTitleIconVisible(bVisible: false);
		}
		int id = (int)OpenParam;
		CurrentObtainCollectData = FragmentMemoryModel.Instance.GetCollectDataById(id);
		FragmentMemoryModel.Instance.CurrentUnlockCollectId = 0;
		RefreshView();
	}

	private void RefreshView()
	{
		RefreshFragmentTexture();
		RefreshName();
		RefreshTime();
	}

	private string GetFragmentTexture()
	{
		if (CurrentObtainCollectData == null)
		{
			return "";
		}
		return CurrentObtainCollectData.GetThemeBg();
	}

	private void RefreshFragmentTexture()
	{
		UUITexture texture = GetTexture(0);
		if (texture != null)
		{
			SetTextureByPath(GetFragmentTexture(), texture);
		}
	}

	private string GetName()
	{
		if (CurrentObtainCollectData == null)
		{
			return "";
		}
		return CurrentObtainCollectData.GetTitle();
	}

	private void RefreshName()
	{
		UUIText text = GetText(1);
		if (text != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, GetName());
		}
	}

	private string GetTime()
	{
		if (CurrentObtainCollectData == null)
		{
			return "";
		}
		return CurrentObtainCollectData.GetTimeText();
	}

	private void RefreshTime()
	{
		UUIText text = GetText(2);
		if (text != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "FragmentMemoryCollectTime", new _003C_003Ez__ReadOnlySingleElementList<object>(GetTime()));
		}
	}
}
