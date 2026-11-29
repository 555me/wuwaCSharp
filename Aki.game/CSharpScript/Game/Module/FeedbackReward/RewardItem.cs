using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.FeedbackReward;

internal class RewardItem : GridProxyAbstract<int>
{
	private enum ERewardItem
	{
		BarItem,
		FinishItem,
		GirdItem,
		PointText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RewardItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RewardItem rewardItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rewardItem.ShowItem = new SmallItemGrid();
					UniTask val = rewardItem.ShowItem.CreateThenShowByActorAsync(((UActorComponent)rewardItem.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				rewardItem.ShowItem.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
				rewardItem.ShowItem.BindOnExtendToggleClicked(rewardItem.OnExtendToggleClicked);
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

	public int RewardId;

	private SmallItemGrid? ShowItem;

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Nullable givebackScoreRewardById = FeedbackRewardConfig.Instance.GetGivebackScoreRewardById(data);
		if (!givebackScoreRewardById.HasValue)
		{
			return;
		}
		RewardId = data;
		UUIText? text = GetText(3);
		GivebackScoreReward value = givebackScoreRewardById.Value;
		text.SetText(value.Target.ToString(), true);
		EFeedbackRewardState feedbackRewardState = FeedbackRewardModel.Instance.GetFeedbackRewardState(data);
		RewardConfig instance = RewardConfig.Instance;
		value = givebackScoreRewardById.Value;
		Nullable dropPackage = instance.GetDropPackage(value.DropId);
		if (dropPackage.HasValue)
		{
			DropPackage value2 = dropPackage.Value;
			using Dictionary<int, int>.Enumerator enumerator = value2.DropPreview().GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				PropSmallItemGrid parameters = new PropSmallItemGrid
				{
					Data = current.Key,
					ItemConfigId = current.Key,
					BottomText = ((current.Value > 0) ? current.Value.ToString() : null),
					IsStarReceivableVisible = (feedbackRewardState == EFeedbackRewardState.Finish),
					IsReceivedVisible = (feedbackRewardState == EFeedbackRewardState.Claimed)
				};
				ShowItem?.Apply(parameters);
			}
		}
		GetItem(0).SetUIActive(gridIndex > 0);
		GetItem(1).SetUIActive(feedbackRewardState >= EFeedbackRewardState.Finish);
	}

	private void OnExtendToggleClicked(MediumItemGridExtendCallback _)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (FeedbackRewardModel.Instance.GetFeedbackRewardState(RewardId) != EFeedbackRewardState.Finish)
		{
			Nullable givebackScoreRewardById = FeedbackRewardConfig.Instance.GetGivebackScoreRewardById(RewardId);
			if (givebackScoreRewardById.HasValue)
			{
				GivebackScoreReward value = givebackScoreRewardById.Value;
				if (value.ShowType == 3)
				{
					ItemController instance = ItemController.Instance;
					value = givebackScoreRewardById.Value;
					instance.OpenTitleTipsByItemId(value.SkipParam);
				}
				else
				{
					ItemController instance2 = ItemController.Instance;
					value = givebackScoreRewardById.Value;
					instance2.OpenItemTipsByItemId(value.SkipParam);
				}
			}
		}
		else
		{
			UniTaskExtensions.Forget(FeedbackRewardController.Instance.GivebackRewardRequest());
		}
	}

	public void SetPreviewVisible(bool value)
	{
		ShowItem?.SetPreviewVisible(value);
	}
}
