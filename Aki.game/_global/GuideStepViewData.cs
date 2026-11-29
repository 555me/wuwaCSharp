using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Guide.StepInfo;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GuideStepViewData
{
	private bool ScrollViewEnable = true;

	private UUIScrollViewComponent? ScrollView;

	private readonly GuideStepInfo? Owner;

	private object? ViewConfInner;

	private List<UUIItem>? MultiAttachItems;

	private UiPanelBase? AttachedView;

	public bool IsAttachToBattleView;

	private UUIItem? AttachedUiItem;

	private UUIItem? AttachedUiItemForShow;

	public bool IsMultiAttach => MultiAttachItems != null;

	public object ViewConf
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			GuideStep config = Owner.Config;
			switch (config.ContentType)
			{
			case 4:
				ViewConfInner = GuideConfig.Instance.GetGuideFocus(Owner.Id);
				break;
			case 1:
				ViewConfInner = GuideConfig.Instance.GetGuideTips(Owner.Id);
				break;
			case 3:
				ViewConfInner = GuideConfig.Instance.GetGuideTutorial(Owner.Id);
				break;
			}
			if (ViewConfInner == null)
			{
				Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "引导步骤id找不到引导类型数据, 清检查配置", new ReadOnlySpan<(string, object)>(("this.Owner!.Id", (object)Owner.Id)));
			}
			return ViewConfInner;
		}
	}

	public UUIItem? GetAttachedUiItem()
	{
		return AttachedUiItem;
	}

	public void ResetAttachedUiItem()
	{
		AttachedUiItem = null;
	}

	public UUIItem? GetAttachedUiItemForShow()
	{
		return AttachedUiItemForShow ?? AttachedUiItem;
	}

	public List<UUIItem>? GetMultiAttachItems()
	{
		return MultiAttachItems;
	}

	public void SetAttachedUiItem(UUIItem? uiItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideStep config = Owner.Config;
		if (config.ContentType != 4)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, $"引导步骤 {Owner.Id} 的界面类型不是聚焦引导, 无法添加依附的Ui节点", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			AttachedUiItem = uiItem;
		}
	}

	public void SetAttachedUiItemForShow(UUIItem uiItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideStep config = Owner.Config;
		if (config.ContentType != 4)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, $"引导步骤 {Owner.Id} 的界面类型不是聚焦引导, 无法添加依附的Ui节点(显示用)", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			AttachedUiItemForShow = uiItem;
		}
	}

	public void SetMultiAttachItems(List<UUIItem>? uiItems)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideStep config = Owner.Config;
		if (config.ContentType != 4)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, $"引导步骤 {Owner.Id} 的界面类型不是聚焦引导, 无法添加依附的Ui节点", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			MultiAttachItems = uiItems;
		}
	}

	public void TryLockScrollView(UUIScrollViewComponent scrollView)
	{
		ScrollView = scrollView;
		ScrollViewEnable = ((ULGUIBehaviour)ScrollView).GetEnable();
		((ULGUIBehaviour)ScrollView).SetEnable(false);
	}

	public void TryUnLockScrollView()
	{
		if (ScrollView != null)
		{
			((ULGUIBehaviour)ScrollView).SetEnable(ScrollViewEnable);
		}
	}

	public UiPanelBase? GetAttachedView()
	{
		return AttachedView;
	}

	public void SetAttachedView(UiPanelBase value)
	{
		AttachedView = value;
	}

	public GuideStepViewData(GuideStepInfo owner)
	{
		Owner = owner;
	}

	public void Clear()
	{
		TryUnLockScrollView();
		AttachedView = null;
		AttachedUiItem = null;
		AttachedUiItemForShow = null;
		ScrollView = null;
	}
}
