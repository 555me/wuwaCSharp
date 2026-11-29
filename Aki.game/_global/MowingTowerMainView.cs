using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MowingTowerMainView : UiViewBase
{
	private static class EComponent
	{
		public const int CaptionItem = 0;

		public const int SelectViewRewardBtn = 1;

		public const int SelectViewScoreText = 2;

		public const int SelectViewLevelScrollView = 3;

		public const int SelectViewLevelItem = 4;

		public const int SelectViewRootItem = 5;

		public const int LevelViewLevelTexture = 6;

		public const int LevelViewSingleItem = 7;

		public const int LevelViewDoubleItem = 8;

		public const int LevelViewBgItem = 9;

		public const int LevelViewLevelText = 10;

		public const int LevelViewHaveScoreItem = 11;

		public const int LevelViewScoreText = 12;

		public const int LevelViewUnFinishScoreItem = 13;

		public const int LevelViewFirstHalfScoreText = 14;

		public const int LevelViewLowerHalfScoreText = 15;

		public const int LevelViewLevelDesText = 16;

		public const int LevelViewLevelBuffItem = 17;

		public const int LevelViewFormationItem1 = 18;

		public const int LevelViewFormationItem2 = 19;

		public const int LevelViewLowLevelTipItem = 20;

		public const int LevelViewConfirmBtn = 21;

		public const int LevelViewRootItem = 22;

		public const int LevelViewMonsterBtn = 23;

		public const int LevelViewMonsterText = 24;

		public const int SelectViewRewardRedDotItem = 25;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MowingTowerMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MowingTowerMainView mowingTowerMainView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					mowingTowerMainView.CaptionItem = new PopupCaptionItem(mowingTowerMainView.GetItem(0));
					mowingTowerMainView.LevelSequencePlayer = new LevelSequencePlayer(mowingTowerMainView.RootItem);
					mowingTowerMainView.LevelScrollView = new GenericScrollViewNew<MowingTowerMainLevelItem, MowingTowerLevelDetailInfo>(mowingTowerMainView.GetScrollViewWithScrollbar(3), mowingTowerMainView.OnCreateItem);
					mowingTowerMainView.BuffEntryItem = new MowingBuffEntry();
					val2 = mowingTowerMainView.BuffEntryItem.CreateThenShowByActorAsync(((UActorComponent)mowingTowerMainView.GetItem(17)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00da;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00da;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0162;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0162:
					val.GetResult();
					val2 = mowingTowerMainView.LowPartTeamListItem.CreateThenShowByActorAsync(((UActorComponent)mowingTowerMainView.GetItem(19)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					break;
					IL_00da:
					val.GetResult();
					mowingTowerMainView.FirstPartTeamListItem = new TeamListItem();
					mowingTowerMainView.LowPartTeamListItem = new TeamListItem();
					val2 = mowingTowerMainView.FirstPartTeamListItem.CreateThenShowByActorAsync(((UActorComponent)mowingTowerMainView.GetItem(18)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0162;
				}
				val.GetResult();
				mowingTowerMainView.FirstPartTeamListItem.BindRefreshLowLevelTips(mowingTowerMainView.RefreshLowLevelTips);
				mowingTowerMainView.LowPartTeamListItem.BindRefreshLowLevelTips(mowingTowerMainView.RefreshLowLevelTips);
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

	private MowingTowerData? MowingTowerData;

	private MowingTowerTeamInfo? CurrentTeamInfo;

	private EMowingTowerSubViewName CurrentShowView;

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<MowingTowerMainLevelItem, MowingTowerLevelDetailInfo>? LevelScrollView;

	private MowingBuffEntry? BuffEntryItem;

	private TeamListItem? FirstPartTeamListItem;

	private TeamListItem? LowPartTeamListItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private const int ROLE_TEAM_SIZE = 3;

	public MowingTowerMainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIText)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIText)),
			(15, typeof(UUIText)),
			(16, typeof(UUIText)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIButtonComponent)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIButtonComponent)),
			(24, typeof(UUIText)),
			(25, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickSelectViewRewardBtn)),
			(21, new Action(OnClickLevelViewConfirmBtn)),
			(23, new Action(OnClickLevelViewMonsterBtn))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.ChangeMowingTowerMainView, OnChangeMowingTowerMainView);
		EventSystem.Instance.Add(EEventName.ChangeMowingTowerBuff, (Action)OnSelectBuff);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ChangeMowingTowerMainView, (Delegate)new Action<int>(OnChangeMowingTowerMainView));
		EventSystem.Instance.Remove(EEventName.ChangeMowingTowerBuff, (Action)OnSelectBuff);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		MowingTowerModel.Instance.CurrentSelectActivityId = (int)OpenParam;
		MowingTowerData mowingTowerData = ActivityModel.Instance.GetActivityById(MowingTowerModel.Instance.CurrentSelectActivityId) as MowingTowerData;
		MowingTowerData = mowingTowerData;
		CaptionItem.SetCloseCallBack(() =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (CurrentShowView == EMowingTowerSubViewName.SelectView)
			{
				if (GameModeController.Instance.IsInInstance())
				{
					InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
				}
				else
				{
					CloseMe();
				}
			}
			else
			{
				CurrentShowView = EMowingTowerSubViewName.SelectView;
				LevelSequencePlayer?.PlaySequencePurely("SwitchOut");
				RefreshSubView();
			}
		});
		CurrentShowView = EMowingTowerSubViewName.SelectView;
		RefreshSubView(scrollToUnFinishItem: true);
	}

	protected override void OnBeforeShow()
	{
		if (CurrentShowView == EMowingTowerSubViewName.LevelView)
		{
			RefreshBuffEntry();
		}
		RedDotController.Instance.BindRedDot(ERedDotName.MowingTowerReward, GetItem(25), null, MowingTowerData.Id);
		EventSystem.Instance.Emit(EEventName.RefreshMowingTowerRewardRedDot, MowingTowerData.Id);
	}

	protected override void OnBeforeHide()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.MowingTowerReward, GetItem(25), MowingTowerData.Id);
	}

	private void RefreshSelectLevelView(bool scrollToUnFinishItem = false)
	{
		CaptionItem.SetTitleByTextIdAndArgNew("MowingTowerSelectViewTitle");
		List<MowingTowerLevelDetailInfo> data = new List<MowingTowerLevelDetailInfo>(MowingTowerData.GetMowingTowerLevelDetailInfo());
		LevelScrollView?.RefreshByData(data);
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(MowingTowerData.GetFullScore().ToString() ?? "", true);
		}
	}

	private void RefreshLevelView()
	{
		CaptionItem.SetTitleByTextIdAndArgNew("MowingTowerLevelViewTitle");
		CurrentTeamInfo = MowingTowerModel.Instance.CurrentTeamInfo;
		FirstPartTeamListItem?.RefreshTeamRole(CurrentTeamInfo, ETeamBelong.FirstPart);
		LowPartTeamListItem?.RefreshTeamRole(CurrentTeamInfo, ETeamBelong.LowPart);
		MowingTowerLevelDetailInfo currentSelectLevel = CurrentTeamInfo.GetCurrentSelectLevel();
		RefreshLevelViewScore(currentSelectLevel);
		RefreshLevelViewTexture(currentSelectLevel);
		RefreshLevelViewMonsterDes(currentSelectLevel);
		RefreshBuffEntry();
		RefreshLowLevelTips();
	}

	private void RefreshLevelViewTexture(MowingTowerLevelDetailInfo data)
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		SetTextureByPath(data.GetNormalTexturePath(), GetTexture(6));
		bool isInfinite = data.GetIsInfinite();
		if ((data.GetId() % 2 == 0) | isInfinite)
		{
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(8);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}
		else
		{
			UUIItem? item3 = GetItem(7);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIItem? item4 = GetItem(8);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
		if (isInfinite)
		{
			UUIItem? item5 = GetItem(9);
			if (item5 != null)
			{
				item5.SetColor(MowingTowerColors.bgInfiniteMowingTowerColor.Value);
			}
			UUIText? text = GetText(10);
			if (text != null)
			{
				((UUIItem)text).SetColor(MowingTowerColors.infiniteMowingTowerColor.Value);
			}
			UUIItem? item6 = GetItem(7);
			if (item6 != null)
			{
				item6.SetColor(MowingTowerColors.infiniteMowingTowerColor.Value);
			}
			UUIItem? item7 = GetItem(8);
			if (item7 != null)
			{
				item7.SetColor(MowingTowerColors.infiniteMowingTowerColor.Value);
			}
		}
		else
		{
			UUIItem? item8 = GetItem(9);
			if (item8 != null)
			{
				item8.SetColor(MowingTowerColors.bgNormalMowingTowerColor.Value);
			}
			UUIText? text2 = GetText(10);
			if (text2 != null)
			{
				((UUIItem)text2).SetColor(MowingTowerColors.normalMowingTowerColor.Value);
			}
			UUIItem? item9 = GetItem(7);
			if (item9 != null)
			{
				item9.SetColor(MowingTowerColors.normalMowingTowerColor.Value);
			}
			UUIItem? item10 = GetItem(8);
			if (item10 != null)
			{
				item10.SetColor(MowingTowerColors.normalMowingTowerColor.Value);
			}
		}
	}

	private void RefreshLevelViewScore(MowingTowerLevelDetailInfo data)
	{
		int score = data.GetScore();
		bool flag = score > 0;
		UUIText? text = GetText(12);
		((UUIItem)text).SetUIActive(flag);
		text.SetText(score.ToString(), true);
		GetItem(13).SetUIActive(!flag);
		LguiUtil.Instance.SetLocalTextNew(GetText(10), data.GetLevelDesc());
		UUIText? text2 = GetText(14);
		if (text2 != null)
		{
			text2.SetText(data.GetFirstScore().ToString() ?? "", true);
		}
		UUIText? text3 = GetText(15);
		if (text3 != null)
		{
			text3.SetText(data.GetLowScore().ToString() ?? "", true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(16), data.GetLevelTips() ?? "");
	}

	private void RefreshLowLevelTips()
	{
		bool ifLevelTooLow = CurrentTeamInfo.GetIfLevelTooLow();
		GetItem(20).SetUIActive(ifLevelTooLow);
	}

	private void OnSelectBuff()
	{
		RefreshBuffEntry();
	}

	private void RefreshBuffEntry()
	{
		List<MowingTowerBuffInfo> prepareSelectBuff = CurrentTeamInfo.GetPrepareSelectBuff();
		BuffEntryItem?.Refresh(prepareSelectBuff[0]);
	}

	private void RefreshLevelViewMonsterDes(MowingTowerLevelDetailInfo data)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(24);
		Nullable config = data.GetConfig();
		object item;
		if (!config.HasValue)
		{
			item = null;
		}
		else
		{
			MowTowerLevelsRe valueOrDefault = config.GetValueOrDefault();
			item = valueOrDefault.MonsterDes;
		}
		instance.SetLocalTextNew(text, "MowingTowerMonsterTimes", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
	}

	private void RefreshSubView(bool scrollToUnFinishItem = false)
	{
		if (CurrentShowView == EMowingTowerSubViewName.SelectView)
		{
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(22);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			RefreshSelectLevelView(scrollToUnFinishItem);
		}
		if (CurrentShowView == EMowingTowerSubViewName.LevelView)
		{
			LevelSequencePlayer?.PlaySequencePurely("SwitchIn");
			UUIItem? item3 = GetItem(5);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(22);
			if (item4 != null)
			{
				item4.SetUIActive(true);
			}
			RefreshLevelView();
		}
	}

	private MowingTowerMainLevelItem OnCreateItem()
	{
		return new MowingTowerMainLevelItem();
	}

	private void OnChangeMowingTowerMainView(int view)
	{
		CurrentShowView = (EMowingTowerSubViewName)view;
		RefreshSubView();
	}

	private void OnClickSelectViewRewardBtn()
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.MowingTowerRewardView))
		{
			UiManager.Instance.OpenView(EUiViewName.MowingTowerRewardView);
		}
	}

	private void OnClickLevelViewConfirmBtn()
	{
		(List<int>, List<int>) tuple = CurrentTeamInfo?.GetCurrentTeamMembers() ?? (new List<int>(), new List<int>());
		if (tuple.Item1.Count != 3 || tuple.Item2.Count != 3 || tuple.Item1.Contains(0) || tuple.Item2.Contains(0))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MowingTowerNeedThreeRole");
		}
		else
		{
			MowingTowerController.Instance.RequestStartMowingTowerByTeamData(CurrentTeamInfo);
		}
	}

	private void OnClickLevelViewMonsterBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.InstanceDungeonMonsterPreView, CurrentTeamInfo?.GetCurrentSelectLevel()?.GetInstanceDungeonId());
	}
}
