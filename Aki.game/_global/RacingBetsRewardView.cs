using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RacingBets.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RacingBetsRewardView : UiTickViewBase
{
	private enum EComponent
	{
		CloseBtn,
		TogLayout,
		RewardLayout,
		ContentItem,
		TimeText,
		MaskButton,
		TitleText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RacingBetsRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RacingBetsRewardView racingBetsRewardView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0119;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b4;
				}
				racingBetsRewardView.GroupDataList = racingBetsRewardView.OpenParam as List<RacingBetsGroupRewardData>;
				UniTask val2;
				if (racingBetsRewardView.GroupDataList != null && racingBetsRewardView.GroupDataList.Count > 0)
				{
					racingBetsRewardView.RewardLayout = new GenericLayout<RacingBetsRewardItem, RacingBetsRewardData>((UUILayoutBase)(object)racingBetsRewardView.GetVerticalLayout(2), racingBetsRewardView.RewardItemProxyCreate);
					racingBetsRewardView.TabLayout = new GenericLayout<RacingBetsRewardTabItem, RacingBetsGroupRewardData>((UUILayoutBase)(object)racingBetsRewardView.GetHorizontalLayout(1), racingBetsRewardView.TabItemProxyCreate);
					val2 = racingBetsRewardView.TabLayout.RefreshByDataAsync(racingBetsRewardView.GroupDataList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0119;
				}
				Log.Instance.Error((ELogModule)239, (ELogAuthor)59, "RacingBetsRewardView invalid OpenParam", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_01b4:
				val.GetResult();
				goto end_IL_000e;
				IL_0119:
				val.GetResult();
				racingBetsRewardView.TabLayout.SelectGridProxy(0);
				racingBetsRewardView.CurGroupRewardData = racingBetsRewardView.GroupDataList[0];
				List<RacingBetsRewardData> rewardDataList = racingBetsRewardView.CurGroupRewardData.GetRewardDataList();
				val2 = racingBetsRewardView.RewardLayout.RefreshByDataAsync(rewardDataList);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_01b4;
				end_IL_000e:;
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

	private RacingBetsGroupRewardData? CurGroupRewardData;

	private List<RacingBetsGroupRewardData> GroupDataList;

	private GenericLayout<RacingBetsRewardTabItem, RacingBetsGroupRewardData> TabLayout;

	private GenericLayout<RacingBetsRewardItem, RacingBetsRewardData> RewardLayout;

	public RacingBetsRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickCloseBtn));
		num++;
		span2[num] = (5, new Action(OnClickCloseBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRacingBetsRewardRefresh, (Action)RefreshView);
		EventSystem.Instance.Add<RacingBetsSeasonData>(EEventName.OnRacingBetsDataRefresh, RefreshView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRacingBetsRewardRefresh, (Action)RefreshView);
		EventSystem.Instance.Remove<RacingBetsSeasonData>(EEventName.OnRacingBetsDataRefresh, RefreshView);
	}

	protected override void OnTick(float _)
	{
		RefreshTimeText();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		double num = TimeUtil.Instance.SetTimeSecond(TimeUtil.Instance.GetNextDayTimeStamp());
		double serverTime = TimeUtil.Instance.GetServerTime();
		double remainTime = num - serverTime;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(remainTime);
		instance.SetLocalTextNew(text, "Dango_DailyTask_Countdown", new _003C_003Ez__ReadOnlySingleElementList<object>(((remainTimeDataFormat != null) ? remainTimeDataFormat.CountDownText : null) ?? ""));
	}

	private void RefreshView()
	{
		RefreshView(null);
	}

	private void RefreshView(RacingBetsSeasonData data)
	{
		if (CurGroupRewardData == null)
		{
			return;
		}
		foreach (RacingBetsRewardTabItem layoutItem in TabLayout.GetLayoutItemList())
		{
			layoutItem.RefreshItem();
		}
		List<RacingBetsRewardData> rewardDataList = CurGroupRewardData.GetRewardDataList();
		RewardLayout.RefreshByData(rewardDataList);
	}

	private void RefreshTimeText()
	{
		UUIText text = GetText(4);
		if (CurGroupRewardData == null)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		double num = TimeUtil.Instance.SetTimeSecond(TimeUtil.Instance.GetNextDayTimeStamp());
		double serverTime = TimeUtil.Instance.GetServerTime();
		double remainTime = num - serverTime;
		LguiUtil instance = LguiUtil.Instance;
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(remainTime);
		instance.SetLocalTextNew(text, "Dango_DailyTask_Countdown", new _003C_003Ez__ReadOnlySingleElementList<object>(((remainTimeDataFormat != null) ? remainTimeDataFormat.CountDownText : null) ?? ""));
		((UUIItem)text).SetUIActive(true);
	}

	private RacingBetsRewardItem RewardItemProxyCreate()
	{
		RacingBetsRewardItem racingBetsRewardItem = new RacingBetsRewardItem();
		racingBetsRewardItem.BindClickGetButtonCallBack(OnClickGetButton);
		return racingBetsRewardItem;
	}

	private RacingBetsRewardTabItem TabItemProxyCreate()
	{
		RacingBetsRewardTabItem racingBetsRewardTabItem = new RacingBetsRewardTabItem();
		racingBetsRewardTabItem.BindClickToggleCallBack(OnClickTabToggle);
		return racingBetsRewardTabItem;
	}

	private void OnClickTabToggle(RacingBetsGroupRewardData groupData)
	{
		if (CurGroupRewardData != groupData)
		{
			CurGroupRewardData = groupData;
			int gridIndex = GroupDataList.FindIndex((RacingBetsGroupRewardData data) => data == groupData);
			TabLayout.SelectGridProxy(gridIndex);
			List<RacingBetsRewardData> rewardDataList = groupData.GetRewardDataList();
			RewardLayout.RefreshByData(rewardDataList);
			RefreshTimeText();
		}
	}

	private void OnClickGetButton()
	{
		List<int> list = new List<int>();
		List<RacingBetsRewardData> list2 = CurGroupRewardData?.GetRewardDataList();
		if (list2 != null)
		{
			foreach (RacingBetsRewardData item in list2)
			{
				if (item.CanReceiveReward())
				{
					list.Add(item.Id);
				}
			}
		}
		RacingBetsController.Instance.RacingBetsRepeatedTaskRewardRequest(list);
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}
}
