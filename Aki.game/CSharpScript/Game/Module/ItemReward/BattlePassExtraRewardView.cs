using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class BattlePassExtraRewardView : UiViewBase
{
	private class EComponent
	{
		public const int RightButton = 0;

		public const int LeftButton = 1;

		public const int UpScroll = 2;

		public const int UpScrollItem = 3;

		public const int DownScroll = 4;

		public const int DownScrollItem = 5;

		public const int TxtTips = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattlePassExtraRewardView _003C_003E4__this;

		private void MoveNext()
		{
			BattlePassExtraRewardView battlePassExtraRewardView = _003C_003E4__this;
			try
			{
				battlePassExtraRewardView.DataCache = battlePassExtraRewardView.OpenParam as RewardData<IBattlePassExtraRewardInfo>;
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

	private RewardData<IBattlePassExtraRewardInfo>? DataCache;

	private GenericScrollViewNew<RewardSmallItemGrid, RewardItemData>? CommonScroll;

	private GenericScrollViewNew<RewardSmallItemGrid, RewardItemData>? ExtraScroll;

	private ItemGridBase? SelectedItemGrid;

	public BattlePassExtraRewardView(UiViewInfo info)
		: base(info)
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
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickRight));
		num++;
		span2[num] = (1, new Action(OnClickLeft));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		CommonScroll = new GenericScrollViewNew<RewardSmallItemGrid, RewardItemData>(GetScrollViewWithScrollbar(2), OnCreateRewardItem);
		ExtraScroll = new GenericScrollViewNew<RewardSmallItemGrid, RewardItemData>(GetScrollViewWithScrollbar(4), OnCreateRewardItem);
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		SelectedItemGrid = null;
		CommonScroll = null;
		ExtraScroll = null;
	}

	private void Refresh()
	{
		List<RewardItemData> list = DataCache?.GetRewardInfo().CommonItems;
		if (list != null)
		{
			list.Sort(SortCompare);
			CommonScroll?.RefreshByData(list);
		}
		List<RewardItemData> list2 = DataCache?.GetRewardInfo().ExtraItems;
		if (list2 != null)
		{
			list2.Sort(SortCompare);
			ExtraScroll?.RefreshByData(list2);
		}
		string text = DataCache?.GetRewardInfo().TipsTextId;
		if (text != null)
		{
			UUIText? text2 = GetText(6);
			if (text2 != null)
			{
				text2.ShowTextNew(text);
			}
		}
	}

	private int SortCompare(RewardItemData aRewardItem, RewardItemData bRewardItem)
	{
		EDropItemType dropItemType = aRewardItem.GetDropItemType();
		EDropItemType dropItemType2 = bRewardItem.GetDropItemType();
		if (dropItemType != dropItemType2)
		{
			return dropItemType2 - dropItemType;
		}
		int typeSortIndex = aRewardItem.GetTypeSortIndex();
		int typeSortIndex2 = bRewardItem.GetTypeSortIndex();
		if (typeSortIndex != typeSortIndex2)
		{
			return typeSortIndex2 - typeSortIndex;
		}
		int qualityId = aRewardItem.GetQualityId();
		int qualityId2 = bRewardItem.GetQualityId();
		if (qualityId != qualityId2)
		{
			return qualityId2 - qualityId;
		}
		return aRewardItem.ConfigId - bRewardItem.ConfigId;
	}

	private RewardSmallItemGrid OnCreateRewardItem()
	{
		RewardSmallItemGrid rewardSmallItemGrid = new RewardSmallItemGrid();
		rewardSmallItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		rewardSmallItemGrid.BindOnExtendToggleClicked(OnClickedRewardItem);
		return rewardSmallItemGrid;
	}

	private void OnClickedRewardItem(MediumItemGridExtendCallback callbackParameter)
	{
		SelectedItemGrid?.SetSelected(bSelected: false, bForce: true);
		SelectedItemGrid = callbackParameter.MediumItemGrid;
		RewardItemData obj = callbackParameter.Data as RewardItemData;
		int configId = obj.ConfigId;
		int uniqueId = obj.UniqueId;
		if (uniqueId > 0)
		{
			ItemController.Instance.OpenItemTipsByItemUid(uniqueId, configId);
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(configId);
		}
	}

	private void OnClickRight()
	{
		CloseMe();
		DataCache?.GetRewardInfo().RightAction();
	}

	private void OnClickLeft()
	{
		CloseMe();
		DataCache?.GetRewardInfo().LeftAction();
	}
}
