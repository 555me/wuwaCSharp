using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.CiacconaGal;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CiacconaActivityInfoPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int ItemCommonActivityTitle = 0;

		public const int ItemCommonActivityDesc = 1;

		public const int ItemCommonActivityReward = 2;

		public const int ItemCommonActivityBottom = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaActivityInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaActivityInfoPanel ciacconaActivityInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ciacconaActivityInfoPanel.CommonActivityTitle = new ActivityTitleTypeA();
					ciacconaActivityInfoPanel.CommonActivityDesc = new ActivityDescriptionTypeA();
					ciacconaActivityInfoPanel.CommonActivityReward = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					ciacconaActivityInfoPanel.BottomItem = new ActivityFunctionalTypeA(ciacconaActivityInfoPanel.ActivityBaseData);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						ciacconaActivityInfoPanel.CommonActivityTitle.CreateThenShowByActorAsync(((UActorComponent)ciacconaActivityInfoPanel.GetItem(0)).GetOwner()),
						ciacconaActivityInfoPanel.CommonActivityDesc.CreateThenShowByActorAsync(((UActorComponent)ciacconaActivityInfoPanel.GetItem(1)).GetOwner()),
						ciacconaActivityInfoPanel.CommonActivityReward.CreateThenShowByActorAsync(((UActorComponent)ciacconaActivityInfoPanel.GetItem(2)).GetOwner()),
						ciacconaActivityInfoPanel.BottomItem.CreateThenShowByActorAsync(((UActorComponent)ciacconaActivityInfoPanel.GetItem(3)).GetOwner())
					});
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
				ciacconaActivityInfoPanel.CommonActivityReward.InitGridLayout(ciacconaActivityInfoPanel.CommonActivityReward.InitCommonGridItem);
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

	private ActivityTitleTypeA? CommonActivityTitle;

	private ActivityDescriptionTypeA? CommonActivityDesc;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? CommonActivityReward;

	private ActivityFunctionalTypeA? BottomItem;

	private ActivityBaseData ActivityBaseData;

	public CiacconaActivityInfoPanel(ActivityBaseData activityBaseData)
	{
		ActivityBaseData = activityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnBeforeShow()
	{
		RefreshFunctionArea();
	}

	public void RefreshFunctionArea()
	{
		CiacconaGalActivityData activityDataById = CiacconaGalModel.Instance.GetActivityDataById(ActivityBaseData.Id);
		ActivityFunctionAreaParams parameters = new ActivityFunctionAreaParams
		{
			UnlockBtnFunction = OnBtnConfirmClick,
			UnlockBtnTextId = (activityDataById.State2Unlock ? "XKAVG_SystemTitle_17" : "XKAVG_SystemTitle_16")
		};
		BottomItem?.RefreshGeneralPerformance(parameters);
		bool flag = CiacconaGalModel.Instance.HasAnyEndingReward();
		bool flag2 = CiacconaGalModel.Instance.HasAnyProgressReward();
		bool flag3 = CiacconaGalModel.Instance.HasAnySubEndingReward();
		BottomItem?.SetFunctionRedDotVisible(flag | flag2 | flag3);
	}

	public void SetTimer(bool visible, string text)
	{
		CommonActivityTitle?.SetTimeTextVisible(visible);
		CommonActivityTitle?.SetTimeTextByText(text);
	}

	public void SetTitle(string text)
	{
		CommonActivityTitle?.SetActivityBaseData(ActivityBaseData);
		CommonActivityTitle?.SetTitleByText(text);
	}

	public void SetSubTitle(bool visible, string text)
	{
		CommonActivityTitle?.SetSubTitleVisible(visible);
		CommonActivityTitle?.SetSubTitleByText(text);
	}

	public void SetDesc(bool visible, string text)
	{
		CommonActivityDesc?.SetContentVisible(visible);
		CommonActivityDesc?.SetContentByTextId(text);
	}

	public void SetReward(bool visible, List<TItem> rewardList)
	{
		CommonActivityReward?.SetUiActive(visible);
		CommonActivityReward?.RefreshItemLayout(rewardList);
	}

	private void OnBtnConfirmClick()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
			switch (CiacconaGalModel.Instance.GetActivityDataById(ActivityBaseData.Id).State)
			{
			case ECiacconaGalActivityState.Init:
				if (unFinishPreGuideQuestId != 0)
				{
					UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
				}
				break;
			case ECiacconaGalActivityState.TaskFinish:
			case ECiacconaGalActivityState.SubEndingFinish:
				CiacconaGalController.Instance.OpenChapterEntryView(ActivityBaseData.Id, ECiacconaEntryType.FromActivity);
				break;
			}
		});
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		UUIItem val = BottomItem?.FunctionButton?.GetRootItem();
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
