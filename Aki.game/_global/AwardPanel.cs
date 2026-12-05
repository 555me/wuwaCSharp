using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AwardPanel : UiPanelBase
{
	private class EComponents
	{
		public const int CommonRedDotItem = 0;

		public const int RewardBtn1 = 1;

		public const int RewardBtn2 = 2;

		public const int RewardBtn3 = 3;

		public const int TimeItem = 4;

		public const int TimeCountText = 5;

		public const int TimeTipsItem = 6;

		public const int TimeTipsText = 7;

		public const int RewardReceiveItem = 8;

		public const int RewardSelfBtn = 9;

		public const int UnClaimableItem = 10;

		public const int ClaimableItem = 11;

		public const int ClaimedItem = 12;

		public const int ClaimedMaskItem = 13;

		public const int ClaimedTextItem = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AwardPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AwardPanel awardPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					int num2 = 1;
					for (int i = 0; i < 3; i++)
					{
						AwardItem awardItem = new AwardItem();
						awardPanel.AwardItems.Add(awardItem);
						list.Add(awardItem.CreateThenShowByActorAsync(((UActorComponent)awardPanel.GetButton(num2++)).GetOwner()));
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

	private TimePointRewardData? Data;

	private int? ActivityId;

	private readonly List<AwardItem> AwardItems = new List<AwardItem>();

	private const int REWARD_COUNT = 3;

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickItem1));
		num++;
		span2[num] = (2, new Action(OnClickItem2));
		num++;
		span2[num] = (3, new Action(OnClickItem3));
		num++;
		span2[num] = (9, new Action(OnClickReceive));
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

	public void SetActivityId(int activeId)
	{
		ActivityId = activeId;
	}

	public void Refresh(TimePointRewardData data)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable timePointRewardById = ActivityTimePointRewardConfig.Instance.GetTimePointRewardById(Data.Id);
		if (timePointRewardById.HasValue)
		{
			for (int i = 0; i < 3; i++)
			{
				TimePointRewardActivity value = timePointRewardById.Value;
				IntPair value2 = value.Rewards(i).Value;
				AwardItems[i].Refresh(Data, value2);
			}
		}
	}

	public void RefreshState(TimePointRewardData data, string tipsTextId)
	{
		bool flag = data.RewardState == ETimePointRewardState.Lock;
		bool uIActive = data.RewardState == ETimePointRewardState.UnlockAndUnClaimed;
		bool uIActive2 = data.RewardState == ETimePointRewardState.UnlockAndClaimed;
		GetItem(10).SetUIActive(flag);
		GetItem(11).SetUIActive(uIActive);
		GetItem(12).SetUIActive(uIActive2);
		GetItem(13).SetUIActive(uIActive2);
		GetItem(14).SetUIActive(uIActive2);
		GetItem(8).SetUIActive(uIActive);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), tipsTextId);
		GetItem(6).SetUIActive(flag);
		GetItem(4).SetUIActive(flag);
		if (flag)
		{
			double num = (double)data.RewardTime - TimeUtil.Instance.GetServerTimeStamp();
			SetTimeText(num);
			if (num <= 1.0)
			{
				data.HasUnlock = true;
			}
		}
		if (ActivityTimePointRewardConfig.Instance.GetTimePointRewardById(data.Id).HasValue)
		{
			for (int i = 0; i < 3; i++)
			{
				AwardItems[i].RefreshState(data);
			}
			GetItem(0).SetUIActive(data.RewardState == ETimePointRewardState.UnlockAndUnClaimed);
			RefreshItemBtn(data);
		}
	}

	private void RefreshItemBtn(TimePointRewardData data)
	{
		for (int i = 0; i < 3; i++)
		{
			AwardItems[i].RefreshState(data);
		}
	}

	private void SetTimeText(double leftTime)
	{
		double num = leftTime * TimeUtil.Instance.Millisecond;
		if (num >= 86400.0)
		{
			double num2 = num / TimeUtil.Instance.Hour;
			double num3 = Math.Floor(num2 / TimeUtil.Instance.OneDayHourCount);
			double value = Math.Floor(num2 - num3 * TimeUtil.Instance.OneDayHourCount);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "AnniversaryWelfare_LeftTime_Day", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				$"<color={"#ffe04f"}>{num3}</color>",
				$"<color={"#ffe04f"}>{value}</color>"
			}));
		}
		else if (num >= 3600.0)
		{
			double num4 = num / TimeUtil.Instance.Minute;
			double num5 = Math.Floor(num4 / TimeUtil.Instance.Minute);
			double value2 = Math.Floor(num4 - num5 * TimeUtil.Instance.Minute);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "AnniversaryWelfare_LeftTime_Hour", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				$"<color={"#ffe04f"}>{num5}</color>",
				$"<color={"#ffe04f"}>{value2}</color>"
			}));
		}
		else if (num >= 60.0)
		{
			double num6 = Math.Floor(num / TimeUtil.Instance.Minute);
			double value3 = Math.Floor(num - num6 * TimeUtil.Instance.Minute);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "AnniversaryWelfare_LeftTime_Second", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				$"<color={"#ffe04f"}>{num6}</color>",
				$"<color={"#ffe04f"}>{value3}</color>"
			}));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "AnniversaryWelfare_LeftTime_LessSecond", new _003C_003Ez__ReadOnlySingleElementList<object>($"<color={"#ffe04f"}>{Math.Max(Math.Floor(num), 1.0)}</color>"));
		}
	}

	private void OnClickReceive()
	{
		if (Data.RewardState == ETimePointRewardState.UnlockAndUnClaimed)
		{
			ActivityTimePointRewardController.Instance.GetRewardById(ActivityId.Value, Data.Id);
		}
	}

	private void OnClickItem1()
	{
		OnClickItem(0);
	}

	private void OnClickItem2()
	{
		OnClickItem(1);
	}

	private void OnClickItem3()
	{
		OnClickItem(2);
	}

	private void OnClickItem(int awardIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		Nullable timePointRewardById = ActivityTimePointRewardConfig.Instance.GetTimePointRewardById(Data.Id);
		if (timePointRewardById.HasValue)
		{
			TimePointRewardActivity value = timePointRewardById.Value;
			Nullable val = value.Rewards(awardIndex);
			if (val.HasValue)
			{
				IntPair value2 = val.Value;
				int item = value2.Item1;
				ItemController.Instance.OpenItemTipsByItemId(item);
			}
		}
	}
}
