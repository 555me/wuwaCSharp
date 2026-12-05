using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;

public class ComposePopupView : UiViewBase
{
	public class EComp
	{
		public const int TxtTitle = 0;

		public const int TxtTips = 1;

		public const int ItemScroll = 2;

		public const int Content = 3;

		public const int SynthesisItem = 4;

		public const int TogConsent = 5;

		public const int TxtConsent = 6;

		public const int BtnConfirmL = 7;

		public const int BtnConfirmR = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComposePopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComposePopupView composePopupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask> { ComposeController.Instance.SendSynthesisInfoRequestAsync() };
					composePopupView.CancelButton = new ButtonItem();
					list.Add(composePopupView.CancelButton.CreateThenShowByActorAsync(((UActorComponent)composePopupView.GetItem(7)).GetOwner()));
					composePopupView.ConfirmButton = new ButtonItem();
					list.Add(composePopupView.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)composePopupView.GetItem(8)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSynthesisItemBatchRequestAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComposePopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComposePopupView CS_0024_003C_003E8__locals4 = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = ComposeController.Instance.SendSynthesisItemRequestBatchNew(CS_0024_003C_003E8__locals4.CachedGridDataList, () =>
						{
							CS_0024_003C_003E8__locals4.IgnoreEvent = true;
							CS_0024_003C_003E8__locals4.ClickConfirm?.Invoke();
						});
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSynthesisItemBatchRequestAsync_003Ed__28>(ref val2, ref this);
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
				finally
				{
					if (num < 0)
					{
						CS_0024_003C_003E8__locals4.CloseMe();
					}
				}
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

	private GenericScrollViewNew<ComposePopupGridItem, IComposePopupGridItemData>? ItemScrollView;

	private ButtonItem? CancelButton;

	private ButtonItem? ConfirmButton;

	private List<ISelectedData>? CachedSelectedItemList;

	private List<IComposePopupGridItemData>? CachedGridDataList;

	private bool CachedUseGift;

	private Action? ClickConfirm;

	private Action? BeforeCompose;

	private EUiViewName? CachedBelongView;

	private bool IgnoreEvent;

	public ComposePopupView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		CachedUseGift = (int)state == 1;
		RefreshView();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ItemScrollView = new GenericScrollViewNew<ComposePopupGridItem, IComposePopupGridItemData>(GetScrollViewWithScrollbar(2), InitRewardItem);
		CancelButton?.SetFunction(OnClickCancel);
		ConfirmButton?.SetFunction(OnClickConfirm);
		if (OpenParam is IComposePopupViewData composePopupViewData)
		{
			List<ISelectedData> selectedDataList = ComposePopupModel.Instance.MergeDuplicateSelectedData(composePopupViewData.SelectedItemList);
			CachedSelectedItemList = SortSelectedDataList(selectedDataList);
			ClickConfirm = composePopupViewData.ClickConfirm;
			BeforeCompose = composePopupViewData.BeforeCompose;
			CachedBelongView = composePopupViewData.BelongView;
			(EDefaultCheckResult, List<IComposePopupGridItemData>) tuple = CheckDefaultComposeResult(CachedSelectedItemList);
			CachedUseGift = tuple.Item1 != EDefaultCheckResult.OnlyMaterial;
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.ShowTextNew((tuple.Item1 == EDefaultCheckResult.OnlyMaterial) ? "AutoSynthesis_MaterialEnough_Title" : "AutoSynthesis_MaterialMissing_Title");
			}
			GetExtendToggle(5).SetToggleStateForce((EToggleState)(CachedUseGift ? 1 : 0), false, false, false);
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	protected override void OnAfterHide()
	{
		List<ComposePopupGridItem> list = ItemScrollView?.GetScrollItemList();
		if (list == null)
		{
			return;
		}
		foreach (ComposePopupGridItem item in list)
		{
			item.StopNiagara();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnItemCountChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnItemCountChanged));
	}

	private void OnItemCountChanged(int i, int i1)
	{
		if (!IgnoreEvent)
		{
			RefreshView();
		}
	}

	private void RefreshView()
	{
		foreach (ISelectedData cachedSelectedItem in CachedSelectedItemList)
		{
			cachedSelectedItem.SelectedCount = InventoryModel.Instance.GetItemCountByConfigId(cachedSelectedItem.ItemId);
		}
		(EComposeCheckResult, List<IComposePopupGridItemData>) tuple = ComposePopupModel.Instance.CheckComposeResult(CachedSelectedItemList, CachedUseGift);
		RefreshScrollView(tuple.Item2);
		RefreshConfirmButton(tuple.Item1 == EComposeCheckResult.CanComposeAll);
		RefreshGiftToggleVisible();
	}

	private void RefreshScrollView(List<IComposePopupGridItemData> gridDataList)
	{
		List<IComposePopupGridItemData> data = (CachedGridDataList = SortGridDataList(gridDataList));
		ItemScrollView?.RefreshByData(data);
	}

	private void RefreshConfirmButton(bool isEnough)
	{
		ConfirmButton?.SetEnableClick(isEnough);
		ConfirmButton?.SetShowText(isEnough ? "AutoSynthesis_LevelUpBtn_Text" : "AutoSynthesis_MaterialMissingBtn_Text");
	}

	private void RefreshGiftToggleVisible()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(ComposePopupModel.Instance.IsComposeGiftShouldShow(CachedSelectedItemList));
		}
	}

	private ComposePopupGridItem InitRewardItem()
	{
		return new ComposePopupGridItem
		{
			BelongView = CachedBelongView
		};
	}

	private void OnClickConfirm(int _)
	{
		if (CachedGridDataList == null)
		{
			return;
		}
		int num = 0;
		foreach (IComposePopupGridItemData cachedGridData in CachedGridDataList)
		{
			if (cachedGridData.Item.ItemId != 2)
			{
				continue;
			}
			int num2 = cachedGridData.Item.Count - cachedGridData.Item.SelectedCount;
			if (num2 <= 0)
			{
				break;
			}
			int num3 = 0;
			if (cachedGridData.ComposeList != null)
			{
				foreach (ISelectedData compose in cachedGridData.ComposeList)
				{
					int giftInnerCount = ComposePopupModel.Instance.GetGiftInnerCount(compose.ItemId, 2);
					num3 += giftInnerCount * compose.Count;
				}
			}
			num = num3 - num2;
			break;
		}
		if (num > 0)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.AutoSynthesisOverFlowPop);
			confirmBoxDataNew.ItemIdMap = new Dictionary<int, int> { { 2, num } };
			confirmBoxDataNew.FunctionMap[2] = SynthesisItemBatchRequest;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			SynthesisItemBatchRequest();
		}
	}

	private void SynthesisItemBatchRequest()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		ConfirmButton?.SetEnableClick(state: false);
		BeforeCompose?.Invoke();
		UniTaskExtensions.Forget(SynthesisItemBatchRequestAsync());
	}

	[AsyncStateMachine(typeof(_003CSynthesisItemBatchRequestAsync_003Ed__28))]
	private UniTask SynthesisItemBatchRequestAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSynthesisItemBatchRequestAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSynthesisItemBatchRequestAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickCancel(int _)
	{
		CloseMe();
	}

	private (EDefaultCheckResult Result, List<IComposePopupGridItemData> GridDataList) CheckDefaultComposeResult(List<ISelectedData> selectedDataList)
	{
		(EComposeCheckResult, List<IComposePopupGridItemData>) tuple = ComposePopupModel.Instance.CheckComposeResult(selectedDataList, useGift: false);
		if (tuple.Item1 == EComposeCheckResult.CanComposeAll)
		{
			return (Result: EDefaultCheckResult.OnlyMaterial, GridDataList: tuple.Item2);
		}
		(EComposeCheckResult, List<IComposePopupGridItemData>) tuple2 = ComposePopupModel.Instance.CheckComposeResult(selectedDataList, useGift: true);
		if (tuple2.Item1 == EComposeCheckResult.CanComposeAll)
		{
			return (Result: EDefaultCheckResult.MaterialAndGift, GridDataList: tuple2.Item2);
		}
		return (Result: EDefaultCheckResult.CannotComposeAll, GridDataList: tuple2.Item2);
	}

	private List<ISelectedData> SortSelectedDataList(List<ISelectedData> selectedDataList)
	{
		selectedDataList.Sort((ISelectedData a, ISelectedData b) =>
		{
			bool flag = a.SelectedCount - a.Count >= 0;
			bool flag2 = b.SelectedCount - b.Count >= 0;
			if (flag && !flag2)
			{
				return 1;
			}
			return (!flag & flag2) ? (-1) : 0;
		});
		return selectedDataList;
	}

	private List<IComposePopupGridItemData> SortGridDataList(List<IComposePopupGridItemData> gridDataList)
	{
		List<IComposePopupGridItemData> list = new List<IComposePopupGridItemData>();
		List<IComposePopupGridItemData> list2 = new List<IComposePopupGridItemData>();
		foreach (IComposePopupGridItemData gridData in gridDataList)
		{
			if (gridData.State == EGridState.Exchange)
			{
				list.Add(gridData);
			}
			else
			{
				list2.Add(gridData);
			}
		}
		list.Sort((IComposePopupGridItemData a, IComposePopupGridItemData b) =>
		{
			int valueOrDefault = (InventoryConfig.Instance?.GetItemConfigData(a.Item.ItemId)?.QualityId).GetValueOrDefault();
			return (InventoryConfig.Instance?.GetItemConfigData(b.Item.ItemId)?.QualityId).GetValueOrDefault() - valueOrDefault;
		});
		List<IComposePopupGridItemData> list3 = list2;
		int num = list.Count + list3.Count;
		List<IComposePopupGridItemData> list4 = new List<IComposePopupGridItemData>(num);
		CollectionsMarshal.SetCount(list4, num);
		Span<IComposePopupGridItemData> span = CollectionsMarshal.AsSpan(list4);
		int num2 = 0;
		Span<IComposePopupGridItemData> span2 = CollectionsMarshal.AsSpan(list);
		span2.CopyTo(span.Slice(num2, span2.Length));
		num2 += span2.Length;
		Span<IComposePopupGridItemData> span3 = CollectionsMarshal.AsSpan(list3);
		span3.CopyTo(span.Slice(num2, span3.Length));
		num2 += span3.Length;
		return list4;
	}
}
