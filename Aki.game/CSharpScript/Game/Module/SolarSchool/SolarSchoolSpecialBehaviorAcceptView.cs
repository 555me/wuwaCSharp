using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolSpecialBehaviorAcceptView : SolarSchoolHideHudViewBase
{
	private class EComponents
	{
		public const int Caption = 0;

		public const int Date = 1;

		public const int ScorePanel = 2;

		public const int TxtTime = 3;

		public const int TxtTitle = 4;

		public const int PnlStarLayout = 5;

		public const int SprStarItem = 6;

		public const int PnlCheck = 7;

		public const int BtnConfirm = 8;

		public const int PnlConditionLayout = 9;

		public const int ConditionItem = 10;

		public const int PnlRewardLayout = 11;

		public const int RewardItem = 12;

		public const int TxtRewardContent = 13;

		public const int TxtGoalContent = 14;

		public const int TxtDeadline = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolSpecialBehaviorAcceptView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolSpecialBehaviorAcceptView solarSchoolSpecialBehaviorAcceptView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolSpecialBehaviorAcceptView.Caption = new SolarSchoolCaptionItem();
					solarSchoolSpecialBehaviorAcceptView.Caption.SetNavCallbacks(solarSchoolSpecialBehaviorAcceptView.CloseSelf, null);
					solarSchoolSpecialBehaviorAcceptView.Date = new SolarSchoolDateItem();
					solarSchoolSpecialBehaviorAcceptView.ScorePanel = new SolarSchoolAttrPanel();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						solarSchoolSpecialBehaviorAcceptView.Caption.CreateThenShowByActorAsync(((UActorComponent)solarSchoolSpecialBehaviorAcceptView.GetItem(0)).GetOwner()),
						solarSchoolSpecialBehaviorAcceptView.Date.CreateThenShowByActorAsync(((UActorComponent)solarSchoolSpecialBehaviorAcceptView.GetItem(1)).GetOwner()),
						solarSchoolSpecialBehaviorAcceptView.ScorePanel.CreateThenShowByActorAsync(((UActorComponent)solarSchoolSpecialBehaviorAcceptView.GetItem(2)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				solarSchoolSpecialBehaviorAcceptView.Caption.SetBackVisible(visible: true);
				solarSchoolSpecialBehaviorAcceptView.Caption.SetSetVisible(visible: false);
				solarSchoolSpecialBehaviorAcceptView.Caption.SetTipCostVisible(visible: true);
				solarSchoolSpecialBehaviorAcceptView.Caption.SetHelpGroupId(0);
				solarSchoolSpecialBehaviorAcceptView.CreateStarLayout();
				solarSchoolSpecialBehaviorAcceptView.CreateConditionLayout();
				solarSchoolSpecialBehaviorAcceptView.CreateRewardLayout();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const int MinConditionCount = 5;

	private SolarSchoolCaptionItem? Caption;

	private SolarSchoolDateItem? Date;

	private SolarSchoolAttrPanel? ScorePanel;

	private GenericLayout<SolarSchoolStarItem, bool>? StarLayout;

	private int StarAnimationVersion;

	private GenericLayout<SolarSchoolSpecialBehaviorConditionItem, SolarSchoolAttrRequire?>? ConditionLayout;

	private GenericLayout<SolarSchoolSpecialBehaviorRewardItem, SolarSchoolReward>? RewardLayout;

	private int BehaviorId;

	private bool HideClose;

	private Action? OnAccepted;

	public SolarSchoolSpecialBehaviorAcceptView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIGridLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIGridLayout));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickConfirm));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		StopStarAnimation();
	}

	protected override void OnBeforeDestroy()
	{
		StopStarAnimation();
		SolarSchoolGamePlayModel.Instance.RootViewModel?.SnapTimeDisplay?.Invoke();
	}

	protected override void OnBeforeShow()
	{
		SolarSchoolTimeData timeData = SolarSchoolGamePlayModel.Instance.TimeData;
		Date?.SetDateByDayIndex(timeData.DayIndex, timeData.DisplaySlot);
		ScorePanel?.RefreshAttr();
		if (!(OpenParam is SolarSchoolSpecialBehaviorAcceptParam solarSchoolSpecialBehaviorAcceptParam))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批接取界面打开参数缺失或类型错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BehaviorId = solarSchoolSpecialBehaviorAcceptParam.BehaviorId;
		HideClose = solarSchoolSpecialBehaviorAcceptParam.HideClose;
		OnAccepted = solarSchoolSpecialBehaviorAcceptParam.OnAccepted;
		Caption?.SetBackVisible(!solarSchoolSpecialBehaviorAcceptParam.HideClose);
		Refresh();
		if (solarSchoolSpecialBehaviorAcceptParam.HideClose && !SolarSchoolSpecialBehaviorCenter.Instance.CanAccept(BehaviorId))
		{
			SolarSchoolSpecialBehaviorCenter.Instance.LogAcceptFail(BehaviorId, "特批接取界面无关闭按钮但不满足接取条件，玩家将卡死");
		}
	}

	private void CreateStarLayout()
	{
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(5);
		UUISprite? sprite = GetSprite(6);
		AActor obj = ((sprite != null) ? ((UActorComponent)sprite).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (horizontalLayout != null && val != null)
		{
			StarLayout = new GenericLayout<SolarSchoolStarItem, bool>((UUILayoutBase)(object)horizontalLayout, () => new SolarSchoolStarItem(), val);
		}
	}

	private void CreateConditionLayout()
	{
		UUIGridLayout gridLayout = GetGridLayout(9);
		UUIItem? item = GetItem(10);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (gridLayout != null && val != null)
		{
			ConditionLayout = new GenericLayout<SolarSchoolSpecialBehaviorConditionItem, SolarSchoolAttrRequire?>((UUILayoutBase)(object)gridLayout, () => new SolarSchoolSpecialBehaviorConditionItem(), val);
		}
	}

	private void CreateRewardLayout()
	{
		UUIGridLayout gridLayout = GetGridLayout(11);
		UUIItem? item = GetItem(12);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (gridLayout != null && val != null)
		{
			RewardLayout = new GenericLayout<SolarSchoolSpecialBehaviorRewardItem, SolarSchoolReward>((UUILayoutBase)(object)gridLayout, () => new SolarSchoolSpecialBehaviorRewardItem(), val);
		}
	}

	private void Refresh()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolSpecialBehaviorCenter instance = SolarSchoolSpecialBehaviorCenter.Instance;
		SolarSchoolPlayerData playerData = SolarSchoolGamePlayModel.Instance.PlayerData;
		Nullable currentLevelRow = playerData.GetCurrentLevelRow(BehaviorId);
		if (currentLevelRow.HasValue)
		{
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.SetText(playerData.GetBehaviorNameWithLevel(BehaviorId), true);
			}
			UUIText? text2 = GetText(14);
			SolarSchoolBehavior value;
			if (text2 != null)
			{
				value = currentLevelRow.Value;
				text2.SetText(SolarSchoolUtils.GetTextWithPlaceholder(value.TargetText), true);
			}
			UUIText? text3 = GetText(13);
			if (text3 != null)
			{
				value = currentLevelRow.Value;
				text3.SetText(SolarSchoolUtils.GetTextWithPlaceholder(value.DescText), true);
			}
			value = currentLevelRow.Value;
			RefreshStars(value.StarLevel);
			RefreshDeadline(instance);
			value = currentLevelRow.Value;
			RefreshReward(value.RewardFinish);
			ConditionLayout?.RefreshByData(BuildConditionDisplayList(instance.GetAcceptAttrRequireList(BehaviorId)));
			UUIButtonComponent? button = GetButton(8);
			if (button != null)
			{
				((ULGUIBehaviour)button).SetEnable(instance.CanAccept(BehaviorId));
			}
		}
	}

	private void RefreshReward(int rewardGroupId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolReward> list = new List<SolarSchoolReward>();
		foreach (SolarSchoolReward item in SolarSchoolRewardCenter.Instance.GetRewardPreview(rewardGroupId))
		{
			SolarSchoolReward current = item;
			if (current.RewardType == 4)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("behaviorId", BehaviorId);
				buffer[1] = ("rewardGroupId", rewardGroupId);
				buffer[2] = ("rewardId", current.Id);
				buffer[3] = ("buffId", current.TargetId);
				instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批完成奖励组配了 Buff，接取界面无法展示", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (current.Value != 0)
			{
				list.Add(current);
			}
		}
		RewardLayout?.RefreshByData(list);
	}

	private List<SolarSchoolAttrRequire?> BuildConditionDisplayList(List<SolarSchoolAttrRequire> requireList)
	{
		List<SolarSchoolAttrRequire?> list = new List<SolarSchoolAttrRequire?>();
		foreach (SolarSchoolAttrRequire require in requireList)
		{
			list.Add(require);
		}
		while (list.Count < 5)
		{
			list.Add(null);
		}
		return list;
	}

	private void RefreshStars(int starLevel)
	{
		List<bool> list = new List<bool>();
		for (int i = 0; i < starLevel; i++)
		{
			list.Add(item: true);
		}
		int version = ++StarAnimationVersion;
		StarLayout?.RefreshByData(list, () =>
		{
			PlayStarAnimation(version);
		});
	}

	private void PlayStarAnimation(int version)
	{
		if (version != StarAnimationVersion || !IsShowOrShowing || StarLayout == null)
		{
			return;
		}
		TArray<UUIItem> val = new TArray<UUIItem>();
		foreach (SolarSchoolStarItem layoutItem in StarLayout.GetLayoutItemList())
		{
			UUIItem rootItem = layoutItem.GetRootItem();
			if (rootItem != null)
			{
				val.Add(rootItem);
			}
		}
		if (val.Num() > 0)
		{
			UUIInturnAnimController? uiAnimController = StarLayout.GetUiAnimController();
			if (uiAnimController != null)
			{
				uiAnimController.PlayWithItems(ref val, "Start");
			}
		}
	}

	private void StopStarAnimation()
	{
		StarAnimationVersion++;
		UUIInturnAnimController val = StarLayout?.GetUiAnimController();
		if (val != null && val.IsPlaying())
		{
			val.Stop();
		}
	}

	private void RefreshDeadline(SolarSchoolSpecialBehaviorCenter center)
	{
		SolarSchoolTimeData timeData = SolarSchoolGamePlayModel.Instance.TimeData;
		int acceptDeadline = center.GetAcceptDeadline(BehaviorId);
		if (acceptDeadline <= 0)
		{
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.SetText(string.Empty, true);
			}
		}
		else
		{
			int num = Math.Max(acceptDeadline - timeData.DayIndex + 1, 0);
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				text2.SetText(string.Format(ConfigMultiTextLang.GetLocalTextNew("SolarSchool_SpecialAccept_RemainDay", (string)null) ?? string.Empty, num), true);
			}
		}
		int finishDeadline = center.GetFinishDeadline(BehaviorId);
		if (finishDeadline <= 0)
		{
			UUIText? text3 = GetText(15);
			if (text3 != null)
			{
				text3.SetText(string.Empty, true);
			}
			return;
		}
		(int Month, int Day) monthDay = timeData.GetMonthDay(finishDeadline);
		int item = monthDay.Month;
		int item2 = monthDay.Day;
		UUIText? text4 = GetText(15);
		if (text4 != null)
		{
			text4.SetText(string.Format(ConfigMultiTextLang.GetLocalTextNew("SolarSchool_SpecialAccept_Deadline", (string)null) ?? string.Empty, item.ToString("D2"), item2.ToString("D2")), true);
		}
	}

	private void OnClickConfirm()
	{
		SolarSchoolSpecialBehaviorCenter instance = SolarSchoolSpecialBehaviorCenter.Instance;
		if (!instance.CanAccept(BehaviorId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("SolarSchool_SpecialAccept_ConditionFail");
		}
		else if (!HideClose && instance.IsAcceptLimitReached())
		{
			ShowAcceptLimitWarnConfirm();
		}
		else
		{
			CheckDeadlineWarningThenAccept();
		}
	}

	private void ShowAcceptLimitWarnConfirm()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SolarSchoolSpecialAcceptLimitWarn);
		confirmBoxDataNew.FunctionMap[2] = CheckDeadlineWarningThenAccept;
		if (!ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("configId", 649);
			buffer[1] = ("behaviorId", BehaviorId);
			buffer[2] = ("进行中数量", SolarSchoolSpecialBehaviorCenter.Instance.GetInProgressCount());
			buffer[3] = ("上限", SolarSchoolSpecialBehaviorCenter.Instance.GetAcceptMaxInProgress());
			instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批进行中数量超限确认框弹出失败，直接接取，检查 649 是否已进 ConfirmBox 配表", (ReadOnlySpan<(string, object)>)buffer);
			CheckDeadlineWarningThenAccept();
		}
	}

	private void CheckDeadlineWarningThenAccept()
	{
		if (SolarSchoolSpecialBehaviorCenter.Instance.NeedDeadlineWarning(BehaviorId))
		{
			ShowDeadlineWarnConfirm();
		}
		else
		{
			DoAccept();
		}
	}

	private void ShowDeadlineWarnConfirm()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SolarSchoolSpecialAcceptDeadlineWarn);
		confirmBoxDataNew.FunctionMap[2] = DoAccept;
		if (!ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("configId", 617);
			buffer[1] = ("behaviorId", BehaviorId);
			instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批过期预警确认框弹出失败，直接接取，检查 ConfirmBox 配表", (ReadOnlySpan<(string, object)>)buffer);
			DoAccept();
		}
	}

	private void DoAccept()
	{
		if (SolarSchoolSpecialBehaviorCenter.Instance.TryAccept(BehaviorId))
		{
			OnAccepted?.Invoke();
			CloseSelf();
			SolarSchoolGamePlayModel.Instance.TryInjectBehaviorDonePopup(BehaviorId, "SolarSchoolPopup_101", showAttrList: false);
		}
	}
}
