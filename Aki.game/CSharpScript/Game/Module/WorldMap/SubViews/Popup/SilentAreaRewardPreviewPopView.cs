using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Popup;

public class SilentAreaRewardPreviewPopView : UiViewBase
{
	public static class ERewardPreviewComponents
	{
		public const int TxtTitle = 1;

		public const int RewardScrollList = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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

	private int ExchangeRewardId;

	private GenericScrollViewNew<RewardPreviewListItem, TLevelDropReward>? RewardScroll;

	public SilentAreaRewardPreviewPopView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RewardScroll = new GenericScrollViewNew<RewardPreviewListItem, TLevelDropReward>(GetScrollViewWithScrollbar(2), RewardPreviewItemCreateFunc);
		ExchangeRewardId = (int)OpenParam;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "SilentArea_rewardinfo");
	}

	protected override void OnBeforeShow()
	{
		ShowReward();
	}

	private void ShowReward()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigExchangeRewardById.GetConfig(ExchangeRewardId, true);
		if (!config.HasValue)
		{
			return;
		}
		List<TLevelDropReward> list = new List<TLevelDropReward>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			ExchangeReward value = config.Value;
			if (num2 >= value.RewardIdLength)
			{
				break;
			}
			value = config.Value;
			Nullable val = value.RewardId(num);
			TLevelDropReward item = default;
			DicIntInt value2 = val.Value;
			item.WorldLevel = value2.Key;
			value2 = val.Value;
			item.DropId = value2.Value;
			list.Add(item);
			num++;
		}
		list.Sort((TLevelDropReward a, TLevelDropReward b) => a.WorldLevel - b.WorldLevel);
		List<TLevelDropReward> list2 = new List<TLevelDropReward>();
		int num3 = WorldLevelModel.Instance?.CurWorldLevel ?? 0;
		int num4 = 0;
		int selectIndex = 0;
		foreach (TLevelDropReward item2 in list)
		{
			list2.Add(item2);
			if (num4 < item2.WorldLevel && num3 >= item2.WorldLevel)
			{
				num4 = item2.WorldLevel;
				selectIndex = list2.Count - 1;
			}
		}
		if (RewardScroll == null)
		{
			return;
		}
		TTimerAction val3 = default;
		UniTaskExtension.Finally(RewardScroll.RefreshByDataAsync(list), (Action)(() =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
			TTimerAction val2 = val3;
			if (val2 == null)
			{
				val3 = (float delta) =>
				{
					RewardScroll?.ScrollToTopByIndex(selectIndex);
				};
				TTimerAction val4 = val3;
				val3 = val3;
				val2 = val4;
			}
			gameplayTimeInstance.Next(val2, (Stat)null, (string)null);
		}));
	}

	private RewardPreviewListItem RewardPreviewItemCreateFunc()
	{
		return new RewardPreviewListItem();
	}
}
