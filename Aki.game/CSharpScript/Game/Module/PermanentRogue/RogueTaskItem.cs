using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueTaskItem : GridProxyAbstract<RogueTaskData>
{
	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private RogueTaskData TaskData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIScrollViewWithScrollbarComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickGetButton)) };
	}

	protected override void OnStart()
	{
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(6), CreatePropItem);
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnClickGetButton()
	{
		ActivityPermanentRogueController.Instance.RequestTaskAward(TaskData.Id);
	}

	public override void Refresh(RogueTaskData data, bool isSelected, int gridIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		TaskData = data;
		RewardScrollView.RefreshByData(data.GetRewardList());
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(data.IsFinished() && !data.IsTaken());
		GetItem(3).SetUIActive(data.IsTaken());
		((UUIItem)GetText(2)).SetUIActive(!data.IsTaken() && !data.IsFinished());
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(false);
		Nullable config = ConfigRogueResTaskById.GetConfig(data.Id, true);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		RogueResTask value = config.Value;
		instance.SetLocalTextNew(text, value.Text);
		if (data.Target > 0)
		{
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(true);
			}
			UUIText? text3 = GetText(5);
			if (text3 != null)
			{
				text3.SetText($"{data.Current}/{data.Target}", true);
			}
		}
		else
		{
			UUIText? text4 = GetText(5);
			if (text4 != null)
			{
				((UUIItem)text4).SetUIActive(false);
			}
		}
	}
}
