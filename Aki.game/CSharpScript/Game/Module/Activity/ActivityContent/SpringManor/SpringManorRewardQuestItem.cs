using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorRewardQuestItem : GridProxyAbstract<int>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorRewardQuestItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorRewardQuestItem springManorRewardQuestItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					springManorRewardQuestItem.ReceiveButton = new ButtonItem();
					springManorRewardQuestItem.ReceiveButton.SetFunction(springManorRewardQuestItem.OnClickReceive);
					UniTask val = springManorRewardQuestItem.ReceiveButton.OnlyCreateByActorAsync(((UActorComponent)springManorRewardQuestItem.GetItem(1)).GetOwner());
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

	private int TaskId;

	private Action? ReceiveClickCallback;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	private ButtonItem? ReceiveButton;

	public Action<ESpringRewardTaskSkipType>? OnSkipClick;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickSkip));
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

	protected override void OnStart()
	{
		RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(6), () => new CommonItemSmallItemGrid());
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		ReceiveButton?.SetRedDotVisible(bVisible: true);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		ActivitySpringManorTaskData rewardTaskData = SpringManorModel.Instance.ActivityData.GetRewardTaskData(data);
		if (rewardTaskData != null)
		{
			Nullable rewardTaskConfigById = SpringManorConfig.Instance.GetRewardTaskConfigById(data);
			if (rewardTaskConfigById.HasValue)
			{
				TaskId = data;
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(4);
				SpringFestivalReward value = rewardTaskConfigById.Value;
				instance.SetLocalTextNew(text, value.Desc);
				GetText(5).SetText($"{rewardTaskData.Current}/{rewardTaskData.Target}", true);
				RewardConfig instance2 = RewardConfig.Instance;
				value = rewardTaskConfigById.Value;
				List<TItem> dropPackagePreviewItemList = instance2.GetDropPackagePreviewItemList(value.DropId);
				RewardScroll?.RefreshByData(dropPackagePreviewItemList);
				bool uiActive = rewardTaskData.Status == EActivityTaskState.FinishedAndUnclaimed;
				bool uIActive = rewardTaskData.Status == EActivityTaskState.FinishedAndClaimed;
				bool flag = rewardTaskData.Status == EActivityTaskState.Active;
				value = rewardTaskConfigById.Value;
				bool flag2 = value.SkipType > 0;
				ReceiveButton?.SetUiActive(uiActive);
				((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(flag & flag2);
				GetItem(2).SetUIActive(flag && !flag2);
				GetItem(3).SetUIActive(uIActive);
			}
		}
	}

	public void SetReceiveClickCallback(Action callback)
	{
		ReceiveClickCallback = callback;
	}

	private void OnClickSkip()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		if (TaskId == 0)
		{
			return;
		}
		if (!SpringManorModel.Instance.CheckInInstance())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Spring26_BanSkipTips");
			return;
		}
		Nullable rewardTaskConfigById = SpringManorConfig.Instance.GetRewardTaskConfigById(TaskId);
		if (!rewardTaskConfigById.HasValue)
		{
			return;
		}
		SpringFestivalReward value = rewardTaskConfigById.Value;
		switch (value.SkipType)
		{
		case 1:
		{
			value = rewardTaskConfigById.Value;
			EUiViewName name = (EUiViewName)value.SkipParam(0);
			value = rewardTaskConfigById.Value;
			switch (value.SkipParamLength)
			{
			case 1:
				UiManager.Instance.OpenView(name);
				break;
			case 2:
			{
				value = rewardTaskConfigById.Value;
				string text = value.SkipParam(1);
				object obj = null;
				obj = ((!double.TryParse(text, out var result)) ? text : ((object)result));
				UiManager.Instance.OpenView(name, obj);
				break;
			}
			default:
			{
				List<string> list = new List<string>();
				int num = 1;
				while (true)
				{
					int num2 = num;
					value = rewardTaskConfigById.Value;
					if (num2 >= value.SkipParamLength)
					{
						break;
					}
					value = rewardTaskConfigById.Value;
					list.Add(value.SkipParam(num));
					num++;
				}
				UiManager.Instance.OpenView(name, list.ToArray());
				break;
			}
			}
			break;
		}
		case 2:
			SpringManorController.Instance.TrackRewardTask(TaskId);
			break;
		}
		Action<ESpringRewardTaskSkipType>? onSkipClick = OnSkipClick;
		if (onSkipClick != null)
		{
			value = rewardTaskConfigById.Value;
			onSkipClick((ESpringRewardTaskSkipType)value.SkipType);
		}
	}

	private void OnClickReceive(int _)
	{
		ReceiveClickCallback?.Invoke();
	}
}
