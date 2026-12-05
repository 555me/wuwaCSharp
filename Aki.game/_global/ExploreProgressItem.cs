using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ExploreProgressItem : UiPanelBase
{
	private enum EChildType
	{
		NameText,
		ProgressText,
		ProgressBarSprite,
		MissionButtonItem,
		MissionButton,
		TipsItem,
		TipsButton,
		TipsText
	}

	private ExploreAreaItemData? ExploreAreaItemData;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnMissionButtonClicked));
		num++;
		span2[num] = (6, new Action(OnTipsButtonClicked));
		BtnBindInfo = list2;
	}

	private void OnMissionButtonClicked()
	{
		if (ExploreAreaItemData != null)
		{
			UiManager.Instance.OpenView(EUiViewName.ExploreMissionView, ExploreAreaItemData.AreaId);
		}
	}

	private void OnTipsButtonClicked()
	{
		int? num = ExploreAreaItemData?.GetPhantomSkillHelpId();
		if (num.HasValue)
		{
			HelpController.Instance.OpenHelpById(num.Value);
		}
	}

	public void Refresh(ExploreAreaItemData data)
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		ExploreAreaItemData = data;
		float num = data.GetProgress();
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.GetNameId());
		GetSprite(2).SetFillAmount(num / 100f);
		if (data.IsPercent())
		{
			GetText(1).SetText($"{Math.Floor(num)}%", true);
		}
		else
		{
			GetText(1).SetText($"{data.GetCurrentCount()}/{data.GetTotalCount()}", true);
		}
		GetItem(3).SetUIActive(data.ExploreType == EExploreType.AreaMission);
		if (data.IsCompleted())
		{
			GetItem(5).SetUIActive(false);
			return;
		}
		bool uIActive = data.HasPhantomSkill();
		GetItem(5).SetUIActive(uIActive);
		UUIText text = GetText(7);
		string text2 = null;
		if (data.GetIsPhantomSkillUnlock())
		{
			Nullable val = null;
			((UUIItem)text).SetChangeColor(false, ref val);
			text2 = data.GetUnlockTextId();
		}
		else
		{
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(true, ref val);
			text2 = data.GetLockTextId();
		}
		if (!string.IsNullOrEmpty(text2))
		{
			LguiUtil.Instance.SetLocalTextNew(text, text2);
		}
	}
}
