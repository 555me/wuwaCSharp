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

public class SolarSchoolQuestInfoEntryItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int PnlRoot = 0;

		public const int PnlCheck = 1;

		public const int TxtContent = 2;

		public const int ItemRedDot = 3;

		public const int ItemGift = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayPendingSuccessAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestInfoEntryItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestInfoEntryItem solarSchoolQuestInfoEntryItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b0;
				}
				SolarSchoolSingleQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData.GetQuestData(solarSchoolQuestInfoEntryItem.QuestId);
				if (questData != null && questData.ConsumePendingSuccess())
				{
					UniTask val2 = solarSchoolQuestInfoEntryItem.SequencePlayer.PlaySequenceAsync("Success", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPendingSuccessAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_00b0;
				}
				goto end_IL_000e;
				IL_00b0:
				val.GetResult();
				end_IL_000e:;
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

	private int QuestId;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotSolarSchoolQuestItem, GetItem(3), QuestId);
	}

	[AsyncStateMachine(typeof(_003CPlayPendingSuccessAsync_003Ed__5))]
	public UniTask PlayPendingSuccessAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPendingSuccessAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPendingSuccessAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnButtonClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(int questId, bool isSelected, int gridIndex)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		QuestId = questId;
		Nullable quest = SolarSchoolConfig.Instance.GetQuest(questId);
		SolarSchoolSingleQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData.GetQuestData(questId);
		if (!quest.HasValue || questData == null)
		{
			return;
		}
		bool uIActive = questData.CanClaimProgressReward();
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotSolarSchoolQuestItem, GetItem(3), null, QuestId);
		GetItem(4).SetUIActive(uIActive);
		int rewardProgress = questData.GetRewardProgress();
		int targetProgress = questData.GetTargetProgress();
		SolarSchoolQuest value = quest.Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.MainDesc, (string)null);
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(questData.IsItemRewardUnlocked() ? "SolarSchool_QuestPanel_Status2" : "SolarSchool_QuestPanel_Status1", (string)null);
		GetItem(1).SetUIActive(questData.ProgressRewarded);
		GetItem(1).SetAlpha(questData.PendingSuccess ? 0f : 1f);
		if (questData.QuestType == ESolarSchoolQuestShowType.Important)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(localTextNew, true);
			}
			return;
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(localTextNew + StringUtils.Format(localTextNew2, new string[2]
			{
				rewardProgress.ToString(),
				targetProgress.ToString()
			}), true);
		}
	}

	public UUIItem? GetGuideEntryItem()
	{
		UUIButtonComponent? button = GetButton(0);
		if (button == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)button).GetRootComponent();
	}

	private void OnButtonClick()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolQuestDetailView, new SolarSchoolQuestDetailViewParam
		{
			QuestId = QuestId
		});
	}
}
