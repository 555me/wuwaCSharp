using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerRecordView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerRecordView _003C_003E4__this;

		private List<int> _003CteamList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerRecordView wheelTowerRecordView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerRecordView.CaptionItem = new PopupCaptionItem(wheelTowerRecordView.GetItem(0));
					wheelTowerRecordView.CaptionItem.SetCloseCallBack(wheelTowerRecordView.OnCloseBtnClick);
					wheelTowerRecordView.BossLayout = new GenericLayout<WheelTowerRecordBossItem, IBossItemData>((UUILayoutBase)(object)wheelTowerRecordView.GetGridLayout(6), () => new WheelTowerRecordBossItem());
					wheelTowerRecordView.TeamScrollView = new GenericScrollViewNew<WheelTowerRecordTeamItem, int>(wheelTowerRecordView.GetScrollViewWithScrollbar(2), wheelTowerRecordView.CreateTeamItem);
					List<UniTask> list = new List<UniTask>();
					_003CteamList_003E5__2 = new List<int>();
					IEnumerator<TeamChallengeInfo> enumerator = WheelTowerModel.Instance.GetCurrentLevelRecord().TeamChallengeInfos.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							TeamChallengeInfo current = enumerator.Current;
							_003CteamList_003E5__2.Add(current.TeamScore);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					list.Add(wheelTowerRecordView.TeamScrollView.RefreshByDataAsync(_003CteamList_003E5__2));
					bool endlessMode = WheelTowerModel.Instance.EndlessMode;
					WheelTowerTitleItem wheelTowerTitleItem = new WheelTowerTitleItem();
					list.Add(wheelTowerTitleItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerRecordView.GetItem(1)).GetOwner(), endlessMode));
					wheelTowerRecordView.ScoreInfoPanel = new WheelTowerRecordScoreInfoPanel();
					list.Add(wheelTowerRecordView.ScoreInfoPanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerRecordView.GetItem(4)).GetOwner()));
					wheelTowerRecordView.TeamInfoPanel = new WheelTowerRecordTeamInfoPanel();
					list.Add(wheelTowerRecordView.TeamInfoPanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerRecordView.GetItem(5)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				wheelTowerRecordView.FirstSelectedIndex = WheelTowerModel.Instance.SelectedRound;
				int index = ((wheelTowerRecordView.FirstSelectedIndex < _003CteamList_003E5__2.Count) ? wheelTowerRecordView.FirstSelectedIndex : 0);
				wheelTowerRecordView.OnTeamItemClick(index);
				int totalScore = WheelTowerModel.Instance.GetTotalScore();
				LguiUtil.Instance.SetLocalTextNew(wheelTowerRecordView.GetText(8), "WheelTower_Total_Score", new _003C_003Ez__ReadOnlySingleElementList<object>(totalScore));
				UUIItem? item = wheelTowerRecordView.GetItem(9);
				if (item != null)
				{
					item.SetUIActive(WheelTowerModel.Instance.EndlessMode);
				}
				UUIItem? item2 = wheelTowerRecordView.GetItem(10);
				if (item2 != null)
				{
					item2.SetUIActive(!WheelTowerModel.Instance.EndlessMode);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CteamList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CteamList_003E5__2 = null;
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

	private int FirstSelectedIndex;

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<WheelTowerRecordTeamItem, int>? TeamScrollView;

	private GenericLayout<WheelTowerRecordBossItem, IBossItemData>? BossLayout;

	private WheelTowerRecordScoreInfoPanel? ScoreInfoPanel;

	private WheelTowerRecordTeamInfoPanel? TeamInfoPanel;

	public WheelTowerRecordView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIGridLayout));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnResetBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshView()
	{
		ScoreInfoPanel?.Refresh();
		TeamInfoPanel?.Refresh();
		RefreshBossList();
	}

	public void RefreshBossList()
	{
		int selectedRound = WheelTowerModel.Instance.SelectedRound;
		List<IBossInfo> teamKillBossInfo = WheelTowerModel.Instance.GetTeamKillBossInfo(selectedRound);
		List<IBossItemData> list = new List<IBossItemData>();
		foreach (IBossInfo item in teamKillBossInfo)
		{
			list.Add(new BossItemData
			{
				BossInfo = item,
				StartPercent = 0f
			});
		}
		BossLayout?.RefreshByData(list);
	}

	private void OnTeamItemClick(int index)
	{
		TeamScrollView?.SelectGridProxy(index);
		WheelTowerModel.Instance.UpdateSelectRound(index);
		PlayOrReplaySequence("Switch");
		RefreshView();
	}

	private WheelTowerRecordTeamItem CreateTeamItem()
	{
		return new WheelTowerRecordTeamItem
		{
			OnToggleClickCallback = OnTeamItemClick
		};
	}

	private void OnCloseBtnClick()
	{
		WheelTowerModel.Instance.UpdateSelectRound(FirstSelectedIndex);
		CloseMe();
	}

	private void OnResetBtnClick()
	{
		if (WheelTowerModel.Instance.HasChallengeAnyRound())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WheelTowerRoundResetAllConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				NewTowerClimbingLevelRecord currentLevelRecord = WheelTowerModel.Instance.GetCurrentLevelRecord();
				UniTaskExtensions.ContinueWith(WheelTowerController.Instance.RequestResetLevelRecord(currentLevelRecord.LevelId), (Action)CloseSelf);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}
}
