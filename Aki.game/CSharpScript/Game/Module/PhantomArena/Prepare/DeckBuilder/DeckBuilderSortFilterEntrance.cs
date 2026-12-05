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

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderSortFilterEntrance : UiPanelBase
{
	private static class EComponents
	{
		public const int Toggle = 0;

		public const int Name = 1;

		public const int SortToggle = 2;

		public const int ItemScroll = 3;

		public const int TemplateItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeckBuilderSortFilterEntrance _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeckBuilderSortFilterEntrance deckBuilderSortFilterEntrance = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIExtendToggle? extendToggle = deckBuilderSortFilterEntrance.GetExtendToggle(2);
					deckBuilderSortFilterEntrance.IsAscending = false;
					extendToggle.SetToggleState((EToggleState)0, false, false, false);
					((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(!deckBuilderSortFilterEntrance.IsFilterOrSort);
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = deckBuilderSortFilterEntrance.GetScrollViewWithScrollbar(3);
					Func<DeckBuilderSortFilterItem> gridProxyCreateFunction = deckBuilderSortFilterEntrance.InitItem;
					AActor owner = ((UActorComponent)deckBuilderSortFilterEntrance.GetItem(4)).GetOwner();
					deckBuilderSortFilterEntrance.Scroll = new GenericScrollViewNew<DeckBuilderSortFilterItem, IDeckBuilderSortFilterItemData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					deckBuilderSortFilterEntrance.MaskButton = new DynamicMaskButton();
					deckBuilderSortFilterEntrance.MaskButton.SetButtonFunction(deckBuilderSortFilterEntrance.HideScroll);
					UniTask val = deckBuilderSortFilterEntrance.MaskButton.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private IDeckBuilderSortFilterItemData[]? DataList;

	private GenericScrollViewNew<DeckBuilderSortFilterItem, IDeckBuilderSortFilterItemData>? Scroll;

	private DynamicMaskButton? MaskButton;

	public bool IsFilterOrSort = true;

	private bool IsAscending = true;

	private int SelectedGridIndex = -1;

	public Action<int, bool>? OnResultCallBack;

	public DeckBuilderSortFilterEntrance(bool isFilterOrSort)
	{
		IsFilterOrSort = isFilterOrSort;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIExtendToggle)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action<EToggleState>(HandleSortShow)),
			(2, new Action<EToggleState>(OnSortToggleClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateDataList(IDeckBuilderSortFilterItemData[] dataList)
	{
		DataList = dataList;
		Scroll?.RefreshByData(DataList);
	}

	private void HandleSortShow(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		bool bIsUIActive = ((ULGUIBehaviour)GetScrollViewWithScrollbar(3)).RootUIComp.Get().bIsUIActive;
		ChangeScrollActive(!bIsUIActive);
	}

	public void SelectItemByIndex(int gridIndex, bool bTriggerCallBack)
	{
		if (DataList != null && DataList.Length != 0 && gridIndex >= 0 && gridIndex < DataList.Length && DataList[gridIndex] != null)
		{
			SelectedGridIndex = gridIndex;
			IDeckBuilderSortFilterItemData deckBuilderSortFilterItemData = DataList[gridIndex];
			ChangeScrollActive(value: false);
			Scroll?.SelectGridProxy(gridIndex);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), deckBuilderSortFilterItemData.Name);
			if (bTriggerCallBack)
			{
				OnResultCallBack?.Invoke(deckBuilderSortFilterItemData.ConfigId, IsAscending);
			}
		}
	}

	private void ChangeScrollActive(bool value)
	{
		Scroll.SetActive(value);
		if (value)
		{
			ShowMaskButton();
		}
		else
		{
			HideMaskButton();
		}
	}

	private void ShowMaskButton()
	{
		MaskButton.SetAttachChildItem(RootItem);
		MaskButton.SetActive(visibility: true);
	}

	private void HideMaskButton()
	{
		MaskButton.ResetItemParent();
		MaskButton.SetActive(visibility: false);
	}

	private DeckBuilderSortFilterItem InitItem()
	{
		return new DeckBuilderSortFilterItem
		{
			OnToggleSelect = OnItemClick
		};
	}

	private void OnItemClick(int gridIndex)
	{
		SelectItemByIndex(gridIndex, bTriggerCallBack: true);
	}

	private void OnSortToggleClick(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		bool isAscending = (int)GetExtendToggle(2).GetToggleState() == 1;
		ChangeSortAscending(isAscending, bRefreshToggle: false, bTriggerCallBack: true);
	}

	private void HideScroll()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, true, false, false);
	}

	public void ChangeSortAscending(bool isAscending, bool bRefreshToggle, bool bTriggerCallBack)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		IsAscending = isAscending;
		if (bRefreshToggle)
		{
			GetExtendToggle(2).SetToggleState((EToggleState)(isAscending ? 1 : 0), false, false, false);
		}
		if (bTriggerCallBack && DataList != null && DataList.Length != 0)
		{
			IDeckBuilderSortFilterItemData deckBuilderSortFilterItemData = DataList[SelectedGridIndex];
			if (deckBuilderSortFilterItemData != null)
			{
				OnResultCallBack?.Invoke(deckBuilderSortFilterItemData.ConfigId, IsAscending);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		MaskButton?.Destroy();
	}
}
