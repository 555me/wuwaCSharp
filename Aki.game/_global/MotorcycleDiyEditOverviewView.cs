using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleDiyEditOverviewView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EMotorDiyOverviewComponent
	{
		public const int CaptionItem = 0;

		public const int TabScrollView = 1;

		public const int TabContent = 2;

		public const int TabItem = 3;

		public const int OverviewScrollView = 4;

		public const int OverviewItem = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiyEditOverviewView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyEditOverviewView motorcycleDiyEditOverviewView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					IMotorcycleDiyEditOverviewOpenParam motorcycleDiyEditOverviewOpenParam = motorcycleDiyEditOverviewView.OpenParam as IMotorcycleDiyEditOverviewOpenParam;
					motorcycleDiyEditOverviewView.CurrentSelectPart = motorcycleDiyEditOverviewOpenParam.PartId;
					motorcycleDiyEditOverviewView.LocalPresetData = motorcycleDiyEditOverviewOpenParam.LocalPresetData;
					motorcycleDiyEditOverviewView.OnEditPresetChanged = motorcycleDiyEditOverviewOpenParam.OnEditPresetChanged;
					for (int i = 0; i < MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART.Length; i++)
					{
						int partId = MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART[i];
						MotorcycleDiyPartTabItemData item = new MotorcycleDiyPartTabItemData
						{
							OutlookType = EOutlookType.Sticker,
							PartId = partId,
							IsShowLine = (i != MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART.Length - 1)
						};
						motorcycleDiyEditOverviewView.PartTabItemDataList.Add(item);
					}
					motorcycleDiyEditOverviewView.CaptionItem = new PopupCaptionItem(motorcycleDiyEditOverviewView.GetItem(0));
					motorcycleDiyEditOverviewView.CaptionItem.SetHelpBtnActive(state: false);
					motorcycleDiyEditOverviewView.CaptionItem.SetCloseCallBack(motorcycleDiyEditOverviewView.OnBackButtonClick);
					motorcycleDiyEditOverviewView.PartTabComponent = new TabComponent<MotorcycleDiyPartTabItem>(((ULGUIBehaviour)motorcycleDiyEditOverviewView.GetHorizontalLayout(2)).RootUIComp.Get(), motorcycleDiyEditOverviewView.InitPartTabItem, motorcycleDiyEditOverviewView.ToggleCallBack, null);
					UUILoopScrollViewComponent? loopScrollViewComponent = motorcycleDiyEditOverviewView.GetLoopScrollViewComponent(4);
					AActor owner = ((UActorComponent)motorcycleDiyEditOverviewView.GetItem(5)).GetOwner();
					motorcycleDiyEditOverviewView.OverviewScrollView = new LoopScrollView<MotorcycleDiyEditStickerDecoItem, MotorcycleDiyEditStickerDecoItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), motorcycleDiyEditOverviewView.CreateOverviewItem, isAsync: true);
					UniTask val = motorcycleDiyEditOverviewView.PartTabComponent.RefreshTabItemAsync(new List<CommonTabItemData>(motorcycleDiyEditOverviewView.PartTabItemDataList));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
				motorcycleDiyEditOverviewView.RefreshStickerEditRedDots();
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

	private PopupCaptionItem? CaptionItem;

	private TabComponent<MotorcycleDiyPartTabItem>? PartTabComponent;

	private LoopScrollView<MotorcycleDiyEditStickerDecoItem, MotorcycleDiyEditStickerDecoItemData>? OverviewScrollView;

	private readonly List<MotorcycleDiyPartTabItemData> PartTabItemDataList = new List<MotorcycleDiyPartTabItemData>();

	private List<MotorcycleDiyEditStickerDecoItemData> CachedDataList = new List<MotorcycleDiyEditStickerDecoItemData>();

	private UUIExtendToggle? CurrentSelectToggle;

	private int CurrentSelectPart;

	private MotorcycleDiyPresetData? LocalPresetData;

	private Action<EOutlookType, bool>? OnEditPresetChanged;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		int index = CurrentSelectPart - 1;
		PartTabComponent?.SelectToggleByIndex(index);
	}

	private MotorcycleDiyPartTabItem InitPartTabItem(UUIItem? uiItem, int? index)
	{
		return new MotorcycleDiyPartTabItem();
	}

	private void ToggleCallBack(int index)
	{
		MotorcycleDiyPartTabItemData motorcycleDiyPartTabItemData = PartTabItemDataList[index];
		CurrentSelectPart = motorcycleDiyPartTabItemData.PartId;
		RefreshScrollViewByData(motorcycleDiyPartTabItemData.PartId, isNeedRefresh: true);
	}

	private MotorcycleDiyEditStickerDecoItem CreateOverviewItem()
	{
		return new MotorcycleDiyEditStickerDecoItem
		{
			OnClickToggleBack = OnClickOverView
		};
	}

	private List<MotorcycleDiyEditStickerDecoItemData> GetItemDataList(int partId)
	{
		return GetStickerItemDataList(partId);
	}

	private List<MotorcycleDiyEditStickerDecoItemData> GetStickerItemDataList(int partId)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		List<MotorcycleDiyEditStickerDecoItemData> list = new List<MotorcycleDiyEditStickerDecoItemData>
		{
			new MotorcycleDiyEditStickerDecoItemData
			{
				Part = partId,
				ItemId = 0,
				IsSticker = true
			}
		};
		foreach (int item in MotorcycleDiyModel.Instance.GetCanUseStickerIdsInRegion())
		{
			Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(item);
			if (!motorStickerConfig.HasValue)
			{
				continue;
			}
			MotorSticker value = motorStickerConfig.Value;
			if (value.PartId == partId)
			{
				EOutLookState stickerState = MotorcycleDiyModel.Instance.GetStickerState(item);
				bool flag = MotorcycleDiyModel.Instance.HasSticker(item);
				if ((stickerState != EOutLookState.IsHide) & flag)
				{
					MotorcycleDiyEditStickerDecoItemData motorcycleDiyEditStickerDecoItemData = new MotorcycleDiyEditStickerDecoItemData
					{
						Part = partId,
						ItemId = item
					};
					value = motorStickerConfig.Value;
					motorcycleDiyEditStickerDecoItemData.QualityId = value.QualityId;
					value = motorStickerConfig.Value;
					motorcycleDiyEditStickerDecoItemData.SortIndex = value.SortIndex;
					motorcycleDiyEditStickerDecoItemData.IsSticker = true;
					list.Add(motorcycleDiyEditStickerDecoItemData);
				}
			}
		}
		return list;
	}

	private int SortItemFunc(MotorcycleDiyEditStickerDecoItemData dataA, MotorcycleDiyEditStickerDecoItemData dataB)
	{
		EOutLookState stickerState = MotorcycleDiyModel.Instance.GetStickerState(dataA.ItemId);
		EOutLookState stickerState2 = MotorcycleDiyModel.Instance.GetStickerState(dataB.ItemId);
		if (stickerState != stickerState2)
		{
			return stickerState - stickerState2;
		}
		if (dataA.QualityId != dataB.QualityId)
		{
			return dataB.QualityId - dataA.QualityId;
		}
		return dataB.SortIndex - dataA.SortIndex;
	}

	private void RefreshScrollViewByData(int partId, bool isNeedRefresh)
	{
		if (OverviewScrollView == null)
		{
			return;
		}
		if (isNeedRefresh)
		{
			List<MotorcycleDiyEditStickerDecoItemData> dataList = GetItemDataList(partId);
			dataList.Sort(SortItemFunc);
			CachedDataList = dataList;
			OverviewScrollView.RefreshByData(dataList, keepContentPosition: true, () =>
			{
				AutoSelectGridByDataList(partId, dataList);
			});
		}
		else
		{
			OverviewScrollView.RefreshByData(CachedDataList, keepContentPosition: true);
		}
	}

	private void AutoSelectGridByDataList(int partId, List<MotorcycleDiyEditStickerDecoItemData> dataList)
	{
		if (OverviewScrollView != null)
		{
			int gridIndex = 0;
			int selectItemId = 0;
			int selectedStickerId = MotorcycleDiyModel.Instance.GetSelectedStickerId(partId);
			if (selectedStickerId != 0)
			{
				selectItemId = selectedStickerId;
			}
			MotorcycleDiyEditStickerDecoItemData motorcycleDiyEditStickerDecoItemData = dataList.Find((MotorcycleDiyEditStickerDecoItemData data) => data.ItemId == selectItemId);
			if (motorcycleDiyEditStickerDecoItemData != null)
			{
				gridIndex = dataList.IndexOf(motorcycleDiyEditStickerDecoItemData);
			}
			if (!OverviewScrollView.IsGridDisplaying(gridIndex))
			{
				OverviewScrollView.ScrollToGridIndex(gridIndex, playGridAnim: false);
			}
			OverviewScrollView.DeselectCurrentGridProxy();
			OverviewScrollView.SelectGridProxy(gridIndex);
		}
	}

	private void RefreshStickerEditRedDots()
	{
		MotorcycleDiyPresetData localPresetData = LocalPresetData;
		MotorcycleDiyModel instance = MotorcycleDiyModel.Instance;
		Dictionary<int, MotorcycleDiyPartTabItem> tabItemMap = PartTabComponent.GetTabItemMap();
		bool arg = false;
		foreach (KeyValuePair<int, MotorcycleDiyPartTabItem> item in tabItemMap)
		{
			int key = item.Key;
			MotorcycleDiyPartTabItem value = item.Value;
			int partId = PartTabItemDataList[key].PartId;
			if (localPresetData == null)
			{
				value.SetPresetRedDotVisible(isVisible: false);
				continue;
			}
			int num = Array.IndexOf(MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART, partId);
			int num2 = ((num >= 0 && num < localPresetData.StickerIds.Length) ? localPresetData.StickerIds[num] : 0);
			bool flag = instance.GetSelectedStickerId(partId) != num2;
			value.SetPresetRedDotVisible(flag);
			if (flag)
			{
				arg = true;
			}
		}
		OnEditPresetChanged?.Invoke(EOutlookType.Sticker, arg);
	}

	private void OnClickOverView(int itemId, UUIExtendToggle toggle, UUIItem newItem)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (MotorcycleDiyModel.Instance.GetStickerState(itemId) == EOutLookState.IsBan)
		{
			toggle.SetToggleState((EToggleState)0, false, false, false);
			(string, string)? banTips = MotorcycleDiyModel.Instance.GetBanTips(EOutlookType.Sticker, itemId);
			if (banTips.HasValue)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MotorDIYWarning01", banTips.Value.Item1, banTips.Value.Item2);
			}
			return;
		}
		UUIExtendToggle? currentSelectToggle = CurrentSelectToggle;
		if (currentSelectToggle != null)
		{
			currentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		CurrentSelectToggle.SetToggleState((EToggleState)1, false, false, false);
		MotorcycleDiyModel.Instance.SetSelectStickerInfo(CurrentSelectPart, itemId);
		RefreshStickerEditRedDots();
		RefreshScrollViewByData(CurrentSelectPart, isNeedRefresh: false);
	}

	private void OnBackButtonClick()
	{
		CloseMe();
	}
}
