using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolLimitTimeRewardBottomItem : UiPanelBase
{
	private class EComponents
	{
		public const int RewardItem = 0;

		public const int NameText = 1;

		public const int SubText = 2;

		public const int SliderItem = 3;

		public const int NumText = 4;

		public const int DoingItem = 5;

		public const int GetBtn = 6;

		public const int FinishMaskItem = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolLimitTimeRewardBottomItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolLimitTimeRewardBottomItem solarSchoolLimitTimeRewardBottomItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0115;
					}
					solarSchoolLimitTimeRewardBottomItem.ActivityData = solarSchoolLimitTimeRewardBottomItem.OpenParam as SolarSchoolActivityData;
					solarSchoolLimitTimeRewardBottomItem.RewardItem = new ActivitySmallItemGrid();
					val2 = solarSchoolLimitTimeRewardBottomItem.RewardItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolLimitTimeRewardBottomItem.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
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
				solarSchoolLimitTimeRewardBottomItem.GetButtonItem = new SolarSchoolBtnItem();
				val2 = solarSchoolLimitTimeRewardBottomItem.GetButtonItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolLimitTimeRewardBottomItem.GetItem(6)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_0115;
				IL_0115:
				val.GetResult();
				solarSchoolLimitTimeRewardBottomItem.GetButtonItem.SetClickCallback(solarSchoolLimitTimeRewardBottomItem.GetBtnClick);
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

	private SolarSchoolActivityData? ActivityData;

	private ActivitySmallItemGrid RewardItem;

	private SolarSchoolBtnItem? GetButtonItem;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISliderComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private void GetBtnClick()
	{
		SolarSchoolController.Instance.GetRewardTaskProgressReward(ActivityData.Id);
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
		RefreshView();
	}

	public void RefreshView()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSolarSchoolActivityById.GetConfig(ActivityData.Id, true);
		if (config.HasValue)
		{
			SolarSchoolActivity value = config.Value;
			int limitAccDropId = value.LimitAccDropId;
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(limitAccDropId);
			ItemGridData data = new ItemGridData
			{
				Item = dropPackagePreviewItemList[0],
				HasClaimed = ActivityData.IsGetLimitTaskProgressReward
			};
			RewardItem.Refresh(data);
			value = config.Value;
			int limitAccNeedNum = value.LimitAccNeedNum;
			string name = InventoryConfig.Instance.GetItemConfigData(dropPackagePreviewItemList[0].ItemData.ItemId).Name;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), name);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "SolarSchoolLimitedTimeRewardCounting", new _003C_003Ez__ReadOnlySingleElementList<object>(limitAccNeedNum));
			int taskFinishNum = ActivityData.GetTaskFinishNum((SolarSchoolTaskType)1);
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "SolarSchoolRewardCounting", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { taskFinishNum, limitAccNeedNum }));
			bool isGetLimitTaskProgressReward = ActivityData.IsGetLimitTaskProgressReward;
			bool flag = taskFinishNum >= limitAccNeedNum;
			bool flag2 = flag && !isGetLimitTaskProgressReward;
			GetItem(5).SetUIActive(!flag);
			GetButtonItem?.SetUiActive(flag2);
			GetButtonItem?.SetRedDotVisible(flag2);
			GetItem(7).SetUIActive(isGetLimitTaskProgressReward);
			GetSlider(3).SetValue((float)taskFinishNum / (float)limitAccNeedNum, true);
		}
	}
}
