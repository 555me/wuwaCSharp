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

public class ActivitySubMapExploreItem : GridProxyAbstract<IActivitySubMapExploreItemData>
{
	private class EChildType
	{
		public const int ToggleGetBtn = 0;

		public const int ItemCommonReward = 1;

		public const int TextureCanGet = 2;

		public const int TxtRewardDesc = 3;

		public const int ItemRedDot = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubMapExploreItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubMapExploreItem activitySubMapExploreItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)activitySubMapExploreItem).OnBeforeStartAsync();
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
				activitySubMapExploreItem.RewardItem = new SmallItemGrid();
				activitySubMapExploreItem.RewardItem.Initialize(((UActorComponent)activitySubMapExploreItem.GetItem(1)).GetOwner());
				activitySubMapExploreItem.RewardItem.BindOnExtendToggleClicked(activitySubMapExploreItem.OnClickReward);
				activitySubMapExploreItem.RewardItem.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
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

	private IActivitySubMapExploreItemData ItemData;

	public Action<IActivitySubMapExploreItemData>? ClickCallBack;

	private SmallItemGrid? RewardItem;

	public Action<IActivitySubMapExploreItemData>? GetRewardCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnGetReward));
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

	public override void Refresh(IActivitySubMapExploreItemData data, bool isSelected, int gridIndex)
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		string rewardDesc = ItemData.RewardDesc;
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(rewardDesc, rewardDesc);
		GetText(3).SetText(multiTextByKey, true);
		RewardItem.Apply(new PropSmallItemGrid
		{
			Data = ItemData,
			ItemConfigId = ItemData.RewardItemId,
			BottomText = (ItemData.RewardItemCount?.ToString() ?? string.Empty),
			IsReceivedVisible = ItemData.IsComplete,
			IsReceivableVisible = ItemData.IsCanGet
		});
		((UUIItem)GetTexture(2)).SetUIActive(ItemData.IsCanGet);
		GetItem(4).SetUIActive(ItemData.IsCanGet);
		EToggleState val = (EToggleState)(ItemData.IsComplete ? 2 : 0);
		UUIExtendToggle itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.SetToggleStateForce(val, false, false, false);
		}
	}

	private void OnClickReward(MediumItemGridExtendCallback _)
	{
		if (ItemData.IsCanGet)
		{
			OnGetReward((EToggleState)0);
			return;
		}
		int rewardItemId = ItemData.RewardItemId;
		ItemController.Instance.OpenItemTipsByItemId(rewardItemId);
	}

	private void OnGetReward(EToggleState _)
	{
		if (!ItemData.IsComplete)
		{
			UUIExtendToggle itemToggle = GetItemToggle();
			if (itemToggle != null)
			{
				itemToggle.SetToggleStateForce((EToggleState)1, false, false, false);
			}
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
			if (ItemData.IsCanGet)
			{
				GetRewardCallBack?.Invoke(ItemData);
			}
		}
	}

	private UUIExtendToggle GetItemToggle()
	{
		return GetExtendToggle(0);
	}

	public override void OnSelected(bool fireEvent)
	{
		UUIExtendToggle itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		UUIExtendToggle itemToggle = GetItemToggle();
		if (itemToggle != null)
		{
			itemToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}
}
