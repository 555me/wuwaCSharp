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

public class MotorcycleDiyOverviewView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiyOverviewView _003C_003E4__this;

		private ERedDotName _003CbindRedDotName_003E5__2;

		private ERedDotName _003CbindPreviewRedDotName_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyOverviewView motorcycleDiyOverviewView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<object> obj = motorcycleDiyOverviewView.OpenParam as List<object>;
					EOutlookType eOutlookType = (EOutlookType)(int)obj[0];
					int currentSelectPart = (int)obj[1];
					motorcycleDiyOverviewView.CurrentOutlookType = eOutlookType;
					motorcycleDiyOverviewView.CurrentSelectPart = currentSelectPart;
					int[] array = new int[0];
					_003CbindRedDotName_003E5__2 = ERedDotName.MotorcycleDiyStickerPartTab;
					_003CbindPreviewRedDotName_003E5__3 = ERedDotName.MotorcycleDiyStickerPrePartTab;
					switch (eOutlookType)
					{
					case EOutlookType.Sticker:
						array = MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART;
						_003CbindRedDotName_003E5__2 = ERedDotName.MotorcycleDiyStickerPartTab;
						_003CbindPreviewRedDotName_003E5__3 = ERedDotName.MotorcycleDiyStickerPrePartTab;
						break;
					case EOutlookType.Decoration:
						array = MotorcycleDiyDefine.MOTORCYCLE_DIY_DECORATION_PART;
						_003CbindRedDotName_003E5__2 = ERedDotName.MotorcycleDiyDecorationPartTab;
						_003CbindPreviewRedDotName_003E5__3 = ERedDotName.MotorcycleDiyDecorationPrePartTab;
						break;
					}
					for (int i = 0; i < array.Length; i++)
					{
						int partId = array[i];
						MotorcycleDiyPartTabItemData item = new MotorcycleDiyPartTabItemData
						{
							OutlookType = eOutlookType,
							PartId = partId,
							IsShowLine = (i != array.Length - 1)
						};
						motorcycleDiyOverviewView.PartTabItemDataList.Add(item);
					}
					motorcycleDiyOverviewView.CaptionItem = new PopupCaptionItem(motorcycleDiyOverviewView.GetItem(0));
					motorcycleDiyOverviewView.CaptionItem.SetHelpBtnActive(state: false);
					motorcycleDiyOverviewView.CaptionItem.SetCloseCallBack(motorcycleDiyOverviewView.OnBackButtonClick);
					motorcycleDiyOverviewView.PartTabComponent = new TabComponent<MotorcycleDiyPartTabItem>(((ULGUIBehaviour)motorcycleDiyOverviewView.GetHorizontalLayout(2)).RootUIComp.Get(), motorcycleDiyOverviewView.InitPartTabItem, motorcycleDiyOverviewView.ToggleCallBack, null);
					UUILoopScrollViewComponent? loopScrollViewComponent = motorcycleDiyOverviewView.GetLoopScrollViewComponent(4);
					AActor owner = ((UActorComponent)motorcycleDiyOverviewView.GetItem(5)).GetOwner();
					motorcycleDiyOverviewView.OverviewScrollView = new LoopScrollView<MotorcycleDiyStickerDecoItem, MotorcycleDiyStickerDecoItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), motorcycleDiyOverviewView.CreateOverviewItem, isAsync: true);
					UniTask val = motorcycleDiyOverviewView.PartTabComponent.RefreshTabItemAsync(new List<CommonTabItemData>(motorcycleDiyOverviewView.PartTabItemDataList));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				Dictionary<int, MotorcycleDiyPartTabItem>.Enumerator enumerator = motorcycleDiyOverviewView.PartTabComponent.GetTabItemMap().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<int, MotorcycleDiyPartTabItem> current = enumerator.Current;
						int key = current.Key;
						MotorcycleDiyPartTabItem value = current.Value;
						value.BindRedDot(_003CbindRedDotName_003E5__2, motorcycleDiyOverviewView.PartTabItemDataList[key].PartId);
						value.BindPreviewRedDot(_003CbindPreviewRedDotName_003E5__3, motorcycleDiyOverviewView.PartTabItemDataList[key].PartId);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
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

	private PopupCaptionItem? CaptionItem;

	private TabComponent<MotorcycleDiyPartTabItem>? PartTabComponent;

	private LoopScrollView<MotorcycleDiyStickerDecoItem, MotorcycleDiyStickerDecoItemData>? OverviewScrollView;

	private readonly List<MotorcycleDiyPartTabItemData> PartTabItemDataList = new List<MotorcycleDiyPartTabItemData>();

	private List<MotorcycleDiyStickerDecoItemData> CachedDataList = new List<MotorcycleDiyStickerDecoItemData>();

	private UUIExtendToggle? CurrentSelectToggle;

	private int CurrentSelectPart;

	private EOutlookType CurrentOutlookType;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(2, typeof(UUIHorizontalLayout)),
			(4, typeof(UUILoopScrollViewComponent)),
			(5, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		int index = CurrentSelectPart - 1;
		PartTabComponent.SelectToggleByIndex(index);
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

	private MotorcycleDiyStickerDecoItem CreateOverviewItem()
	{
		return new MotorcycleDiyStickerDecoItem
		{
			OnClickToggleBack = OnClickOverView
		};
	}

	private List<MotorcycleDiyStickerDecoItemData> GetItemDataList(int partId)
	{
		if (CurrentOutlookType == EOutlookType.Sticker)
		{
			return GetStickerItemDataList(partId);
		}
		if (CurrentOutlookType == EOutlookType.Decoration)
		{
			return GetDecorationItemDataList(partId);
		}
		return new List<MotorcycleDiyStickerDecoItemData>();
	}

	private List<MotorcycleDiyStickerDecoItemData> GetStickerItemDataList(int partId)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		List<MotorcycleDiyStickerDecoItemData> list = new List<MotorcycleDiyStickerDecoItemData>();
		MotorcycleDiyStickerDecoItemData motorcycleDiyStickerDecoItemData = new MotorcycleDiyStickerDecoItemData();
		motorcycleDiyStickerDecoItemData.Part = partId;
		motorcycleDiyStickerDecoItemData.ItemId = 0;
		motorcycleDiyStickerDecoItemData.IsSticker = true;
		list.Add(motorcycleDiyStickerDecoItemData);
		int? num = MotorcycleDiyModel.Instance.GetEquippedStickerId(partId);
		MotorSticker value;
		if (num.HasValue && num.Value > 0)
		{
			Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(num.Value);
			MotorcycleDiyStickerDecoItemData motorcycleDiyStickerDecoItemData2 = new MotorcycleDiyStickerDecoItemData();
			motorcycleDiyStickerDecoItemData2.Part = partId;
			motorcycleDiyStickerDecoItemData2.ItemId = num.Value;
			int qualityId;
			if (!motorStickerConfig.HasValue)
			{
				qualityId = 0;
			}
			else
			{
				value = motorStickerConfig.Value;
				qualityId = value.QualityId;
			}
			motorcycleDiyStickerDecoItemData2.QualityId = qualityId;
			int sortIndex;
			if (!motorStickerConfig.HasValue)
			{
				sortIndex = 0;
			}
			else
			{
				value = motorStickerConfig.Value;
				sortIndex = value.SortIndex;
			}
			motorcycleDiyStickerDecoItemData2.SortIndex = sortIndex;
			motorcycleDiyStickerDecoItemData2.IsSticker = true;
			list.Add(motorcycleDiyStickerDecoItemData2);
		}
		foreach (int item in MotorcycleDiyModel.Instance.GetCanUseStickerIdsInRegion())
		{
			Nullable motorStickerConfig2 = MotorDiyConfig.Instance.GetMotorStickerConfig(item);
			if (!motorStickerConfig2.HasValue)
			{
				continue;
			}
			value = motorStickerConfig2.Value;
			if (value.PartId == partId)
			{
				EOutLookState stickerState = MotorcycleDiyModel.Instance.GetStickerState(item);
				if (stickerState != EOutLookState.IsHide && stickerState != EOutLookState.IsEquipped)
				{
					MotorcycleDiyStickerDecoItemData motorcycleDiyStickerDecoItemData3 = new MotorcycleDiyStickerDecoItemData();
					motorcycleDiyStickerDecoItemData3.Part = partId;
					motorcycleDiyStickerDecoItemData3.ItemId = item;
					value = motorStickerConfig2.Value;
					motorcycleDiyStickerDecoItemData3.QualityId = value.QualityId;
					value = motorStickerConfig2.Value;
					motorcycleDiyStickerDecoItemData3.SortIndex = value.SortIndex;
					motorcycleDiyStickerDecoItemData3.IsSticker = true;
					list.Add(motorcycleDiyStickerDecoItemData3);
				}
			}
		}
		return list;
	}

	private List<MotorcycleDiyStickerDecoItemData> GetDecorationItemDataList(int partId)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		List<MotorcycleDiyStickerDecoItemData> list = new List<MotorcycleDiyStickerDecoItemData>();
		MotorcycleDiyStickerDecoItemData motorcycleDiyStickerDecoItemData = new MotorcycleDiyStickerDecoItemData();
		motorcycleDiyStickerDecoItemData.Part = partId;
		motorcycleDiyStickerDecoItemData.ItemId = 0;
		motorcycleDiyStickerDecoItemData.IsSticker = false;
		list.Add(motorcycleDiyStickerDecoItemData);
		int? num = MotorcycleDiyModel.Instance.GetEquippedDecorationId(partId);
		MotorDecorations value;
		if (num.HasValue && num.Value > 0)
		{
			Nullable motorDecorationConfig = MotorDiyConfig.Instance.GetMotorDecorationConfig(num.Value);
			MotorcycleDiyStickerDecoItemData motorcycleDiyStickerDecoItemData2 = new MotorcycleDiyStickerDecoItemData();
			motorcycleDiyStickerDecoItemData2.Part = partId;
			motorcycleDiyStickerDecoItemData2.ItemId = num.Value;
			int qualityId;
			if (!motorDecorationConfig.HasValue)
			{
				qualityId = 0;
			}
			else
			{
				value = motorDecorationConfig.Value;
				qualityId = value.QualityId;
			}
			motorcycleDiyStickerDecoItemData2.QualityId = qualityId;
			int sortIndex;
			if (!motorDecorationConfig.HasValue)
			{
				sortIndex = 0;
			}
			else
			{
				value = motorDecorationConfig.Value;
				sortIndex = value.SortIndex;
			}
			motorcycleDiyStickerDecoItemData2.SortIndex = sortIndex;
			motorcycleDiyStickerDecoItemData2.IsSticker = false;
			list.Add(motorcycleDiyStickerDecoItemData2);
		}
		foreach (int item in MotorcycleDiyModel.Instance.GetCanUseDecorationsIdsInRegion())
		{
			Nullable motorDecorationConfig2 = MotorDiyConfig.Instance.GetMotorDecorationConfig(item);
			if (!motorDecorationConfig2.HasValue)
			{
				continue;
			}
			value = motorDecorationConfig2.Value;
			if (value.PartId == partId)
			{
				EOutLookState decorationState = MotorcycleDiyModel.Instance.GetDecorationState(item);
				if (decorationState != EOutLookState.IsHide && decorationState != EOutLookState.IsEquipped)
				{
					MotorcycleDiyStickerDecoItemData motorcycleDiyStickerDecoItemData3 = new MotorcycleDiyStickerDecoItemData();
					motorcycleDiyStickerDecoItemData3.Part = partId;
					motorcycleDiyStickerDecoItemData3.ItemId = item;
					value = motorDecorationConfig2.Value;
					motorcycleDiyStickerDecoItemData3.QualityId = value.QualityId;
					value = motorDecorationConfig2.Value;
					motorcycleDiyStickerDecoItemData3.SortIndex = value.SortIndex;
					motorcycleDiyStickerDecoItemData3.IsSticker = false;
					list.Add(motorcycleDiyStickerDecoItemData3);
				}
			}
		}
		return list;
	}

	private int SortItemFunc(MotorcycleDiyStickerDecoItemData dataA, MotorcycleDiyStickerDecoItemData dataB)
	{
		EOutLookState itemState = MotorcycleDiyModel.Instance.GetItemState(CurrentOutlookType, dataA.ItemId);
		EOutLookState itemState2 = MotorcycleDiyModel.Instance.GetItemState(CurrentOutlookType, dataB.ItemId);
		if (itemState != itemState2)
		{
			return itemState - itemState2;
		}
		int num = (MotorcycleDiyModel.Instance.CheckRedDotInViewOpenCache(dataA.ItemId) ? 1 : 0);
		int num2 = (MotorcycleDiyModel.Instance.CheckRedDotInViewOpenCache(dataB.ItemId) ? 1 : 0);
		if (num != num2)
		{
			return num2 - num;
		}
		int qualityId = dataA.QualityId;
		int qualityId2 = dataB.QualityId;
		if (qualityId != qualityId2)
		{
			return qualityId2 - qualityId;
		}
		int sortIndex = dataA.SortIndex;
		return dataB.SortIndex - sortIndex;
	}

	private void RefreshScrollViewByData(int partId, bool isNeedRefresh)
	{
		if (isNeedRefresh)
		{
			MotorcycleDiyModel.Instance.CollectRedDotOnViewOpen(CurrentOutlookType, partId);
			List<MotorcycleDiyStickerDecoItemData> dataList = GetItemDataList(partId);
			dataList.Sort(SortItemFunc);
			OverviewScrollView.RefreshByData(dataList, keepContentPosition: true, () =>
			{
				AutoSelectGridByDataList(partId, dataList);
			});
			CachedDataList = dataList;
		}
		else
		{
			OverviewScrollView.RefreshByData(CachedDataList, keepContentPosition: true);
		}
	}

	private void AutoSelectGridByDataList(int partId, List<MotorcycleDiyStickerDecoItemData> dataList)
	{
		int gridIndex = 0;
		int selectItemId = 0;
		int selectedItemId = MotorcycleDiyModel.Instance.GetSelectedItemId(CurrentOutlookType, partId);
		if (selectedItemId != 0)
		{
			selectItemId = selectedItemId;
		}
		else
		{
			selectItemId = MotorcycleDiyModel.Instance.GetEquippedItemId(CurrentOutlookType, partId);
		}
		int num = ListExtensions.IndexOf<MotorcycleDiyStickerDecoItemData>((IReadOnlyList<MotorcycleDiyStickerDecoItemData>)dataList, (Func<MotorcycleDiyStickerDecoItemData, bool>)((MotorcycleDiyStickerDecoItemData data) => data.ItemId == selectItemId));
		if (num >= 0)
		{
			gridIndex = num;
		}
		if (!OverviewScrollView.IsGridDisplaying(gridIndex))
		{
			OverviewScrollView.ScrollToGridIndex(gridIndex, playGridAnim: false);
		}
		OverviewScrollView.DeselectCurrentGridProxy();
		OverviewScrollView.SelectGridProxy(gridIndex);
	}

	private void OnClickOverView(int itemId, UUIExtendToggle toggle, UUIItem newItem)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		EOutLookState itemState = MotorcycleDiyModel.Instance.GetItemState(CurrentOutlookType, itemId);
		if (itemState == EOutLookState.IsBan)
		{
			toggle.SetToggleState((EToggleState)0, false, false, false);
			(string, string)? banTips = MotorcycleDiyModel.Instance.GetBanTips(CurrentOutlookType, itemId);
			if (banTips.HasValue)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MotorDIYWarning01", banTips.Value.Item1, banTips.Value.Item2);
			}
			return;
		}
		if (CurrentSelectToggle != null)
		{
			CurrentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		CurrentSelectToggle.SetToggleState((EToggleState)1, false, false, false);
		bool flag = false;
		bool flag2 = false;
		if (CurrentOutlookType == EOutlookType.Sticker)
		{
			MotorcycleDiyModel.Instance.SetSelectStickerInfo(CurrentSelectPart, itemId);
			flag = MotorcycleDiyModel.Instance.IsEquipDefaultSticker(CurrentSelectPart);
			flag2 = itemId == 0 && !flag;
			if ((itemState == EOutLookState.CanEquipped) | flag2)
			{
				List<int> selectedStickerIdList = MotorcycleDiyModel.Instance.GetSelectedStickerIdList(checkHasSticker: true);
				MotorcycleDiyController.Instance.EquipMotorStickerRequest(selectedStickerIdList, () =>
				{
					RefreshScrollViewByData(CurrentSelectPart, isNeedRefresh: false);
				});
			}
			else
			{
				RefreshScrollViewByData(CurrentSelectPart, isNeedRefresh: false);
			}
		}
		else
		{
			if (CurrentOutlookType != EOutlookType.Decoration)
			{
				return;
			}
			MotorcycleDiyModel.Instance.SetSelectDecorationInfo(CurrentSelectPart, itemId);
			flag = MotorcycleDiyModel.Instance.IsEquipDefaultDecoration(CurrentSelectPart);
			flag2 = itemId == 0 && !flag;
			if ((itemState == EOutLookState.CanEquipped) | flag2)
			{
				List<int> selectedDecorationIdList = MotorcycleDiyModel.Instance.GetSelectedDecorationIdList(checkHasDecoration: true);
				MotorcycleDiyController.Instance.EquipMotorDecorationRequest(selectedDecorationIdList, () =>
				{
					RefreshScrollViewByData(CurrentSelectPart, isNeedRefresh: false);
				});
			}
			else
			{
				RefreshScrollViewByData(CurrentSelectPart, isNeedRefresh: false);
			}
		}
	}

	private void OnBackButtonClick()
	{
		CloseMe();
	}
}
