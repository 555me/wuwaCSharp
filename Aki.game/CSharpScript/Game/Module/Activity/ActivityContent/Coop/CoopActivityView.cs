using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopActivityView : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CoopActivityView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CoopActivityView coopActivityView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					coopActivityView.GeneralInfo = new ActivitySubViewGeneralInfo();
					coopActivityView.RewardButton = new CoopRewardButton();
					coopActivityView.RewardButton.ClickCallback = coopActivityView.OnClickRewardBtn;
					coopActivityView.GeneralInfo.SetData(coopActivityView.Data);
					coopActivityView.GeneralInfo.SetClickFunc(coopActivityView.OnBtnClick);
					list.Add(coopActivityView.RewardButton.CreateThenShowByActorAsync(((UActorComponent)coopActivityView.GetItem(5)).GetOwner()));
					list.Add(coopActivityView.GeneralInfo.CreateThenShowByActorAsync(((UActorComponent)coopActivityView.GetItem(0)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female;
				UUIItem? item = coopActivityView.GetItem(3);
				if (item != null)
				{
					item.SetUIActive(flag);
				}
				UUIItem? item2 = coopActivityView.GetItem(1);
				if (item2 != null)
				{
					item2.SetUIActive(!flag);
				}
				UUIItem? item3 = coopActivityView.GetItem(4);
				if (item3 != null)
				{
					item3.SetUIActive(flag);
				}
				UUIItem? item4 = coopActivityView.GetItem(2);
				if (item4 != null)
				{
					item4.SetUIActive(!flag);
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

	protected CoopActivityData? Data;

	protected ActivitySubViewGeneralInfo? GeneralInfo;

	private CoopRewardButton? RewardButton;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnSetData()
	{
		Data = ActivityBaseData as CoopActivityData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		GeneralInfo?.SetBtnText("Coop_Role_Tracking_Task");
		GeneralInfo?.SetFunctionRedDotVisible(Data.IsAnyRoleHasRedDot() || Data.IsHasCoopSpRewardRedDot());
		RefreshRewardButton();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	private void RefreshRewardButton()
	{
		int claimedRewardCount = Data.GetClaimedRewardCount();
		RewardButton?.RefreshRewardCount(claimedRewardCount);
		RewardButton?.SetRedDotShow(Data.IsHasCoopSpRewardRedDot());
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (id == Data?.Id)
		{
			GeneralInfo?.SetFunctionRedDotVisible(Data.IsAnyRoleHasRedDot() || Data.IsHasCoopSpRewardRedDot());
			RefreshRewardButton();
		}
	}

	private void OnBtnClick(ActivityBaseData? _)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			UiManager.Instance.OpenView(EUiViewName.CoopEntranceView, Data);
		});
	}

	private void OnClickRewardBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.CoopSpRewardView, Data);
	}
}
