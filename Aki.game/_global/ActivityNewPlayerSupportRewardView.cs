using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityNewPlayerSupportRewardView : UiViewBase
{
	private static class EComponentType
	{
		public const int RewardItemListItem = 0;

		public const int RoleLayout = 1;

		public const int RoleItem = 2;

		public const int ConfirmBtn = 3;

		public const int GotoBtn = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityNewPlayerSupportRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityNewPlayerSupportRewardView activityNewPlayerSupportRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = activityNewPlayerSupportRewardView.GetItem(0);
					activityNewPlayerSupportRewardView.RewardItemList = new RewardItemList();
					UniTask val = activityNewPlayerSupportRewardView.RewardItemList.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner(), item);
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

	private GenericLayout<ActivityNewPlayerSupportRewardRoleItem, int>? RoleLayout;

	private RewardItemList? RewardItemList;

	public ActivityNewPlayerSupportRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	public ActivityNewPlayerSupportRewardView()
		: base(null)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnConfirmBtnClick)),
			(4, new Action(OnGotoBtnClick))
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

	protected override void OnStart()
	{
		RoleLayout = new GenericLayout<ActivityNewPlayerSupportRewardRoleItem, int>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateLayoutItem);
		RefreshRewardView();
	}

	protected override void OnBeforeDestroy()
	{
		ItemRewardModel.Instance.ClearCurrentRewardData();
	}

	protected override void OnBeforePlayCloseSequence()
	{
		UiViewSequence.StopSequenceByKey("Switch", needEvent: true, toLastFrame: true);
	}

	private void RefreshRewardView()
	{
		ActivityNewPlayerSupportRewardViewParam activityNewPlayerSupportRewardViewParam = OpenParam as ActivityNewPlayerSupportRewardViewParam;
		List<RewardItemData> itemList = activityNewPlayerSupportRewardViewParam.RewardData.GetItemList();
		if (itemList != null)
		{
			RewardItemList.Refresh(itemList);
		}
		RoleLayout.RefreshByData(new List<int>(activityNewPlayerSupportRewardViewParam.TrialRoleList));
		UiViewSequence.StartSequenceName = "Start01";
	}

	private ActivityNewPlayerSupportRewardRoleItem CreateLayoutItem()
	{
		return new ActivityNewPlayerSupportRewardRoleItem();
	}

	private void OnConfirmBtnClick()
	{
		CloseMe();
	}

	private void OnGotoBtnClick()
	{
		List<int> trialRoleList = (OpenParam as ActivityNewPlayerSupportRewardViewParam).TrialRoleList;
		int? trialRoleGroupId = TrialRoleConfig.Instance.GetTrialRoleGroupId(trialRoleList[trialRoleList.Count - 1]);
		CloseMe();
		ActivityNewPlayerSupportController.Instance?.OpenTrialRoleView(trialRoleGroupId);
	}
}
