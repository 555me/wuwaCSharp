using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewLongShan : ActivitySubViewBase
{
	private class EComponents
	{
		public const int ScreenPanel = 0;

		public const int TxtTime = 1;

		public const int CommonActionInfo = 2;

		public const int BtnMainQuest = 3;

		public const int TaskBtnItemA = 4;

		public const int TaskBtnItemB = 5;

		public const int TaskBtnItemC = 6;

		public const int TaskBtnItemD = 7;

		public const int InfoItem = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideSelfAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewLongShan _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewLongShan activitySubViewLongShan = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				if (activitySubViewLongShan.TransitionAnimFlag)
				{
					UniTask val2 = activitySubViewLongShan.LevelSequencePlayer.PlaySequenceAsync("TransOut", new CustomPromise<bool>(), blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideSelfAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0089;
				}
				goto end_IL_000e;
				IL_0089:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewLongShan _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewLongShan activitySubViewLongShan = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activitySubViewLongShan.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					activitySubViewLongShan.CommonInfoPanel.SetData(activitySubViewLongShan.ActivityData);
					activitySubViewLongShan.AddChild(activitySubViewLongShan.CommonInfoPanel);
					List<UniTask> list = new List<UniTask> { activitySubViewLongShan.CommonInfoPanel.OnlyCreateByActorAsync(((UActorComponent)activitySubViewLongShan.GetItem(2)).GetOwner()) };
					activitySubViewLongShan.StageItems = new List<LongShanStageItem>(activitySubViewLongShan.ActivityData.StageIds.Length);
					int[] stageIds = activitySubViewLongShan.ActivityData.StageIds;
					foreach (int id in stageIds)
					{
						LongShanStageItem longShanStageItem = new LongShanStageItem(activitySubViewLongShan.ActivityData, id)
						{
							OnClickStageDetail = activitySubViewLongShan.OnClickStageDetail
						};
						activitySubViewLongShan.AddChild(longShanStageItem);
						list.Add(longShanStageItem.OnlyCreateByActorAsync(((UActorComponent)activitySubViewLongShan.GetItem(4 + activitySubViewLongShan.StageItems.Count)).GetOwner()));
						activitySubViewLongShan.StageItems.Add(longShanStageItem);
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	protected ActivityLongShanData? ActivityData;

	protected ActivitySubViewGeneralInfo? CommonInfoPanel;

	protected List<LongShanStageItem>? StageItems;

	private bool TransitionAnimFlag;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickMainQuest));
		BtnBindInfo = list2;
	}

	protected override void OnSetData()
	{
		ActivityData = (ActivityLongShanData)ActivityBaseData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.LongShanUpdate, (Action)OnDataUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.LongShanUpdate, (Action)OnDataUpdate);
	}

	protected override void OnStart()
	{
		RefreshTimerText();
	}

	protected override void OnBeforeShow()
	{
		CommonInfoPanel?.SetBtnText("LongShanStage_Join");
		CommonInfoPanel?.SetClickFunc(OnClickDetail);
		RefreshRedDot();
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideSelfAsync_003Ed__12))]
	protected override UniTask OnBeforeHideSelfAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideSelfAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideSelfAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickDetail(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			EventSystem.Instance.Emit<bool, EActivityViewState, bool?>(EEventName.SetActivityViewState, p1: false, EActivityViewState.Side, null);
		});
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	protected override void OnRefreshView()
	{
		RefreshTimerText();
		CommonInfoPanel?.RefreshView();
		OnDataUpdate();
		if (TransitionAnimFlag)
		{
			LevelSequencePlayer.PlayLevelSequenceByName("TransIn", blockClick: true);
			TransitionAnimFlag = false;
		}
	}

	private void OnDataUpdate()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (StageItems != null)
		{
			foreach (LongShanStageItem stageItem in StageItems)
			{
				stageItem.RefreshState();
			}
		}
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(Array.Exists(ActivityData.StageIds, (int x) => ActivityData.GetStageInfoById(x) == null));
		RefreshRedDot();
	}

	public override void OnCommonViewStateChange(bool show)
	{
		PlaySubViewSequence(show ? "SwitchOut" : "SwitchIn", blockClick: true);
	}

	protected override void OnSequenceStart(string sequenceName)
	{
		switch (sequenceName)
		{
		case "Start":
			SetInternalItemInteractive(value: false);
			break;
		case "SwitchOut":
			SetInternalItemInteractive(value: false);
			break;
		case "SwitchIn":
			SetInternalItemInteractive(value: true);
			if (StageItems != null && StageItems.Count > 0)
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(StageItems[0].GetLongShanButton(), checkDirty: true);
			}
			break;
		}
	}

	private void SetInternalItemInteractive(bool value)
	{
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(value);
		}
		if (StageItems == null)
		{
			return;
		}
		foreach (LongShanStageItem stageItem in StageItems)
		{
			stageItem.SetButtonInteractive(value);
		}
	}

	private void RefreshTimerText()
	{
		var (flag, text, _) = GetTimeVisibleAndRemainTime();
		((UUIItem)GetText(1)).SetUIActive(flag);
		if (flag)
		{
			GetText(1).SetText(text, true);
		}
	}

	private void OnClickMainQuest()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityData == null || ActivityData.StageIds == null)
		{
			return;
		}
		int? num = null;
		int[] stageIds = ActivityData.StageIds;
		foreach (int num2 in stageIds)
		{
			if (ActivityData?.GetStageInfoById(num2) == null)
			{
				Nullable config = ConfigLongShanStageById.GetConfig(num2, true);
				int? num3;
				if (!config.HasValue)
				{
					num3 = null;
				}
				else
				{
					LongShanStage valueOrDefault = config.GetValueOrDefault();
					num3 = valueOrDefault.QuestionId;
				}
				num = num3;
				break;
			}
		}
		if (num.HasValue)
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView, num.Value);
		}
	}

	private void OnClickStageDetail(int stageId)
	{
		if (ActivityData.GetStageInfoById(stageId) != null)
		{
			TransitionAnimFlag = true;
			UiManager.Instance.OpenView(EUiViewName.LongShanView, new object[2] { ActivityData, stageId });
		}
		else
		{
			ActivityLongShanController.Instance.ShowUnlockTip(stageId);
		}
	}

	private void RefreshRedDot()
	{
		bool functionRedDotVisible = ActivityData.CheckAnyStageRed();
		CommonInfoPanel?.SetFunctionRedDotVisible(functionRedDotVisible);
	}
}
