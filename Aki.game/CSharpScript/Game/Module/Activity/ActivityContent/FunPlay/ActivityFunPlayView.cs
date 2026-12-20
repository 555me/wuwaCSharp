using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;

public class ActivityFunPlayView(UiViewInfo info) : UiTickViewBase(info)
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int LeftScroller = 1;

		public const int LeftItem = 2;

		public const int BtnUp = 3;

		public const int BtnDown = 4;

		public const int UpRed = 5;

		public const int DownRed = 6;

		public const int LockUiItem = 7;

		public const int LockTxt = 8;

		public const int RightInfo = 9;

		public const int TxtTitle = 10;

		public const int TxtInfo = 11;

		public const int RewardComp = 12;

		public const int BtnConfirm = 13;

		public const int CenterInfo = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitPageView_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityFunPlayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFunPlayView activityFunPlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityFunPlayView.PageView = new ActivityFunPlayPages();
					activityFunPlayView.PageView.SetParentSequence(activityFunPlayView.UiViewSequence);
					UniTask val = activityFunPlayView.PageView.CreateThenShowByActorAsync(((UActorComponent)activityFunPlayView.GetItem(14)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPageView_003Ed__14>(ref val2, ref this);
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
	private struct _003CInitRewardComp_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityFunPlayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFunPlayView activityFunPlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityFunPlayView.RewardComp = new ActivityFunPlayRewardView();
					UniTask val = activityFunPlayView.RewardComp.CreateThenShowByActorAsync(((UActorComponent)activityFunPlayView.GetItem(12)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRewardComp_003Ed__13>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityFunPlayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFunPlayView activityFunPlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityFunPlayView.CurrentActivity = activityFunPlayView.OpenParam as ActivityFunPlayData;
					activityFunPlayView.InitCaptionItem();
					activityFunPlayView.InitLoopScrollView();
					activityFunPlayView.InitLastLockChallengeIds();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						activityFunPlayView.InitRewardComp(),
						activityFunPlayView.InitPageView()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
	private struct _003CRefreshActivityScroller_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityFunPlayView _003C_003E4__this;

		public bool reset;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFunPlayView activityFunPlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<ActivityFunPlayChallengeData> allChallengeData = ActivityFunPlayModel.Instance.GetAllChallengeData();
					UniTask val = activityFunPlayView.ExhibitionView.RefreshByDataAsync(allChallengeData);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshActivityScroller_003Ed__17>(ref val2, ref this);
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
				if (reset)
				{
					int defaultSelectIndex = ActivityFunPlayModel.Instance.GetDefaultSelectIndex();
					activityFunPlayView.ExhibitionView.ScrollToGridIndex(defaultSelectIndex);
					activityFunPlayView.ExhibitionView.SelectGridProxy(defaultSelectIndex, fireEvent: true);
				}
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

	private PopupCaptionItem CaptionItem;

	private ActivityFunPlayData CurrentActivity;

	private LoopScrollView<ActivityFunPlayTabItem, ActivityFunPlayChallengeData> ExhibitionView;

	private ActivityFunPlayRewardView RewardComp;

	private ActivityFunPlayPages PageView;

	private int PreRedDotIndex;

	private int NextRedDotIndex;

	private readonly List<int> LockChallengeIds = new List<int>();

	private float TickTime;

	protected override void OnRegisterComponent()
	{
		int num = 15;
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
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickBtnUp));
		num++;
		span2[num] = (4, new Action(OnClickBtnDown));
		num++;
		span2[num] = (13, new Action(OnClickConfirmBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRewardComp_003Ed__13))]
	private UniTask InitRewardComp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRewardComp_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRewardComp_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPageView_003Ed__14))]
	private UniTask InitPageView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPageView_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPageView_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitLoopScrollView()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetItem(1)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILoopScrollViewComponent.StaticClass()));
		UUILoopScrollViewComponent scrollView = (UUILoopScrollViewComponent)(object)((componentByClass is UUILoopScrollViewComponent) ? componentByClass : null);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		ExhibitionView = new LoopScrollView<ActivityFunPlayTabItem, ActivityFunPlayChallengeData>(scrollView, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateItem);
		GetItem(2).SetUIActive(false);
		ExhibitionView.BindOnScrollValueChanged(OnScrollValueChanged);
	}

	private void InitCaptionItem()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		if (CurrentActivity != null)
		{
			CaptionItem.SetTitle(CurrentActivity.GetTitle());
		}
		CaptionItem.SetHelpBtnActive(state: true);
		CaptionItem.SetCloseCallBack(OnCloseBtnClick);
		CaptionItem.SetHelpCallBack(OnHelpBtnClick);
	}

	[AsyncStateMachine(typeof(_003CRefreshActivityScroller_003Ed__17))]
	private UniTask RefreshActivityScroller(bool reset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshActivityScroller_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.reset = reset;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshActivityScroller_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		ActivityController.Instance.CheckIsActivityClose(null, CurrentActivity.Id);
		RefreshActivityScroller(reset: true);
	}

	private ActivityFunPlayTabItem CreateItem()
	{
		return new ActivityFunPlayTabItem();
	}

	private void OnClickConfirmBtn()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int? num = ActivityFunPlayModel.Instance.GetCurrentChallengeData()?.GetChallengeId();
		if (num.HasValue)
		{
			ActivityFunPlayController.Instance.RequestEnterChallengeAsync(num.Value);
		}
	}

	private void OnClickBtnUp()
	{
		int gridIndex = Math.Max(ExhibitionView.GetDisplayGridStartIndex() - 1, 0);
		if (PreRedDotIndex != -1)
		{
			gridIndex = PreRedDotIndex;
		}
		ExhibitionView?.ScrollToGridIndex(gridIndex);
	}

	private void OnClickBtnDown()
	{
		int gridIndex = ExhibitionView.GetDisplayGridStartIndex() + 1;
		if (NextRedDotIndex != -1)
		{
			gridIndex = NextRedDotIndex;
		}
		ExhibitionView?.ScrollToGridIndex(gridIndex);
	}

	private void OnScrollValueChanged(FVector2D _)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		bool flag2 = false;
		PreRedDotIndex = -1;
		NextRedDotIndex = -1;
		int displayGridStartIndex = ExhibitionView.GetDisplayGridStartIndex();
		int displayGridEndIndexPurely = ExhibitionView.GetDisplayGridEndIndexPurely();
		List<ActivityFunPlayChallengeData> allChallengeData = ActivityFunPlayModel.Instance.GetAllChallengeData();
		for (int i = 0; i < allChallengeData.Count; i++)
		{
			ActivityFunPlayChallengeData activityFunPlayChallengeData = allChallengeData[i];
			if (!flag && activityFunPlayChallengeData.GetRedPoint() && i < displayGridStartIndex)
			{
				flag = true;
				PreRedDotIndex = i;
			}
			if (!flag2 && activityFunPlayChallengeData.GetRedPoint() && i > displayGridEndIndexPurely)
			{
				flag2 = true;
				NextRedDotIndex = i;
			}
		}
		GetItem(5).SetUIActive(flag);
		GetItem(6).SetUIActive(flag2);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(displayGridStartIndex > 0);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(displayGridEndIndexPurely < allChallengeData.Count - 1);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnHelpBtnClick()
	{
		int helpId = CurrentActivity.GetHelpId();
		HelpController.Instance.OpenHelpById(helpId);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnSelectActivityFunPlayChallengeItem, (Action)OnSelectChallengeItem);
		EventSystem.Instance.Add(EEventName.ActivityFunPlayInfoRefresh, (Action)OnInfoRefresh);
	}

	private void OnSelectChallengeItem()
	{
		RefreshLockUi();
		RefreshCenterInfo(reset: true);
		RefreshRightInfo();
		PlaySwitchAnimation();
	}

	private void RefreshCenterInfo(bool reset)
	{
		ActivityFunPlayChallengeData currentChallengeData = ActivityFunPlayModel.Instance.GetCurrentChallengeData();
		if (currentChallengeData != null)
		{
			bool isUnlock = currentChallengeData.GetIsUnlock();
			GetItem(14).SetUIActive(isUnlock);
			if (isUnlock)
			{
				PageView?.Refresh(reset);
			}
		}
	}

	private void RefreshLockUi()
	{
		ActivityFunPlayChallengeData currentChallengeData = ActivityFunPlayModel.Instance.GetCurrentChallengeData();
		if (currentChallengeData != null)
		{
			bool isUnlock = currentChallengeData.GetIsUnlock();
			GetItem(7).SetUIActive(!isUnlock);
			if (!isUnlock)
			{
				string leftTimeText = currentChallengeData.GetLeftTimeText();
				LguiUtil.Instance.SetLocalTextNew(GetText(8), EFunPlayTextKey.UnlockTxt.ToString(), new _003C_003Ez__ReadOnlySingleElementList<object>(leftTimeText));
			}
		}
	}

	private void RefreshRightInfo()
	{
		ActivityFunPlayChallengeData currentChallengeData = ActivityFunPlayModel.Instance.GetCurrentChallengeData();
		if (currentChallengeData != null)
		{
			bool isUnlock = currentChallengeData.GetIsUnlock();
			GetItem(9).SetUIActive(isUnlock);
			if (isUnlock)
			{
				RefreshTitleAndDesc();
				RewardComp?.Refresh();
			}
		}
	}

	private void RefreshTitleAndDesc()
	{
		ActivityFunPlayChallengeData currentChallengeData = ActivityFunPlayModel.Instance.GetCurrentChallengeData();
		if (currentChallengeData != null)
		{
			string title = currentChallengeData.GetTitle();
			LguiUtil.Instance.SetLocalTextNew(GetText(10), title);
			string desc = currentChallengeData.GetDesc();
			LguiUtil.Instance.SetLocalTextNew(GetText(11), desc);
		}
	}

	private void OnInfoRefresh()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)289, (ELogAuthor)88, "趣味活动页面信息刷新", default(ReadOnlySpan<(string, object)>));
		RefreshActivityScroller(reset: false);
		RefreshLockUi();
		RefreshCenterInfo(reset: false);
		RefreshRightInfo();
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnSelectActivityFunPlayChallengeItem, (Action)OnSelectChallengeItem);
		EventSystem.Instance.Remove(EEventName.ActivityFunPlayInfoRefresh, (Action)OnInfoRefresh);
	}

	private void PlaySwitchAnimation()
	{
		if (UiViewSequence.HasSequenceNameInPlaying("Switch"))
		{
			UiViewSequence.ReplaySequence("Switch");
		}
		else
		{
			UiViewSequence.PlaySequence("Switch");
		}
	}

	protected override void OnTick(float delta)
	{
		TickTime += delta;
		if (!(TickTime >= (float)TimeUtil.Instance.InverseMillisecond))
		{
			return;
		}
		TickTime = 0f;
		int? needRefreshUnlock = GetNeedRefreshUnlock();
		if (needRefreshUnlock.HasValue)
		{
			OnInfoRefresh();
			EventSystem.Instance.Emit(EEventName.RefreshActivityFunPlayRedDot, needRefreshUnlock.Value);
			if (CurrentActivity != null)
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, CurrentActivity.Id);
			}
		}
	}

	public int? GetNeedRefreshUnlock()
	{
		if (LockChallengeIds.Count == 0)
		{
			return null;
		}
		int num = LockChallengeIds[0];
		ActivityFunPlayChallengeData? challengeData = ActivityFunPlayModel.Instance.GetChallengeData(num);
		if (challengeData != null && challengeData.GetIsUnlock())
		{
			LockChallengeIds.RemoveAt(0);
			Log.Instance.Info((ELogModule)289, (ELogAuthor)88, "解锁刷新的关卡id", new ReadOnlySpan<(string, object)>(("ChallengeId", (object)num)));
			return num;
		}
		return null;
	}

	private void InitLastLockChallengeIds()
	{
		foreach (ActivityFunPlayChallengeData allChallengeDatum in ActivityFunPlayModel.Instance.GetAllChallengeData())
		{
			if (!allChallengeDatum.GetIsUnlock())
			{
				int challengeId = allChallengeDatum.GetChallengeId();
				LockChallengeIds.Add(challengeId);
				Log.Instance.Info((ELogModule)289, (ELogAuthor)88, "添加未解锁的关卡id", new ReadOnlySpan<(string, object)>(("ChallengeId", (object)challengeId)));
			}
		}
	}
}
