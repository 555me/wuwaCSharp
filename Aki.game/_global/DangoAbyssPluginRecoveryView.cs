using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Dango;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoAbyssPluginRecoveryView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		PanelReward,
		LayoutReward,
		TextSelection,
		TextCount,
		BtnConfirm,
		BtnClose,
		TextPluginCount,
		ItemFilterSort,
		LoopScrollPlugin,
		ItemEmpty,
		ItemPlugin,
		ItemTips,
		BtnMask,
		ToggleAll
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssPluginRecoveryView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssPluginRecoveryView dangoAbyssPluginRecoveryView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoAbyssPluginRecoveryView.ViewModel = dangoAbyssPluginRecoveryView.OpenParam as PluginEquipViewModel;
					dangoAbyssPluginRecoveryView.TipsComponent = new ItemTipsComponentContentComponent();
					UniTask val = dangoAbyssPluginRecoveryView.TipsComponent.CreateByActorAsync(((UActorComponent)dangoAbyssPluginRecoveryView.GetItem(11)).GetOwner());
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
				int pluginItemPackageCapacity = DangoAbyssModel.Instance.GetPluginItemPackageCapacity();
				SelectableComponentData data = new SelectableComponentData
				{
					IsNumSelectable = true,
					OnChangeSelectedFunction = dangoAbyssPluginRecoveryView.OnChangeSelection
				};
				dangoAbyssPluginRecoveryView.ItemScroll.InitLoopScroller(dangoAbyssPluginRecoveryView.GetLoopScrollViewComponent(8), dangoAbyssPluginRecoveryView.GetItem(10), data);
				dangoAbyssPluginRecoveryView.ItemScroll.SetMaxSize(pluginItemPackageCapacity);
				dangoAbyssPluginRecoveryView.AwardScroll = new GenericLayout<RecoveryRewardItem, DangoAbyssDefine.IRecoveryRewardData>((UUILayoutBase)(object)dangoAbyssPluginRecoveryView.GetHorizontalLayout(1), dangoAbyssPluginRecoveryView.InitAwardItem);
				dangoAbyssPluginRecoveryView.FilterSortEntrance = new FilterSortEntrance<AbyssPluginItemInfo>(dangoAbyssPluginRecoveryView.GetItem(7), dangoAbyssPluginRecoveryView.OnFilterSortRefresh);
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

	private List<ISelectedData> Selection = new List<ISelectedData>();

	private List<AbyssPluginItemInfo> DataList = new List<AbyssPluginItemInfo>();

	private ItemTipsComponentContentComponent? TipsComponent;

	private FilterSortEntrance<AbyssPluginItemInfo>? FilterSortEntrance;

	private readonly DangoAbyssSelectableComponent<AbyssPluginItemInfo> ItemScroll = new DangoAbyssSelectableComponent<AbyssPluginItemInfo>(stateForEquip: false);

	private GenericLayout<RecoveryRewardItem, DangoAbyssDefine.IRecoveryRewardData>? AwardScroll;

	private PluginEquipViewModel? ViewModel;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUILoopScrollViewComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClickClose)),
			(4, new Action(OnClickConfirm)),
			(12, new Action(OnClickMask)),
			(13, new Action<EToggleState>(OnClickAll))
		};
	}

	public override bool GetBgmSwitch()
	{
		return !DangoAbyssModel.Instance.CheckIfInSmallWorldInstance();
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
		RefreshList();
		RefreshAwardText();
		GetItem(0).SetUIActive(true);
	}

	private void RefreshList()
	{
		AbyssPluginItemInfo[] allPluginItemList = DangoAbyssModel.Instance.GetAllPluginItemList();
		DataList = new List<AbyssPluginItemInfo>(allPluginItemList);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(6), "Text_DangoPluginCount_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(allPluginItemList.Length));
		GetItem(9).SetUIActive(allPluginItemList.Length == 0);
		ItemScroll.UpdateComponent(DataList, Selection);
		int dangoId = ViewModel.GetDangoId();
		FilterSortEntrance.UpdateData(EFilterSortGroupId.DangoAbyssPluginRecovery, DataList, dangoId);
	}

	private void RefreshAwardText()
	{
		int pluginItemPackageCapacity = DangoAbyssModel.Instance.GetPluginItemPackageCapacity();
		LguiUtil.Instance.TrySetLocalTextNew(GetText(2), "Text_RecoverySelect_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { Selection.Count, pluginItemPackageCapacity }));
		Dictionary<int, int> recoverySelectionCountMap = DangoAbyssModel.Instance.GetRecoverySelectionCountMap(Selection);
		Dictionary<int, int> recoveryTimesCountMap = DangoAbyssModel.Instance.GetRecoveryTimesCountMap(recoverySelectionCountMap);
		Dictionary<int, int> recoveryRewardItemMap = DangoAbyssModel.Instance.GetRecoveryRewardItemMap(recoveryTimesCountMap);
		List<DangoAbyssDefine.IRecoveryRewardData> list = new List<DangoAbyssDefine.IRecoveryRewardData>();
		foreach (KeyValuePair<int, int> item2 in recoveryRewardItemMap)
		{
			DangoAbyssDefine.IRecoveryRewardData item = new DangoAbyssDefine.IRecoveryRewardData
			{
				ItemId = item2.Key,
				Count = item2.Value
			};
			list.Add(item);
		}
		recoveryRewardItemMap.TryGetValue(80200001, out var value);
		AwardScroll.RefreshByData(list);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(3), "Text_RecoveryTimes_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(value));
	}

	public void ShowTipsComponent(ItemTipsData data)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		TipsComponent.Refresh(data);
		GetItem(11).SetUIActive(true);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(true);
	}

	private void SwitchAllSelection(bool isClear)
	{
		if (isClear)
		{
			Selection = new List<ISelectedData>();
		}
		else
		{
			foreach (AbyssPluginItemInfo data in DataList)
			{
				int uniqueId = data.GetUniqueId();
				if (!data.GetCanRecovery())
				{
					continue;
				}
				ISelectedData selectedData = null;
				foreach (ISelectedData item in Selection)
				{
					if (item.IncId == uniqueId)
					{
						selectedData = item;
						break;
					}
				}
				if (selectedData == null)
				{
					ISelectedData selectablePropData = SelectablePropDataUtil.GetSelectablePropData(data);
					selectablePropData.SelectedCount = 1;
					Selection.Add(selectablePropData);
				}
			}
		}
		ItemScroll.UpdateComponent(DataList, Selection);
		ItemScroll.UpdateDataList(DataList);
		RefreshAwardText();
	}

	private void OnChangeSelection(List<ISelectedData> dataList, SelectableExpData _)
	{
		Selection = dataList;
		RefreshAwardText();
	}

	private RecoveryRewardItem InitAwardItem()
	{
		return new RecoveryRewardItem();
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickConfirm()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)202, (ELogAuthor)76, "OnClickConfirm", default(ReadOnlySpan<(string, object)>));
		GetItem(11).SetUIActive(false);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
		Dictionary<int, int> recoverySelectionCountMap = DangoAbyssModel.Instance.GetRecoverySelectionCountMap(Selection);
		if (DangoAbyssModel.Instance.GetRecoveryTimesCountAll(recoverySelectionCountMap) <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_NotEnoughItem_Text");
			return;
		}
		List<int> list = new List<int>();
		foreach (ISelectedData item in Selection)
		{
			list.Add(item.IncId);
		}
		DangoAbyssActivityController.Instance.RequestPluginRecovery(list);
	}

	protected void OnClickMask()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		GetItem(11).SetUIActive(false);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
	}

	protected void OnClickAll(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		SwitchAllSelection((int)state == 0);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnSelectItemAdd, OnEventClickItem);
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, OnEventItemFuncValueChange);
		EventSystem.Instance.Add<IReadOnlyList<AddCountItemInfo>>(EEventName.OnAbyssPluginRecovery, OnEventRecovery);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.OnSelectItemAdd, OnEventClickItem);
		EventSystem.Instance.Remove<int>(EEventName.OnItemFuncValueChange, OnEventItemFuncValueChange);
		EventSystem.Instance.Remove<IReadOnlyList<AddCountItemInfo>>(EEventName.OnAbyssPluginRecovery, OnEventRecovery);
	}

	private void OnEventClickItem(int itemId, int uniqueId)
	{
		ItemTipsData tipsDataByPram = ItemTipsComponentUtilTool.GetTipsDataByPram(DangoAbyssModel.Instance.GetPluginItemTipsData(itemId, uniqueId));
		ShowTipsComponent(tipsDataByPram);
	}

	private void OnEventItemFuncValueChange(int uniqueId)
	{
		int num = -1;
		for (int i = 0; i < Selection.Count; i++)
		{
			if (Selection[i].IncId == uniqueId)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			Selection.RemoveAt(num);
		}
		ItemScroll.RemoveAndRefresh(uniqueId);
		RefreshAwardText();
	}

	private void OnEventRecovery(IReadOnlyList<AddCountItemInfo> infoList)
	{
		if (infoList == null || infoList.Count <= 0)
		{
			Selection = new List<ISelectedData>();
			RefreshList();
			RefreshAwardText();
			return;
		}
		AddCountItemInfo[] array = new AddCountItemInfo[infoList.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = infoList[i];
		}
		UiManager.Instance.OpenView(EUiViewName.DangoAbyssPluginRecoveryResultView, array, (bool _1, int _2) =>
		{
			Selection = new List<ISelectedData>();
			RefreshList();
			RefreshAwardText();
		});
	}

	private void OnFilterSortRefresh(List<AbyssPluginItemInfo> list, bool _1, EFilterSortType _2)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		DataList = list;
		ItemScroll.UpdateDataList(DataList);
		GetItem(11).SetUIActive(false);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
	}
}
