using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleGiftView : ActivitySubViewBase
{
	private enum ENode
	{
		ItemCommonInfo,
		ItemRoleDesc,
		BtnGetReward,
		ItemLock,
		ItemRewarded
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public RoleGiftView _003C_003E4__this;

		public ActivityBaseData activityData;

		internal void _003COnBeforeStartAsync_003Eb__0(ActivityBaseData? _)
		{
			_003C_003E4__this.OnBtnGetRewardClick();
		}

		internal void _003COnBeforeStartAsync_003Eb__1(int _)
		{
			_003C_003E4__this.OnBtnGetRewardClick();
		}

		internal void _003COnBeforeStartAsync_003Eb__2()
		{
			ActivityController.Instance.OpenActivityConditionView(activityData.Id);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleGiftView _003C_003E4__this;

		private _003C_003Ec__DisplayClass8_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleGiftView roleGiftView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018b;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass8_0();
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				if (roleGiftView.ActivityBaseData != null)
				{
					_ = roleGiftView.ActivityBaseData.Id;
					roleGiftView.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					roleGiftView.CommonInfoPanel.SetData(roleGiftView.ActivityBaseData);
					roleGiftView.CommonInfoPanel.SetClickFunc((ActivityBaseData? _) =>
					{
						_003C_003E8__1._003C_003E4__this.OnBtnGetRewardClick();
					});
					roleGiftView.DescComponent = new RoleDescribeComponent();
					UniTask val2 = roleGiftView.DescComponent.CreateThenShowByActorAsync(((UActorComponent)roleGiftView.GetItem(1)).GetOwner());
					roleGiftView.LockPanel = new FunctionalPanelConditionLock();
					UniTask val3 = roleGiftView.LockPanel.CreateThenShowByActorAsync(((UActorComponent)roleGiftView.GetItem(3)).GetOwner());
					roleGiftView.RewardBtnItem = new ButtonItem();
					UniTask val4 = roleGiftView.RewardBtnItem.CreateThenShowByActorAsync(((UActorComponent)roleGiftView.GetItem(2)).GetOwner());
					UniTask val5 = UniTask.WhenAll(new UniTask[4]
					{
						roleGiftView.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)roleGiftView.GetItem(0)).GetOwner()),
						val2,
						val3,
						val4
					});
					val = val5.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_018b;
				}
				goto end_IL_000e;
				IL_018b:
				val.GetResult();
				roleGiftView.CommonInfoPanel?.SetRewardComponentVisible(visible: false);
				roleGiftView.RewardBtnItem?.SetFunction((int _) =>
				{
					_003C_003E8__1._003C_003E4__this.OnBtnGetRewardClick();
				});
				_003C_003E8__1.activityData = roleGiftView.ActivityBaseData;
				roleGiftView.LockPanel.ButtonCallBack = () =>
				{
					ActivityController.Instance.OpenActivityConditionView(_003C_003E8__1.activityData.Id);
				};
				roleGiftView.DescComponent.SetUiActive(visibility: true);
				roleGiftView.DescComponent.SetLookBtnActive(active: true);
				roleGiftView.DescComponent.OnClickLookCallback = roleGiftView.OnBtnCheckDetailClick;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	public RoleGiftData? RoleGiftDataField;

	private ActivitySubViewGeneralInfo? CommonInfoPanel;

	private RoleDescribeComponent? DescComponent;

	private FunctionalPanelConditionLock? LockPanel;

	private ButtonItem? RewardBtnItem;

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnSetData()
	{
		RoleGiftDataField = ActivityBaseData as RoleGiftData;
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

	protected override void OnStart()
	{
		RefreshView();
	}

	protected override void OnRefreshView()
	{
		CommonInfoPanel?.OnRefreshView();
		Refresh();
	}

	private void Refresh()
	{
		RoleGiftData roleGiftDataField = RoleGiftDataField;
		if (roleGiftDataField != null)
		{
			bool flag = roleGiftDataField.IsUnLock();
			GetItem(3).SetUIActive(!flag);
			bool flag2 = flag && !roleGiftDataField.GetRewardHadGet();
			RewardBtnItem?.SetUiActive(flag2);
			RewardBtnItem?.SetEnableClick(flag2);
			RewardBtnItem?.SetRedDotVisible(flag2);
			CommonInfoPanel?.GetFunctional()?.SetFunctionRedDotVisible(flag2);
			GetItem(4).SetUIActive(roleGiftDataField.GetRewardHadGet());
			CommonInfoPanel?.GetFunctional()?.SetUiActive(visibility: false);
			int roleId = roleGiftDataField.GetRoleId();
			if (roleId > 0)
			{
				DescComponent?.Update(roleId);
			}
		}
	}

	private void OnBtnCheckDetailClick()
	{
		RoleGiftData roleGiftDataField = RoleGiftDataField;
		if (roleGiftDataField == null)
		{
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("reason", "no_gift_data");
			buffer[1] = ("activityId", ActivityBaseData?.Id);
			RoleGiftUtil.Debug("OnBtnCheckDetailClick", buffer);
			return;
		}
		int roleTrialId = roleGiftDataField.GetRoleTrialId();
		if (roleTrialId == 0)
		{
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("reason", "no_role_trial_id");
			buffer2[1] = ("activityId", roleGiftDataField.Id);
			buffer2[2] = ("roleId", roleGiftDataField.GetRoleId());
			RoleGiftUtil.Debug("OnBtnCheckDetailClick", buffer2);
			return;
		}
		_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
		buffer3[0] = ("reason", "open_preview");
		buffer3[1] = ("roleTrialId", roleTrialId);
		RoleGiftUtil.Debug("OnBtnCheckDetailClick", buffer3);
		RoleController instance = RoleController.Instance;
		int num = 1;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = roleTrialId;
		instance.OpenRoleMainView(ERoleAgentType.Preview, 0, list);
	}

	private void OnBtnGetRewardClick()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityBaseData != null)
		{
			int id = ActivityBaseData.Id;
			RoleGiftUtil.Debug("点击领奖", ("activityId", (object)id));
			UniTaskExtensions.Forget(RoleGiftController.Instance.RequestRoleGiftReward(id));
		}
	}
}
