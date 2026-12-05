using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class DropCatchDropItemDetailView : UiViewBase
{
	private DropCatchGameplayProxy? Proxy;

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<DropCatchDropItem, int>? ItemLayout;

	private int CurOpenLevelId;

	public DropCatchDropItemDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(USpineSkeletonAnimationComponent))
		};
	}

	protected override void OnBeforeCreate()
	{
		Proxy = OpenParam as DropCatchGameplayProxy;
		Proxy?.PauseGameplay("DropItemDetail");
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(0);
		if (item != null)
		{
			CaptionItem = new PopupCaptionItem(item);
			CaptionItem.SetCloseCallBack(() =>
			{
				Proxy?.ResumeGameplay("DropItemDetail");
				CloseMe();
			});
		}
		ItemLayout = new GenericLayout<DropCatchDropItem, int>((UUILayoutBase)(object)GetVerticalLayout(1), InitItem);
	}

	protected override void OnBeforeShow()
	{
		Proxy = OpenParam as DropCatchGameplayProxy;
		CurOpenLevelId = Proxy?.GetCurGameplayId() ?? 0;
		RefreshPreviewContent();
		SwitchContent();
		USpineSkeletonAnimationComponent? spine = GetSpine(4);
		if (spine != null)
		{
			spine.SetAnimation(0, EDropCatchRobotAnimState.IdleRight.ToEnumString(), true);
		}
	}

	private DropCatchDropItem InitItem()
	{
		return new DropCatchDropItem();
	}

	private void RefreshPreviewContent()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable dropCatchGameplayById = DropCatchConfig.Instance.GetDropCatchGameplayById(CurOpenLevelId);
		if (dropCatchGameplayById.HasValue)
		{
			GenericLayout<DropCatchDropItem, int>? itemLayout = ItemLayout;
			if (itemLayout != null)
			{
				DropCatchGameplay value = dropCatchGameplayById.Value;
				itemLayout.RefreshByData(value.DropItemList());
			}
		}
	}

	private void SwitchContent()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Nullable dropCatchGameplayById = DropCatchConfig.Instance.GetDropCatchGameplayById(CurOpenLevelId);
		if (dropCatchGameplayById.HasValue)
		{
			UUIText? text = GetText(3);
			if (text != null)
			{
				DropCatchGameplay value = dropCatchGameplayById.Value;
				text.ShowTextNew(value.Desc);
			}
		}
	}
}
