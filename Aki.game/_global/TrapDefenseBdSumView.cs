using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrapDefenseBdSumView(UiViewInfo info) : UiViewBase(info)
{
	private class EChildType
	{
		public const int ItemBgYellowLight = 0;

		public const int ItemBgRedLight = 1;

		public const int ItemCaption = 2;

		public const int ItemTabComponent = 3;

		public const int ItemBdRoot = 4;

		public const int ScrollBd = 5;

		public const int ItemBdScrollItem = 6;

		public const int ItemBdBuffRoot = 7;

		public const int ScrollBdBuff = 8;

		public const int ItemBdBuffScrollItem = 9;

		public const int ItemBdBuffDescRoot = 10;

		public const int ItemBdDescRoot = 11;

		public const int ItemEmptyInfo = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBdSumView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBdSumView trapDefenseBdSumView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar;
				AActor owner;
				AUIBaseActor gridActor;
				UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar2;
				AActor owner2;
				AUIBaseActor gridActor2;
				UUIItem item;
				UUIItem item2;
				switch (num)
				{
				default:
					val2 = ((UiPanelBase)trapDefenseBdSumView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_007f;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0179;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0266;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0179:
					val.GetResult();
					scrollViewWithScrollbar = trapDefenseBdSumView.GetScrollViewWithScrollbar(5);
					owner = ((UActorComponent)trapDefenseBdSumView.GetItem(6)).GetOwner();
					gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
					trapDefenseBdSumView.ScrollBd = new GenericScrollViewNew<TrapDefenseBdSumBdItem, TrapDefenseBdData>(scrollViewWithScrollbar, trapDefenseBdSumView.CreateItemBdScrollItem, gridActor, isRefreshAsync: true);
					scrollViewWithScrollbar2 = trapDefenseBdSumView.GetScrollViewWithScrollbar(8);
					owner2 = ((UActorComponent)trapDefenseBdSumView.GetItem(9)).GetOwner();
					gridActor2 = (AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null);
					trapDefenseBdSumView.ScrollBdBuff = new GenericScrollViewNew<TrapDefenseBdSumBuffListItem, TrapDefenseBdData>(scrollViewWithScrollbar2, trapDefenseBdSumView.CreateItemBdBuffScrollItem, gridActor2, isRefreshAsync: true);
					item = trapDefenseBdSumView.GetItem(11);
					trapDefenseBdSumView.PanelBdDesc = new TrapDefenseBdSumBdDescPanel();
					val2 = trapDefenseBdSumView.PanelBdDesc.Init(item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0266;
					IL_007f:
					val.GetResult();
					trapDefenseBdSumView.PopupCaption = new PopupCaptionItem(trapDefenseBdSumView.GetItem(2));
					trapDefenseBdSumView.PopupCaption.SetCloseCallBack(trapDefenseBdSumView.OnBtnClose);
					trapDefenseBdSumView.PopupCaption.SetHelpBtnActive(state: true);
					trapDefenseBdSumView.PopupCaption.SetHelpCallBack(trapDefenseBdSumView.OnBtnHelp);
					trapDefenseBdSumView.TabComponent = new TabComponent<ShipTowerTeamTabItem>(trapDefenseBdSumView.GetItem(3), trapDefenseBdSumView.CreateTabItem, trapDefenseBdSumView.OnClickTabItem, null);
					trapDefenseBdSumView.TabDataList = trapDefenseBdSumView.ViewModel.GetTabList();
					val2 = trapDefenseBdSumView.TabComponent.RefreshTabItemByLengthAsync(trapDefenseBdSumView.TabDataList.Count);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0179;
					IL_0266:
					val.GetResult();
					item2 = trapDefenseBdSumView.GetItem(10);
					trapDefenseBdSumView.PanelBdBuffDesc = new TrapDefenseBdSumBuffDescPanel();
					val2 = trapDefenseBdSumView.PanelBdBuffDesc.Init(item2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				trapDefenseBdSumView.PanelBdBuffDesc.SwitchStrengthenCallback = trapDefenseBdSumView.SwitchBdBuffStrengthenShow;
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

	public PopupCaptionItem PopupCaption;

	public TabComponent<ShipTowerTeamTabItem> TabComponent;

	public GenericScrollViewNew<TrapDefenseBdSumBdItem, TrapDefenseBdData> ScrollBd;

	public GenericScrollViewNew<TrapDefenseBdSumBuffListItem, TrapDefenseBdData> ScrollBdBuff;

	public TrapDefenseBdSumBdDescPanel PanelBdDesc;

	public TrapDefenseBdSumBuffDescPanel PanelBdBuffDesc;

	public TrapDefenseBdSumViewModel ViewModel = TrapDefenseModel.Instance.ViewModelBdSum;

	public List<ITrapDefenseTab<ETrapDefenseBdTabType>> TabDataList;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		InitTab();
	}

	protected override void OnAddEventListener()
	{
	}

	protected override void OnRemoveEventListener()
	{
	}

	protected override void OnBeforeShow()
	{
	}

	protected override void OnBeforeDestroy()
	{
		ViewModel.OnViewClose();
	}

	protected override void OnBeforeHide()
	{
		ViewModel.Model.RougeModeData.SaveCacheUnlockBdBuffs();
	}

	private void OnBtnHelp()
	{
		int helpIdBdSum = TrapDefenseConfig.Instance.GetHelpIdBdSum();
		HelpController.Instance.OpenHelpById(helpIdBdSum);
	}

	private void OnBtnClose()
	{
		CloseMe();
	}

	private ShipTowerTeamTabItem CreateTabItem(UUIItem? item, int? index)
	{
		return new ShipTowerTeamTabItem();
	}

	private void OnClickTabItem(int index)
	{
		switch (TabDataList[index].TabType)
		{
		case ETrapDefenseBdTabType.BdProgress:
			ShowBdProgress();
			break;
		case ETrapDefenseBdTabType.BuffSum:
			ShowBdBuffSum();
			break;
		}
	}

	public void ShowBdProgress()
	{
		SetTabItemContentShow(4);
		PanelBdBuffDesc.SetActive(visibility: false);
		PanelBdDesc.SetActive(visibility: true);
		List<TrapDefenseBdData> bdListForProgress = ViewModel.GetBdListForProgress();
		int lastSelectIndex = GetSelectBdProgressIndex(bdListForProgress);
		ScrollBd.RefreshByData(bdListForProgress, () =>
		{
			ScrollBd.SelectGridProxy(Math.Max(lastSelectIndex, 0));
		}, playGridAnim: true);
		SetEmptyInfoVisible(bdListForProgress.Count <= 0);
	}

	public int GetSelectBdProgressIndex(List<TrapDefenseBdData> dataList)
	{
		int selectedIndex = ScrollBd.GetSelectedIndex();
		if (selectedIndex < 0)
		{
			int? jumpId = ViewModel.JumpBdId;
			if (jumpId.HasValue && jumpId.GetValueOrDefault() != 0)
			{
				return dataList.FindIndex((TrapDefenseBdData data) => data.Id == jumpId);
			}
		}
		return selectedIndex;
	}

	public void ShowBdBuffSum()
	{
		SetTabItemContentShow(7);
		int lastSelectIndex = ScrollBdBuff.GetSelectedIndex();
		List<TrapDefenseBdData> bdListForBuffSum = ViewModel.GetBdListForBuffSum();
		ScrollBdBuff.RefreshByData(bdListForBuffSum, () =>
		{
			ScrollBdBuff.SelectGridProxy(Math.Max(lastSelectIndex, 0));
		}, playGridAnim: true);
		PanelBdDesc.SetActive(visibility: false);
		PanelBdBuffDesc.SetActive(bdListForBuffSum.Count > 0);
		SetEmptyInfoVisible(bdListForBuffSum.Count <= 0);
	}

	public void SetEmptyInfoVisible(bool visible)
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	public void SetTabItemContentShow(int childType)
	{
		foreach (int item2 in new List<int> { 4, 7 })
		{
			UUIItem? item = GetItem(item2);
			if (item != null)
			{
				item.SetUIActive(item2 == childType);
			}
		}
	}

	private TrapDefenseBdSumBdItem CreateItemBdScrollItem()
	{
		return new TrapDefenseBdSumBdItem
		{
			ClickCallBack = OnClickScrollBdItem
		};
	}

	private void OnClickScrollBdItem(TrapDefenseBdData data)
	{
		ViewModel.SetSelectBdData(data);
		PanelBdDesc.UpdateData(data);
	}

	private TrapDefenseBdSumBuffListItem CreateItemBdBuffScrollItem()
	{
		return new TrapDefenseBdSumBuffListItem
		{
			OnSelectBdBuffItemCallBack = OnSelectScrollBdBuffItem,
			OnIsShowBdBuffLockStateCallback = OnIsShowBdBuffLockState,
			OnIsNewTagStateCallback = IsBdBuffNewTagState,
			OnGetBdBuffConfig = OnGetBdBuffConfig
		};
	}

	private void OnSelectScrollBdBuffItem(TrapDefenseBdBuffData data, TrapDefenseBdBuffItem item)
	{
		ViewModel.SetSelectBdBuffData(data);
		PanelBdBuffDesc.UpdateDataShowMode(data);
		if (ViewModel.IsShowBuffLockState(data))
		{
			PanelBdBuffDesc.UpdateBuffLockShowState();
		}
		if (ViewModel.Model.RougeModeData.CheckBdBuffUnlockRedDotState(data))
		{
			item.UpdateBuffInfo();
		}
	}

	public void InitTab()
	{
		foreach (KeyValuePair<int, ShipTowerTeamTabItem> item in TabComponent.GetTabItemMap())
		{
			int key = item.Key;
			ShipTowerTeamTabItem value = item.Value;
			value.UpdateName(TabDataList[key].TabNameKey);
			if (TabDataList[key].TabType == ETrapDefenseBdTabType.BuffSum && !ViewModel.IsInstance)
			{
				value.BindRedDot(ERedDotName.TrapDefenseBdBuffNewUnlock);
			}
			else
			{
				value.UpdateRedDotVisible(visible: false);
			}
		}
		TabComponent.SelectToggleByIndex(GetJumpTabIndex(), bIgnored: true);
	}

	public int GetJumpTabIndex()
	{
		ETrapDefenseBdTabType? jumpTabType = ViewModel.JumpTabType;
		if (!jumpTabType.HasValue)
		{
			return 0;
		}
		return TabDataList.FindIndex((ITrapDefenseTab<ETrapDefenseBdTabType> tab) => tab.TabType == jumpTabType);
	}

	private void SwitchBdBuffStrengthenShow(bool show, TrapDefenseBdBuffData data)
	{
		data.SetIsShowStrengthen(show);
		PanelBdBuffDesc.UpdateDataShowMode(data);
		if (ViewModel.IsShowBuffLockState(data))
		{
			PanelBdBuffDesc.UpdateBuffLockShowState();
		}
	}

	private bool OnIsShowBdBuffLockState(TrapDefenseBdBuffData data)
	{
		if (ViewModel.IsInstance)
		{
			return false;
		}
		return !data.IsUnlock;
	}

	private bool IsBdBuffNewTagState(TrapDefenseBdBuffData data)
	{
		return ViewModel.Model.RougeModeData.GetBdBuffNewTagState(data);
	}

	private TrapDefenseBdBuff OnGetBdBuffConfig(TrapDefenseBdBuffData data)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel.IsInstance)
		{
			return data.BdBuffConfig;
		}
		return data.GetStrengthenBeforeConfig();
	}
}
