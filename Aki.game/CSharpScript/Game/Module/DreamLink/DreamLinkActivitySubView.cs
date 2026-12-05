using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkActivitySubView : ActivitySubViewBase
{
	private class EDreamLinkActivitySubViewDefine
	{
		public const int CommonActivityInfo = 0;

		public const int LimitTimeReward = 1;

		public const int PermanentReward = 2;

		public const int PanelStage1 = 3;

		public const int PanelStage2 = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideSelfAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DreamLinkActivitySubView _003C_003E4__this;

		private void MoveNext()
		{
			DreamLinkActivitySubView dreamLinkActivitySubView = _003C_003E4__this;
			try
			{
				dreamLinkActivitySubView.RewardItem?.SetActive(visibility: false);
				dreamLinkActivitySubView.LimitTimeRewardItem?.SetActive(visibility: false);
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

		public DreamLinkActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DreamLinkActivitySubView dreamLinkActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					dreamLinkActivitySubView.GeneralActivityInfo = new ActivitySubViewGeneralInfo();
					dreamLinkActivitySubView.GeneralActivityInfo.SetData(dreamLinkActivitySubView.ActivityBaseData);
					dreamLinkActivitySubView.GeneralActivityInfo.SetClickFunc(dreamLinkActivitySubView.OnBtnClick);
					ActivitySubViewGeneralInfo? generalActivityInfo = dreamLinkActivitySubView.GeneralActivityInfo;
					UUIItem? item = dreamLinkActivitySubView.GetItem(0);
					list.Add(generalActivityInfo.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null));
					dreamLinkActivitySubView.RewardItem = new DreamLinkScoreRewardItem(dreamLinkActivitySubView.ActivityBaseData);
					DreamLinkScoreRewardItem? rewardItem = dreamLinkActivitySubView.RewardItem;
					UUIItem? item2 = dreamLinkActivitySubView.GetItem(2);
					list.Add(rewardItem.CreateByActorAsync((item2 != null) ? ((UActorComponent)item2).GetOwner() : null));
					dreamLinkActivitySubView.LimitTimeRewardItem = new DreamLinkLimitTimeRewardItem(dreamLinkActivitySubView.ActivityBaseData);
					DreamLinkLimitTimeRewardItem? limitTimeRewardItem = dreamLinkActivitySubView.LimitTimeRewardItem;
					UUIItem? item3 = dreamLinkActivitySubView.GetItem(1);
					list.Add(limitTimeRewardItem.CreateByActorAsync((item3 != null) ? ((UActorComponent)item3).GetOwner() : null));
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

	public ActivitySubViewGeneralInfo? GeneralActivityInfo;

	private DreamLinkLimitTimeRewardItem? LimitTimeRewardItem;

	private DreamLinkScoreRewardItem? RewardItem;

	protected new DreamLinkData? ActivityBaseData => base.ActivityBaseData as DreamLinkData;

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

	[AsyncStateMachine(typeof(_003COnBeforeHideSelfAsync_003Ed__8))]
	protected override UniTask OnBeforeHideSelfAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideSelfAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideSelfAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshView()
	{
		RefreshStage();
		RefreshButton();
		LimitTimeRewardItem?.RefreshActive();
		RewardItem?.SetActive(ActivityBaseData?.IsUnLock() ?? false);
		DreamLinkData? activityBaseData = ActivityBaseData;
		if (activityBaseData != null && activityBaseData.IsUnLock())
		{
			RewardItem?.RefreshPerformance();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshSubPackageDownLoadByPriority, (Action)OnRefreshSubPackageDownLoadByPriority);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshSubPackageDownLoadByPriority, (Action)OnRefreshSubPackageDownLoadByPriority);
	}

	private void OnRefreshSubPackageDownLoadByPriority()
	{
		RefreshButton();
	}

	private void OnBtnClick(ActivityBaseData data)
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			ActivityController.Instance.OpenActivityContentView(ActivityBaseData);
		});
	}

	private void RefreshStage()
	{
		DreamLinkData? activityBaseData = ActivityBaseData;
		bool flag = activityBaseData != null && activityBaseData.GetInstStage() == EDreamLinkStage.First;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
	}

	private void RefreshButton()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		DreamLinkData? activityBaseData = ActivityBaseData;
		if (activityBaseData == null || !activityBaseData.IsDreamLinkFunctionUnlock(0))
		{
			GeneralActivityInfo?.SetFunctionRedDotVisible(ActivityBaseData?.GetQuestRedDotState() ?? false);
			GeneralActivityInfo?.SetBtnText("PrefabTextItem_2152138235_Text");
			return;
		}
		bool flag = SubPackageDownLoadModel.Instance.CheckActivityTeleportHaveSubPackage(ActivityBaseData?.Id ?? 0);
		if (!flag)
		{
			ActivityFunctionalTypeA? activityFunctionalTypeA = GeneralActivityInfo?.GetFunctional();
			DreamLinkData? activityBaseData2 = ActivityBaseData;
			object obj;
			Activity valueOrDefault;
			if (activityBaseData2 == null)
			{
				obj = null;
			}
			else
			{
				ref Nullable localConfig = ref activityBaseData2.LocalConfig;
				if (!localConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					valueOrDefault = localConfig.GetValueOrDefault();
					obj = valueOrDefault.GetDownLoadSubPackageListArray();
				}
			}
			int[] array = (int[])obj;
			if (activityFunctionalTypeA != null)
			{
				DreamLinkData? activityBaseData3 = ActivityBaseData;
				object textId;
				if (activityBaseData3 == null)
				{
					textId = null;
				}
				else
				{
					ref Nullable localConfig2 = ref activityBaseData3.LocalConfig;
					if (!localConfig2.HasValue)
					{
						textId = null;
					}
					else
					{
						valueOrDefault = localConfig2.GetValueOrDefault();
						textId = valueOrDefault.AreaTips;
					}
				}
				activityFunctionalTypeA.SetPerformanceSubPackageLock((string)textId, (array == null) ? null : new List<int>(array));
			}
			activityFunctionalTypeA?.SetLockTextByTextId("SubPackageDownLoad_ActivityLock_Des");
			activityFunctionalTypeA?.SetPanelConditionVisible(!flag);
			activityFunctionalTypeA?.FunctionButton?.SetUiActive(flag);
			activityFunctionalTypeA?.PanelActivate?.SetUiActive(flag);
		}
		else
		{
			GeneralActivityInfo?.SetFunctionRedDotVisible(ActivityBaseData?.RedPointShowState ?? false);
			GeneralActivityInfo?.SetBtnText("FragmentMemoryEnterText");
		}
	}
}
