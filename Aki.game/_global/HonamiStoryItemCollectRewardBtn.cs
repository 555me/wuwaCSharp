using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryItemCollectRewardBtn : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryItemCollectRewardBtn _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryItemCollectRewardBtn CS_0024_003C_003E8__locals6 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals6.RewardItem = new CommonItemSmallItemGrid();
					UniTask val = CS_0024_003C_003E8__locals6.RewardItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals6.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals6.RewardItem.SetAllowClickBack(isAllow: false);
				CS_0024_003C_003E8__locals6.RewardItem.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
				{
					CS_0024_003C_003E8__locals6.OnClickRewardBtn();
				});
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

	private HonamiStoryItemCollectionData? CurSelectItemData;

	private CommonItemSmallItemGrid? RewardItem;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickRewardBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshView(HonamiStoryItemCollectionData itemData)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		CurSelectItemData = itemData;
		((UUIItem)GetSprite(2)).SetUIActive(CurSelectItemData.State == EHonamiStoryCollectState.Finished);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		DropPackage value = ConfigDropPackageById.GetConfig(itemData.DropId, true).Value;
		using (Dictionary<int, int>.Enumerator enumerator = value.DropPreview().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				var (itemId, count) = enumerator.Current;
				TItem data = new TItem(new InventoryDefine.GetItemData(itemId, 0), count);
				RewardItem?.Refresh(data);
			}
		}
		RewardItem.SetLockBlackVisible(itemData.State == EHonamiStoryCollectState.Unfinished);
		RewardItem.SetRedDotVisible(itemData.State == EHonamiStoryCollectState.Finished);
		GetItem(3).SetUIActive(itemData.State == EHonamiStoryCollectState.Finished);
		GetItem(4).SetUIActive(itemData.State == EHonamiStoryCollectState.Finished);
		RewardItem.SetReceivedVisible(itemData.State == EHonamiStoryCollectState.GotReward);
	}

	private void OnClickRewardBtn()
	{
		if (CurSelectItemData != null)
		{
			switch (CurSelectItemData.State)
			{
			case EHonamiStoryCollectState.Finished:
				HonamiStoryController.Instance.SendHonamiStoryItemCollectionRequest(new List<int> { CurSelectItemData.Id });
				break;
			case EHonamiStoryCollectState.GotReward:
				break;
			case EHonamiStoryCollectState.Unfinished:
				ScrollingTipsController.Instance.ShowTipsByTextId("ConditionGroup_12902001_HintText");
				break;
			}
		}
	}
}
