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

public class RoleTowerScoreGiftItem : GridProxyAbstract<RoleTowerScoreGiftData>
{
	private static class EChildType
	{
		public const int SprNumBg = 0;

		public const int TxtNeedScore = 1;

		public const int RewardItem = 2;

		public const int PnlRedDot = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerScoreGiftItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerScoreGiftItem roleTowerScoreGiftItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleTowerScoreGiftItem.RewardItemGrid = new SmallItemGrid();
					roleTowerScoreGiftItem.RewardItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
					roleTowerScoreGiftItem.RewardItemGrid.BindOnExtendToggleClicked(roleTowerScoreGiftItem.OnClickItem);
					UniTask val = roleTowerScoreGiftItem.RewardItemGrid.CreateThenShowByActorAsync(((UActorComponent)roleTowerScoreGiftItem.GetItem(2)).GetOwner());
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

	private int ScoreRewardId;

	private SmallItemGrid? RewardItemGrid;

	private TItem? RewardItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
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

	public override void Refresh(RoleTowerScoreGiftData data, bool isSelected, int gridIndex)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		ScoreRewardId = data.ScoreRewardId;
		Nullable scoreRewardCfg = RoleTowerModel.Instance.GetScoreRewardCfg(data.ScoreRewardId);
		if (scoreRewardCfg.HasValue)
		{
			ERoleTowerRewardState num = RoleTowerModel.Instance.GetScoreRewardState(data.ScoreRewardId)?.State ?? ERoleTowerRewardState.UnFinish;
			bool flag = num == ERoleTowerRewardState.CanReceive;
			bool flag2 = num == ERoleTowerRewardState.Received;
			bool flag3 = !flag && !flag2;
			bool flag4 = !flag3;
			UUIText text = GetText(1);
			RoleTowerScoreReward value;
			if (text != null)
			{
				value = scoreRewardCfg.Value;
				text.SetText(value.NeedScore.ToString(), true);
			}
			if (text != null)
			{
				bool flag5 = flag4;
				Nullable val = ((UUIItem)text).changeColor;
				((UUIItem)text).SetChangeColor(flag5, ref val);
			}
			UUISprite sprite = GetSprite(0);
			if (sprite != null)
			{
				bool flag6 = flag4;
				Nullable val = ((UUIItem)sprite).changeColor;
				((UUIItem)sprite).SetChangeColor(flag6, ref val);
			}
			RewardConfig instance = RewardConfig.Instance;
			value = scoreRewardCfg.Value;
			List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.DropId);
			RewardItem = ((dropPackagePreviewItemList.Count > 0) ? new TItem?(dropPackagePreviewItemList[0]) : ((TItem?)null));
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(RewardItem.HasValue);
			}
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(flag);
			}
			if (RewardItem.HasValue && RewardItemGrid != null)
			{
				RewardItemGrid.Apply(new PropSmallItemGrid
				{
					Data = scoreRewardCfg.Value,
					ItemConfigId = RewardItem.Value.ItemData.ItemId,
					BottomText = RewardItem.Value.Count.ToString(),
					IsReceivableVisible = flag,
					IsReceivedVisible = flag2,
					IsRedDotVisible = false
				});
				RewardItemGrid.SetLockBlackVisible(flag3);
			}
		}
	}

	private void OnClickItem(MediumItemGridExtendCallback _)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if ((RoleTowerModel.Instance.GetScoreRewardState(ScoreRewardId)?.State ?? ERoleTowerRewardState.UnFinish) == ERoleTowerRewardState.CanReceive)
		{
			int[] array = RoleTowerModel.Instance.GetCanReceiveScoreRewardIds();
			if (array.Length == 0)
			{
				array = new int[1] { ScoreRewardId };
			}
			UniTaskExtensions.Forget(RoleTowerController.Instance.ScoreRewardReceiveRequest(array));
		}
		else if (RewardItem.HasValue)
		{
			ItemController.Instance.OpenItemTipsByItemId(RewardItem.Value.ItemData.ItemId);
		}
	}

	public override object GetKey(RoleTowerScoreGiftData data, int displayIndex)
	{
		return data.ScoreRewardId;
	}
}
