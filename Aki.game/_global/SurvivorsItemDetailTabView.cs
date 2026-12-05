using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsItemDetailTabView : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsItemDetailTabView _003C_003E4__this;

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
			SurvivorsItemDetailTabView survivorsItemDetailTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsItemDetailTabView.CardItem = new SurvivorsRogueCardBase();
					UniTask val = survivorsItemDetailTabView.CardItem.CreateThenShowByActorAsync(((UActorComponent)survivorsItemDetailTabView.GetItem(0)).GetOwner());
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
				UUILoopScrollViewComponent? loopScrollViewComponent = survivorsItemDetailTabView.GetLoopScrollViewComponent(1);
				AActor owner = ((UActorComponent)survivorsItemDetailTabView.GetItem(2)).GetOwner();
				survivorsItemDetailTabView.LoopScroll = new LoopScrollView<SurvivorsItemGrid, SurvivorsItemGainData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), survivorsItemDetailTabView.CreateItemProxy);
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

	private SurvivorsRogueCardBase? CardItem;

	private LoopScrollView<SurvivorsItemGrid, SurvivorsItemGainData>? LoopScroll;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture))
		};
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

	private SurvivorsItemGrid CreateItemProxy()
	{
		SurvivorsItemGrid survivorsItemGrid = new SurvivorsItemGrid();
		survivorsItemGrid.SetClickCallback(OnSelectItem);
		survivorsItemGrid.SetCanExecuteChange(CanExecuteChange);
		return survivorsItemGrid;
	}

	protected override void OnStart()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		List<SurvivorsItemGainData> itemGainList = SurvivorsRogueModel.Instance.GainData.GetItemGainList();
		if (itemGainList.Count == 0)
		{
			RefreshEmptyState(isEmpty: true);
		}
		else
		{
			RefreshEmptyState(isEmpty: false);
			LoopScrollView<SurvivorsItemGrid, SurvivorsItemGainData>? loopScroll = LoopScroll;
			if (loopScroll != null)
			{
				UniTaskExtensions.ContinueWith(loopScroll.RefreshByDataAsync(itemGainList), (Action)(() =>
				{
					LoopScroll?.ScrollToGridIndex(0);
					LoopScroll.UnsafeGetGridProxy(0)?.SetToggleStateForce(isSelected: true, bFire: true, bJumpToLastFrame: true);
				}));
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "SurvivorsPropAttribute_PropNum", new _003C_003Ez__ReadOnlySingleElementList<object>(itemGainList.Count));
	}

	private void RefreshEmptyState(bool isEmpty)
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(!isEmpty);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(isEmpty);
		}
		UUITexture? texture = GetTexture(6);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!isEmpty);
		}
	}

	private void OnSelectItem(int index, int itemId)
	{
		RefreshItemCard(itemId);
		LoopScroll?.SelectGridProxy(index);
	}

	private bool CanExecuteChange(int index)
	{
		LoopScrollView<SurvivorsItemGrid, SurvivorsItemGainData>? loopScroll = LoopScroll;
		if (loopScroll == null)
		{
			return true;
		}
		return loopScroll.GetSelectedGridIndex() != index;
	}

	private void RefreshItemCard(int? itemId)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (!itemId.HasValue)
		{
			CardItem?.SetUiActive(visibility: false);
			return;
		}
		CardItem?.SetUiActive(visibility: true);
		SurvivorsRogueItemCard data = SurvivorsRogueCardDataFactory.CreateGeneralItem(itemId.Value);
		CardItem?.Apply(data);
	}
}
