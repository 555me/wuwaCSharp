using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleDiyEditStickerTabView : UiTabViewBase, IMotorcycleDiyEditTabViewRegister, IMotorcycleDiyTabViewRegister
{
	private class EMotorStickerTabViewComponent
	{
		public const int TabContent = 0;

		public const int TabItem = 1;

		public const int LoopScrollView = 2;

		public const int SVContent = 3;

		public const int TogMotoDiyStickerOrDecoTabItem = 4;

		public const int RightLayout = 5;

		public const int TxtStickerName = 6;

		public const int LockItem = 7;

		public const int TxtCurEquip = 8;

		public const int BtnJump = 9;

		public const int TipsItem = 10;

		public const int TxtTipsName = 11;

		public const int TitleGetItem = 12;

		public const int TxtJump = 13;

		public const int BtnOverview = 14;

		public const int MenuItem = 15;

		public const int SmallTitleItem = 16;

		public const int NormalPanel = 17;

		public const int EditPresetPanel = 18;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiyEditStickerTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyEditStickerTabView motorcycleDiyEditStickerTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorcycleDiyEditStickerTabView.PartTabComponent = new TabComponent<MotorcycleDiyEditPartTabItem>(((ULGUIBehaviour)motorcycleDiyEditStickerTabView.GetHorizontalLayout(0)).RootUIComp.Get(), motorcycleDiyEditStickerTabView.InitStickerTabItem, motorcycleDiyEditStickerTabView.ToggleCallBack, null);
					UUILoopScrollViewComponent? loopScrollViewComponent = motorcycleDiyEditStickerTabView.GetLoopScrollViewComponent(2);
					AActor owner = ((UActorComponent)motorcycleDiyEditStickerTabView.GetItem(4)).GetOwner();
					motorcycleDiyEditStickerTabView.StickerScrollView = new LoopScrollView<MotorcycleDiyEditStickerDecoItem, MotorcycleDiyEditStickerDecoItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), motorcycleDiyEditStickerTabView.CreateStickerItem, isAsync: true);
					motorcycleDiyEditStickerTabView.EditPresetPanel = new MotorcycleDiyEditPresetPanel();
					for (int i = 0; i < MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART.Length; i++)
					{
						int partId = MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART[i];
						MotorcycleDiyPartTabItemData item = new MotorcycleDiyPartTabItemData
						{
							OutlookType = EOutlookType.Sticker,
							PartId = partId,
							IsShowLine = (i != MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART.Length - 1)
						};
						motorcycleDiyEditStickerTabView.PartTabItemDataList.Add(item);
					}
					UniTask[] array = new UniTask[2];
					MotorcycleDiyEditPresetPanel? editPresetPanel = motorcycleDiyEditStickerTabView.EditPresetPanel;
					AActor owner2 = ((UActorComponent)motorcycleDiyEditStickerTabView.GetItem(18)).GetOwner();
					array[0] = editPresetPanel.CreateThenShowByActorAsync((owner2 is AUIBaseActor) ? owner2 : null);
					array[1] = motorcycleDiyEditStickerTabView.PartTabComponent.RefreshTabItemAsync(new List<CommonTabItemData>(motorcycleDiyEditStickerTabView.PartTabItemDataList));
					UniTask val = UniTask.WhenAll(array);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__29>(ref val2, ref this);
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
				((ULGUIBehaviour)motorcycleDiyEditStickerTabView.GetButton(14)).RootUIComp.Get().SetUIActive(true);
				motorcycleDiyEditStickerTabView.GetItem(17).SetUIActive(true);
				motorcycleDiyEditStickerTabView.EditPresetPanel.SetUiActive(visibility: false);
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

	private TabComponent<MotorcycleDiyEditPartTabItem>? PartTabComponent;

	private LoopScrollView<MotorcycleDiyEditStickerDecoItem, MotorcycleDiyEditStickerDecoItemData>? StickerScrollView;

	private readonly List<MotorcycleDiyPartTabItemData> PartTabItemDataList = new List<MotorcycleDiyPartTabItemData>();

	private List<MotorcycleDiyEditStickerDecoItemData> CachedStickerDataList = new List<MotorcycleDiyEditStickerDecoItemData>();

	private UUIExtendToggle? CurrentSelectToggle;

	private int CurrentSelectStickerPart;

	private MotorcycleDiyEditPresetPanel? EditPresetPanel;

	public Func<SkeletalObserverHandle?>? GetModelHandle { get; set; }

	public Action<int>? OnTabCameraClick { get; set; }

	public Action<EOutlookType, int, int>? OnSelectItemClick { get; set; }

	public Func<MotorcycleDiyPresetData?>? GetLocalPresetData { get; set; }

	public Action<EOutlookType, bool>? OnEditPresetChanged { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (14, new Action(OnBtnOverviewClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__29))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		CurrentSelectStickerPart = (ExtraParams as int?).GetValueOrDefault();
		int index = ((CurrentSelectStickerPart > 0) ? (CurrentSelectStickerPart - 1) : 0);
		PartTabComponent.SelectToggleByIndex(index, bIgnored: true);
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MotorDiyInfoUpdate, (Action)OnStickerInfoUpdate);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MotorDiyInfoUpdate, (Action)OnStickerInfoUpdate);
	}

	private MotorcycleDiyEditPartTabItem InitStickerTabItem(UUIItem? uiItem, int? index)
	{
		return new MotorcycleDiyEditPartTabItem();
	}

	private void ToggleCallBack(int index)
	{
		MotorcycleDiyPartTabItemData motorcycleDiyPartTabItemData = PartTabItemDataList[index];
		CurrentSelectStickerPart = motorcycleDiyPartTabItemData.PartId;
		RefreshScrollViewByData(motorcycleDiyPartTabItemData.PartId, isNeedRefresh: true);
		OnTabCameraClick?.Invoke(CurrentSelectStickerPart);
	}

	private MotorcycleDiyEditStickerDecoItem CreateStickerItem()
	{
		return new MotorcycleDiyEditStickerDecoItem
		{
			OnClickToggleBack = OnClickSticker
		};
	}

	public void RefreshItemScrollView()
	{
		if (StickerScrollView != null)
		{
			RefreshScrollViewByData(CurrentSelectStickerPart, isNeedRefresh: true);
		}
	}

	private void RefreshStickerPreviewRedDots()
	{
		MotorcycleDiyPresetData motorcycleDiyPresetData = GetLocalPresetData?.Invoke();
		MotorcycleDiyModel instance = MotorcycleDiyModel.Instance;
		Dictionary<int, MotorcycleDiyEditPartTabItem> tabItemMap = PartTabComponent.GetTabItemMap();
		bool arg = false;
		foreach (KeyValuePair<int, MotorcycleDiyEditPartTabItem> item in tabItemMap)
		{
			int key = item.Key;
			MotorcycleDiyEditPartTabItem value = item.Value;
			int partId = PartTabItemDataList[key].PartId;
			if (motorcycleDiyPresetData == null)
			{
				value.SetPresetRedDotVisible(isVisible: false);
				continue;
			}
			int num = Array.IndexOf(MotorcycleDiyDefine.MOTORCYCLE_DIY_STICKER_PART, partId);
			int num2 = ((num >= 0 && num < motorcycleDiyPresetData.StickerIds.Length) ? motorcycleDiyPresetData.StickerIds[num] : 0);
			bool flag = instance.GetSelectedStickerId(partId) != num2;
			value.SetPresetRedDotVisible(flag);
			if (flag)
			{
				arg = true;
			}
		}
		OnEditPresetChanged?.Invoke(EOutlookType.Sticker, arg);
	}

	private List<MotorcycleDiyEditStickerDecoItemData> GetStickerItemDataList(int partId)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		List<MotorcycleDiyEditStickerDecoItemData> list = new List<MotorcycleDiyEditStickerDecoItemData>();
		MotorcycleDiyEditStickerDecoItemData item = new MotorcycleDiyEditStickerDecoItemData
		{
			Part = partId,
			ItemId = 0,
			IsSticker = true
		};
		list.Add(item);
		foreach (int item2 in MotorcycleDiyModel.Instance.GetCanUseStickerIdsInRegion())
		{
			Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(item2);
			if (!motorStickerConfig.HasValue)
			{
				continue;
			}
			MotorSticker value = motorStickerConfig.Value;
			if (value.PartId == partId)
			{
				EOutLookState stickerState = MotorcycleDiyModel.Instance.GetStickerState(item2);
				bool flag = MotorcycleDiyModel.Instance.HasSticker(item2);
				if ((stickerState != EOutLookState.IsHide) & flag)
				{
					MotorcycleDiyEditStickerDecoItemData motorcycleDiyEditStickerDecoItemData = new MotorcycleDiyEditStickerDecoItemData
					{
						Part = partId,
						ItemId = item2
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

	private int SortStickerItemFunc(MotorcycleDiyEditStickerDecoItemData dataA, MotorcycleDiyEditStickerDecoItemData dataB)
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
		if (isNeedRefresh)
		{
			List<MotorcycleDiyEditStickerDecoItemData> stickerDataList = GetStickerItemDataList(partId);
			stickerDataList.Sort(SortStickerItemFunc);
			StickerScrollView.RefreshByData(stickerDataList, keepContentPosition: true, () =>
			{
				AutoSelectGridByDataList(partId, stickerDataList);
			});
			CachedStickerDataList = stickerDataList;
		}
		else
		{
			StickerScrollView.RefreshByData(CachedStickerDataList, keepContentPosition: true);
		}
	}

	private void AutoSelectGridByDataList(int stickerPart, List<MotorcycleDiyEditStickerDecoItemData> stickerDataList)
	{
		int gridIndex = 0;
		int selectStickerId = 0;
		int selectedStickerId = MotorcycleDiyModel.Instance.GetSelectedStickerId(stickerPart);
		if (selectedStickerId != 0)
		{
			selectStickerId = selectedStickerId;
		}
		MotorcycleDiyEditStickerDecoItemData motorcycleDiyEditStickerDecoItemData = stickerDataList.Find((MotorcycleDiyEditStickerDecoItemData data) => data.ItemId == selectStickerId);
		if (motorcycleDiyEditStickerDecoItemData != null)
		{
			gridIndex = stickerDataList.IndexOf(motorcycleDiyEditStickerDecoItemData);
		}
		if (!StickerScrollView.IsGridDisplaying(gridIndex))
		{
			StickerScrollView.ScrollToGridIndex(gridIndex, playGridAnim: false);
		}
		StickerScrollView.DeselectCurrentGridProxy();
		StickerScrollView.SelectGridProxy(gridIndex);
	}

	private void OnStickerInfoUpdate()
	{
		RefreshScrollViewByData(CurrentSelectStickerPart, isNeedRefresh: false);
	}

	private void OnClickSticker(int stickerId, UUIExtendToggle toggle, UUIItem newItem)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleDiyModel instance = MotorcycleDiyModel.Instance;
		if (instance.GetStickerState(stickerId) == EOutLookState.IsBan)
		{
			toggle.SetToggleState((EToggleState)0, false, false, false);
			(string, string)? banTips = instance.GetBanTips(EOutlookType.Sticker, stickerId);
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
		if (stickerId == 0)
		{
			MotorcycleUiModelUtil.Instance.SetEmptySticker(GetModelHandle?.Invoke(), CurrentSelectStickerPart);
		}
		else
		{
			MotorcycleUiModelUtil.Instance.AddMaterialByStickerId(GetModelHandle?.Invoke(), stickerId);
		}
		instance.SetSelectStickerInfo(CurrentSelectStickerPart, stickerId);
		RefreshStickerPreviewRedDots();
		OnSelectItemClick?.Invoke(EOutlookType.Sticker, CurrentSelectStickerPart, stickerId);
		RefreshScrollViewByData(CurrentSelectStickerPart, isNeedRefresh: false);
		UUIItem item = GetItem(7);
		UUIItem item2 = GetItem(10);
		UUIItem item3 = GetItem(12);
		UUIButtonComponent? button = GetButton(9);
		UUIText text = GetText(6);
		UUIText text2 = GetText(8);
		item.SetUIActive(false);
		item2.SetUIActive(false);
		item3.SetUIActive(false);
		((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		if (stickerId <= 0)
		{
			string stringConfig = ConfigCommonParamById.GetStringConfig("MotorEmptyStickerName");
			string stringConfig2 = ConfigCommonParamById.GetStringConfig("MotorEmptyStickerType");
			((UUIItem)text2).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text2, stringConfig2);
			LguiUtil.Instance.SetLocalTextNew(text, stringConfig);
			return;
		}
		Nullable motorStickerConfig = MotorDiyConfig.Instance.GetMotorStickerConfig(stickerId);
		if (motorStickerConfig.HasValue)
		{
			LguiUtil instance2 = LguiUtil.Instance;
			MotorSticker value = motorStickerConfig.Value;
			instance2.SetLocalTextNew(text2, value.SubTitle);
			LguiUtil instance3 = LguiUtil.Instance;
			value = motorStickerConfig.Value;
			instance3.SetLocalTextNew(text, value.Title);
		}
	}

	private void OnBtnOverviewClick()
	{
		MotorcycleDiyEditOverviewOpenParam param = new MotorcycleDiyEditOverviewOpenParam
		{
			PartId = CurrentSelectStickerPart,
			LocalPresetData = GetLocalPresetData?.Invoke(),
			OnEditPresetChanged = OnOverviewEditPresetChanged
		};
		UiManager.Instance.OpenView(EUiViewName.MotorcycleDiyEditOverviewView, param);
	}

	private void OnOverviewEditPresetChanged(EOutlookType outlookType, bool isModified)
	{
		RefreshStickerPreviewRedDots();
		OnEditPresetChanged?.Invoke(outlookType, isModified);
	}
}
