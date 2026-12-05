using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SevenHillsStageItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int BtnRoot = 0;

		public const int TextureImage = 1;

		public const int SpriteRomeNum = 2;

		public const int ItemFinish = 3;

		public const int ItemRedDot = 4;

		public const int SpriteLine = 5;

		public const int TextStageName = 6;

		public const int TextProgress = 7;

		public const int ItemLock = 8;

		public const int BtnGoto = 9;

		public const int TextLock = 10;

		public const int ItemTimeLock = 11;
	}

	private int StageId;

	public ActivityLongShanData? ActivityData;

	private TimerHandle? TimerHandle;

	public Action<int>? OnClickStageItem;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickStageBtn));
		num++;
		span2[num] = (9, new Action(OnClickGotoBtn));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshStageState);
		AddTimer();
	}

	private void AddTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			OnRefreshTimer();
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StageId = data;
		LongShanStage value = ConfigLongShanStageById.GetConfig(StageId, true).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(6), value.Title);
		SetTextureByPath(value.Picture, GetTexture(1));
		SetSpriteByPath(value.RomeNumSprite, GetSprite(2), setSize: false);
		RefreshStageState();
		RefreshLockText();
	}

	private void RefreshStageState()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !ActivityData.IsStageUnlock(StageId);
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		bool flag2 = ActivityData.IsStageReachOpenTime(StageId);
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag & flag2);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(flag && !flag2);
		}
		int progress = ActivityData.GetProgress(StageId);
		bool flag3 = progress == 100;
		UUIText? text = GetText(7);
		if (text != null)
		{
			text.SetText($"{progress}%", true);
		}
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive(flag3);
		}
		bool useChangeColor = flag | flag3;
		((UUIItem)GetText(6)).useChangeColor = useChangeColor;
		((UUIItem)GetText(7)).useChangeColor = useChangeColor;
		((UUIItem)GetSprite(5)).useChangeColor = useChangeColor;
		UUIItem? item4 = GetItem(4);
		if (item4 != null)
		{
			item4.SetUIActive(ActivityData.CheckStageRed(StageId));
		}
	}

	private void RefreshLockText()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (!ActivityData.IsStageUnlock(StageId))
		{
			if (!ActivityData.IsStageReachOpenTime(StageId))
			{
				long endTime = (ActivityData?.GetStageInfoByIdIncludeLock(StageId)).BeginOpenTime / 1000;
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew("QiqiuTheme_UnlockTime", (string)null);
				string text = ActivityModel.Instance.GetRemainTimeText(endTime, localTextNew) ?? "";
				UUIText? text2 = GetText(10);
				if (text2 != null)
				{
					text2.SetText(text, true);
				}
			}
			else
			{
				LongShanStage value = ConfigLongShanStageById.GetConfig(StageId, true).Value;
				string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(value.OpenConditionId);
				LguiUtil.Instance.SetLocalTextNew(GetText(10), conditionGroupHintText);
			}
		}
		else
		{
			RefreshStageState();
			RemoveTimer();
		}
	}

	private void OnRefreshTimer()
	{
		RefreshLockText();
	}

	private void OnRefreshStageState(int activityId)
	{
		if (activityId == ActivityData?.Id)
		{
			RefreshStageState();
		}
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshStageState));
		RemoveTimer();
	}

	private void RemoveTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void OnClickGotoBtn()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		bool? flag = ActivityData?.IsStageReachOpenTime(StageId);
		if (flag.HasValue && flag != false)
		{
			LongShanStage value = ConfigLongShanStageById.GetConfig(StageId, true).Value;
			SkipTaskManager.RunByConfigId(value.JumpId);
		}
	}

	private void OnClickStageBtn()
	{
		if (ActivityData.IsStageUnlock(StageId))
		{
			OnClickStageItem?.Invoke(StageId);
		}
	}
}
