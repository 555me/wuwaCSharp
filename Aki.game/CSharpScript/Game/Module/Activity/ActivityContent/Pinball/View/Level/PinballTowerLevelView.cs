using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Main;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Level;

public class PinballTowerLevelView : PinballMainChildViewBase<PinballMainViewModel>
{
	private enum EComponent
	{
		LevelDetailTips,
		BtnRanking,
		NormalItem,
		TxtNormalFloor,
		BossItem,
		TxtBossFloor,
		BtnLeft,
		BtnRight,
		TimeRecordItem,
		TxtTimeRecord
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003COnBtnBackClick_003Eb__18_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballTowerLevelView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballTowerLevelView pinballTowerLevelView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = pinballTowerLevelView.CloseMeAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003COnBtnBackClick_003Eb__18_0_003Ed>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				pinballTowerLevelView.OpenChildView("PinballMainView");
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballTowerLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballTowerLevelView pinballTowerLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pinballTowerLevelView.SeqPlayer = new LevelSequencePlayer(pinballTowerLevelView.RootItem);
					pinballTowerLevelView.LevelInfoPanel = new PinballLevelInfoPanel();
					UniTask val = pinballTowerLevelView.LevelInfoPanel.CreateThenShowByActorAsync(((UActorComponent)pinballTowerLevelView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				PinballLevelRecordData selectLevelData = pinballTowerLevelView.ViewModel.GetSelectLevelData();
				pinballTowerLevelView.LevelDataList = pinballTowerLevelView.ViewModel.GetLevelDataList();
				pinballTowerLevelView.CurFloorIndex = ((selectLevelData != null) ? pinballTowerLevelView.LevelDataList.IndexOf(selectLevelData) : pinballTowerLevelView.AutoFindFloorIndex());
				pinballTowerLevelView.RefreshLevelInfo();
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
	private struct _003COnPlayingCloseSequenceAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballTowerLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballTowerLevelView pinballTowerLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = pinballTowerLevelView.PlayRootSequenceAsync("PlanetMaskHide");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__9>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingStartSequenceAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballTowerLevelView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballTowerLevelView pinballTowerLevelView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = pinballTowerLevelView.PlayRootSequenceAsync("PlanetMaskShow");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__7>(ref val2, ref this);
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

	private PinballLevelInfoPanel? LevelInfoPanel;

	private List<PinballLevelRecordData> LevelDataList;

	private LevelSequencePlayer SeqPlayer;

	private int CurFloorIndex;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnBtnRankingClick));
		num++;
		span2[num] = (6, new Action(OnBtnLeftClick));
		num++;
		span2[num] = (7, new Action(OnBtnRightClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__7))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SetCaptionInfo();
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__9))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetCaptionInfo()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null)
		{
			PinballChapterData chapterData = ViewModel.GetChapterData();
			Nullable pinballChapterConfigById = PinballConfig.Instance.GetPinballChapterConfigById(chapterData.ChapterId);
			Action<string>? setViewTitle = ViewModel.SetViewTitle;
			if (setViewTitle != null)
			{
				PinballChapterConfig value = pinballChapterConfigById.Value;
				setViewTitle(value.Name);
			}
			ViewModel.SetViewHelpId?.Invoke(557);
			ViewModel.SetOverrideCloseFunc(OnBtnBackClick);
		}
	}

	private int AutoFindFloorIndex()
	{
		int result = LevelDataList.Count - 1;
		for (int i = 0; i < LevelDataList.Count; i++)
		{
			if (LevelDataList[i].PassStatus == EPinballLevelPassStatus.Unfinished)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private bool IsLevelLock(int levelId)
	{
		return PinballModel.Instance.ActivityData.GetLevelLockStatus(levelId) != EPinballChapterLevelLockStatus.Activated;
	}

	private string GetLevelLockTexts(int levelId)
	{
		return PinballModel.Instance.ActivityData.GetLevelPreConditionLockTexts(levelId);
	}

	private void RefreshLevelInfo()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		PinballLevelRecordData pinballLevelRecordData = LevelDataList[CurFloorIndex];
		bool value = IsLevelLock(pinballLevelRecordData.LevelId);
		string levelLockTexts = GetLevelLockTexts(pinballLevelRecordData.LevelId);
		PinballLevelInfoData data = new PinballLevelInfoData
		{
			LevelId = pinballLevelRecordData.LevelId,
			RealLevelId = pinballLevelRecordData.LevelId,
			LevelStarConditionIds = pinballLevelRecordData.LevelStarConditionIds,
			LevelLock = value,
			LevelLockTexts = levelLockTexts,
			ShowStar = true,
			ShowReward = true,
			RewardReceived = (pinballLevelRecordData.LevelStarConditionIds.Length != 0)
		};
		LevelInfoPanel.Refresh(data);
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(pinballLevelRecordData.LevelId);
		PinballLevelConfig value2 = pinballLevelConfigById.Value;
		bool isTowerBoss = value2.IsTowerBoss;
		value2 = pinballLevelConfigById.Value;
		string item = value2.TowerNum.ToString();
		bool uIActive = pinballLevelRecordData.PassStatus == EPinballLevelPassStatus.Perfect;
		string timeDataFormatWithHour = TimeUtil.Instance.GetTimeDataFormatWithHour(pinballLevelRecordData.LevelPassedTime);
		GetItem(2).SetUIActive(!isTowerBoss);
		GetItem(4).SetUIActive(isTowerBoss);
		GetItem(8).SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(CurFloorIndex > 0);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(CurFloorIndex < LevelDataList.Count - 1);
		LguiUtil.Instance.SetLocalTextNew(GetText(9), "Pinball_Level_TowerTime", new _003C_003Ez__ReadOnlySingleElementList<object>(timeDataFormatWithHour));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "Pinball_Level_EndlessFloor", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "Pinball_Level_EndlessFloor", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
	}

	private void OnBtnRankingClick()
	{
		PinballActivityData activityData = PinballModel.Instance.ActivityData;
		if (activityData != null)
		{
			UiManager.Instance.OpenView(EUiViewName.PinballRankView, activityData);
		}
	}

	private void OnBtnLeftClick()
	{
		CurFloorIndex = Math.Max(CurFloorIndex - 1, 0);
		SeqPlayer.StopSequenceByKey("Switch");
		SeqPlayer.PlayLevelSequenceByName("Switch");
		RefreshLevelInfo();
	}

	private void OnBtnRightClick()
	{
		CurFloorIndex = Math.Min(CurFloorIndex + 1, LevelDataList.Count - 1);
		SeqPlayer.StopSequenceByKey("Switch");
		SeqPlayer.PlayLevelSequenceByName("Switch");
		RefreshLevelInfo();
	}

	private void OnBtnBackClick()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		ViewModel.ClearSelectLevelData();
		if (RootView.GetChildViewStackNum() > 1)
		{
			BackToLastView();
			return;
		}
		UiAsyncTask task = new UiAsyncTask("PinballLevelViewToMainView", [AsyncStateMachine(typeof(_003C_003COnBtnBackClick_003Eb__18_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnBtnBackClick_003Eb__18_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnBtnBackClick_003Eb__18_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}
}
