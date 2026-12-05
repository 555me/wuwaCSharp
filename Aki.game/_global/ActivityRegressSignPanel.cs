using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityRegressSignPanel : UiPanelBase
{
	private class EComponents
	{
		public const int ComActivityTitle = 0;

		public const int SignInItem1 = 1;

		public const int SignInItem2 = 2;

		public const int SignInItem3 = 3;

		public const int SignInItem4 = 4;

		public const int SignInItem5 = 5;

		public const int SignInItem6 = 6;

		public const int SignInItem7 = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressSignPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressSignPanel activityRegressSignPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = activityRegressSignPanel.SequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__8>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityRegressSignPanel _003C_003E4__this;

		private List<ActivityRegressSignInRewardItem> _003Citems_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Expected Obj, but got Unknown
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityRegressSignPanel activityRegressSignPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityRegressSignPanel.TitleComponent = new ActivityTitleTypeA();
					UUIItem item = activityRegressSignPanel.GetItem(0);
					UUIItem[] array = new UUIItem[7]
					{
						activityRegressSignPanel.GetItem(1),
						activityRegressSignPanel.GetItem(2),
						activityRegressSignPanel.GetItem(3),
						activityRegressSignPanel.GetItem(4),
						activityRegressSignPanel.GetItem(5),
						activityRegressSignPanel.GetItem(6),
						activityRegressSignPanel.GetItem(7)
					};
					List<UniTask> list = new List<UniTask> { activityRegressSignPanel.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()) };
					_003Citems_003E5__2 = new List<ActivityRegressSignInRewardItem>();
					for (int i = 0; i < array.Length; i++)
					{
						ActivityRegressSignInRewardItem activityRegressSignInRewardItem = new ActivityRegressSignInRewardItem();
						activityRegressSignInRewardItem.RegisterItemClickCallBack(activityRegressSignPanel.OnRewardItemClick);
						_003Citems_003E5__2.Add(activityRegressSignInRewardItem);
						list.Add(activityRegressSignInRewardItem.CreateThenShowByActorAsync(((UActorComponent)array[i]).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				activityRegressSignPanel.SignInRewardItems.AddRange(_003Citems_003E5__2);
				activityRegressSignPanel.RefreshTimerHandle = TimerSystem.Instance.Forever((TTimerAction)activityRegressSignPanel.OnTimerRefresh, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
				activityRegressSignPanel.SequencePlayer = new UiSequencePlayer(activityRegressSignPanel.GetRootItem());
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citems_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citems_003E5__2 = null;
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

	private ActivityTitleTypeA? TitleComponent;

	private readonly List<ActivityRegressSignInRewardItem> SignInRewardItems = new List<ActivityRegressSignInRewardItem>();

	private TimerHandle? RefreshTimerHandle;

	private UiSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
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

	protected override void OnBeforeShow()
	{
		SequencePlayer.PlaySequence("Start");
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__8))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterHide()
	{
		ClearTimer();
	}

	protected override void OnBeforeDestroy()
	{
		ClearTimer();
		ActivityRegressModel.Instance.ClearSignRewardConfig();
	}

	public void RefreshView()
	{
		ActivityRegressModel.Instance.SetupSignRewardConfig();
		RefreshTitle();
		RefreshSignInItems();
	}

	private void RefreshTitle()
	{
		TitleComponent.SetTitleByTextId("RecallActivity_Sign_Title");
		ActivityRegressData activityData = ActivityRegressModel.Instance.ActivityData;
		var (flag, timeTextByText, _) = ActivityModel.Instance.GetTimeVisibleAndRemainTime(activityData);
		TitleComponent.SetTimeTextVisible(flag);
		TitleComponent.SetTogActPlayTypeVisible(bVisible: false);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	private void RefreshSignInItems()
	{
		for (int i = 0; i < SignInRewardItems.Count; i++)
		{
			SignInRewardItems[i].RefreshByData(i);
		}
	}

	private void OnTimerRefresh(float gap)
	{
		RefreshTitle();
	}

	private void ClearTimer()
	{
		if (TimerSystem.Instance.Has(RefreshTimerHandle))
		{
			TimerSystem.Instance.Remove(RefreshTimerHandle);
			RefreshTimerHandle = null;
		}
	}

	private void OnRewardItemClick(int index)
	{
		int signRewardEntityId = ActivityRegressModel.Instance.ActivityData.GetSignRewardEntityId(index + 1);
		ActivityRegressController.Instance.RequestClaimSignReward(signRewardEntityId);
	}
}
