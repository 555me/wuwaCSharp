using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlOccupationTabView : UiTabViewBase
{
	private enum ETabViewComponent
	{
		TitleScroll,
		TitleScrollItem,
		TxtOccupationName,
		TxtRoleDesc,
		SprRole,
		TagLayout,
		TagItem,
		BackpackPanel,
		TxtPrice,
		RightContentItem,
		TxtDesc,
		WeaponScroll,
		WeaponItem,
		Unused,
		BtnMask,
		ItemTips,
		BackpackBag,
		BackpackBagItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlOccupationTabView _003C_003E4__this;

		private List<int> _003CoccupationIdList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlOccupationTabView dangoBrawlOccupationTabView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					dangoBrawlOccupationTabView.TitleScroll = new GenericScrollViewNew<DangoBrawlOccupationTitleItem, int>(dangoBrawlOccupationTabView.GetScrollViewWithScrollbar(0), dangoBrawlOccupationTabView.InitTitleItem);
					dangoBrawlOccupationTabView.TagLayout = new GenericLayout<DangoBrawlOccupationTagItem, int>((UUILayoutBase)(object)dangoBrawlOccupationTabView.GetMultiTemplateLayout(5), dangoBrawlOccupationTabView.InitTagItem);
					UUILoopScrollViewComponent? loopScrollViewComponent = dangoBrawlOccupationTabView.GetLoopScrollViewComponent(11);
					AActor owner = ((UActorComponent)dangoBrawlOccupationTabView.GetItem(12)).GetOwner();
					dangoBrawlOccupationTabView.WeaponScroll = new LoopScrollView<DangoBrawlOccupationWeaponItem, DangoBrawlOccupationWeaponItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), dangoBrawlOccupationTabView.InitWeaponItem);
					dangoBrawlOccupationTabView.BackpackPanel = new DangoBrawlOccupationBackpackPanel();
					dangoBrawlOccupationTabView.ItemTips = new DangoBrawlItemTipsBase();
					UUIButtonComponent button = dangoBrawlOccupationTabView.GetButton(14);
					dangoBrawlOccupationTabView.ItemTips.SetMaskAttach(button);
					dangoBrawlOccupationTabView.BackpackPanel.SetSmallTipsMask(button);
					dangoBrawlOccupationTabView.BackpackPanel.OnSmallTipsLock = dangoBrawlOccupationTabView.HideItemTips;
					dangoBrawlOccupationTabView.ItemTips.OnCombineInfoClick = dangoBrawlOccupationTabView.OnItemTipsCombineInfoClick;
					UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
					if (val != null)
					{
						val.SetUIActive(false);
					}
					dangoBrawlOccupationTabView.BackpackPanel.OnItemClick = dangoBrawlOccupationTabView.OnBackpackItemClick;
					dangoBrawlOccupationTabView.BackpackPanel.SetBagTemplate(dangoBrawlOccupationTabView.GetItem(16));
					dangoBrawlOccupationTabView.BackpackPanel.SetBagItemTemplate(dangoBrawlOccupationTabView.GetItem(17));
					_003CoccupationIdList_003E5__2 = dangoBrawlOccupationTabView.GetOccupationIdList();
					UniTask val2 = UniTask.WhenAll(new UniTask[3]
					{
						dangoBrawlOccupationTabView.BackpackPanel.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlOccupationTabView.GetItem(7)).GetOwner()),
						dangoBrawlOccupationTabView.ItemTips.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlOccupationTabView.GetItem(15)).GetOwner()),
						dangoBrawlOccupationTabView.TitleScroll.RefreshByDataAsync(_003CoccupationIdList_003E5__2)
					});
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				dangoBrawlOccupationTabView.ItemTips.SetTipsVisible(isVisible: false);
				if (_003CoccupationIdList_003E5__2.Count > 0)
				{
					int initialTitleIndex = dangoBrawlOccupationTabView.GetInitialTitleIndex(_003CoccupationIdList_003E5__2);
					dangoBrawlOccupationTabView.SelectedOccupationId = _003CoccupationIdList_003E5__2[initialTitleIndex];
					dangoBrawlOccupationTabView.TitleScroll.SelectGridProxy(initialTitleIndex, fireEvent: true);
					dangoBrawlOccupationTabView.RefreshRightContent(dangoBrawlOccupationTabView.SelectedOccupationId);
					UUIItem itemByIndex = dangoBrawlOccupationTabView.TitleScroll.GetItemByIndex(initialTitleIndex);
					if (itemByIndex != null)
					{
						dangoBrawlOccupationTabView.TitleScroll.LateScrollTo(itemByIndex);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CoccupationIdList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CoccupationIdList_003E5__2 = null;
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
	private struct _003CRefreshBackpackPanelAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlOccupationTabView _003C_003E4__this;

		public int wobblePlateId;

		public int[] allCoreItemIds;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlOccupationTabView dangoBrawlOccupationTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0114;
					}
					val2 = dangoBrawlOccupationTabView.BackpackPanel.Refresh(wobblePlateId, allCoreItemIds);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBackpackPanelAsync_003Ed__26>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				UUIText? text = dangoBrawlOccupationTabView.GetText(8);
				if (text != null)
				{
					text.SetText(dangoBrawlOccupationTabView.BackpackPanel.GetTotalPrice().ToString(), true);
				}
				val2 = dangoBrawlOccupationTabView.WeaponScroll.RefreshByDataAsync(dangoBrawlOccupationTabView.BackpackPanel.GetCoreItemDataList());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBackpackPanelAsync_003Ed__26>(ref val, ref this);
					return;
				}
				goto IL_0114;
				IL_0114:
				val.GetResult();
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

	private GenericScrollViewNew<DangoBrawlOccupationTitleItem, int>? TitleScroll;

	private GenericLayout<DangoBrawlOccupationTagItem, int>? TagLayout;

	private LoopScrollView<DangoBrawlOccupationWeaponItem, DangoBrawlOccupationWeaponItemData>? WeaponScroll;

	private DangoBrawlOccupationBackpackPanel? BackpackPanel;

	private DangoBrawlItemTipsBase? ItemTips;

	private int SelectedOccupationId;

	private ActivityDangoBrawlData ActivityData => ActivityDangoBrawlController.Instance.MyActivityData;

	protected override void OnShowUiTabViewFromToggle()
	{
		UiViewSequence?.PlaySequence("Start");
	}

	protected override void OnHideUiTabViewBase(bool fromToggle)
	{
		if (fromToggle)
		{
			UiViewSequence?.PlaySequence("Close");
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIMultiTemplateLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (14, new Action(OnMaskBtnClick));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		ActivityDangoBrawlController.Instance.RegisterTermHyperlink(GetText(10));
		UiViewSequence?.AddSequenceStartEvent("Start", OnViewStartSequence);
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnDangobrawlOpenItemTipsHotkeyNotify, (Action)OnOpenItemTipsHotkey);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnDangobrawlOpenItemTipsHotkeyNotify, (Action)OnOpenItemTipsHotkey);
	}

	protected override void OnBeforeDestroy()
	{
		ActivityDangoBrawlController.Instance.UnRegisterTermHyperlink(GetText(10));
	}

	private void OnViewStartSequence(string _)
	{
		TitleScroll?.PlayTurnAnimation();
		PlaySelectedTitleSpine();
	}

	private void PlaySelectedTitleSpine()
	{
		int num = TitleScroll?.GetSelectedIndex() ?? (-1);
		if (num >= 0)
		{
			TitleScroll?.GetScrollItemByIndex(num)?.PlaySpine();
		}
	}

	private DangoBrawlOccupationTitleItem InitTitleItem()
	{
		return new DangoBrawlOccupationTitleItem
		{
			OnClickToggleBack = OnClickTitleItem,
			IsCurrentOccupation = (int occupationId) => occupationId == SelectedOccupationId
		};
	}

	private DangoBrawlOccupationTagItem InitTagItem()
	{
		return new DangoBrawlOccupationTagItem();
	}

	private DangoBrawlOccupationWeaponItem InitWeaponItem()
	{
		return new DangoBrawlOccupationWeaponItem
		{
			OnClickToggleBack = OnClickWeaponItem
		};
	}

	private void RefreshRightContent(int occupationId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		Nullable occupationConfigById = DangoBrawlConfig.Instance.GetOccupationConfigById(occupationId);
		if (occupationConfigById.HasValue)
		{
			DangoBrawlOccupation value = occupationConfigById.Value;
			int iconTitleLength = value.IconTitleLength;
			int num = 0;
			if (iconTitleLength > 1)
			{
				num = (int)PlayerInfoModel.Instance.GetPlayerGender();
			}
			value = occupationConfigById.Value;
			string path = value.IconTitle(num);
			GenericLayout<DangoBrawlOccupationTagItem, int>? tagLayout = TagLayout;
			value = occupationConfigById.Value;
			tagLayout.RefreshByData(value.GetTagIdListArray());
			SetSpriteByPath(path, GetSprite(4), setSize: false);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			value = occupationConfigById.Value;
			instance.SetLocalTextNew(text, value.RoleDesc);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(10);
			value = occupationConfigById.Value;
			instance2.SetLocalTextNew(text2, value.Desc);
			RefreshBackpackPanel(occupationId);
		}
	}

	private List<int> GetOccupationIdList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DangoBrawlOccupation> occupationConfigList = DangoBrawlConfig.Instance.GetOccupationConfigList();
		List<int> list = new List<int>();
		foreach (DangoBrawlOccupation item in occupationConfigList)
		{
			DangoBrawlOccupation current = item;
			list.Add(current.Id);
		}
		return list;
	}

	private int GetInitialTitleIndex(List<int> occupationIdList)
	{
		int valueOrDefault = ((ExtraParams as DangoBrawlHandBookViewOpenData)?.SelectedOccupationId).GetValueOrDefault();
		int num = occupationIdList.IndexOf(valueOrDefault);
		if (num < 0)
		{
			return 0;
		}
		return num;
	}

	private void RefreshBackpackPanel(int occupationId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (BackpackPanel != null)
		{
			Nullable occupationConfigById = DangoBrawlConfig.Instance.GetOccupationConfigById(occupationId);
			if (occupationConfigById.HasValue)
			{
				DangoBrawlOccupation value = occupationConfigById.Value;
				int wobblePlateId = value.WobblePlateId;
				value = occupationConfigById.Value;
				int[] coreItemAttrArray = value.GetCoreItemAttrArray();
				BackpackPanel.SetGridSize(136);
				UniTaskExtensions.Forget(RefreshBackpackPanelAsync(wobblePlateId, coreItemAttrArray));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshBackpackPanelAsync_003Ed__26))]
	private UniTask RefreshBackpackPanelAsync(int wobblePlateId, int[] allCoreItemIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBackpackPanelAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.wobblePlateId = wobblePlateId;
		obj.allCoreItemIds = allCoreItemIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBackpackPanelAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickTitleItem(int gridIndex, int occupationId)
	{
		if (occupationId != SelectedOccupationId)
		{
			HideAllTips();
			UiViewSequence?.PlaySequence("Switch");
			SelectedOccupationId = occupationId;
			TitleScroll.SelectGridProxy(gridIndex);
			RefreshRightContent(occupationId);
		}
	}

	private int GetSelectWeaponItemIndex(int weaponId, PanelPos? panelPos)
	{
		List<DangoBrawlOccupationWeaponItemData> list = BackpackPanel?.GetCoreItemDataList();
		if (list == null)
		{
			return -1;
		}
		for (int i = 0; i < list.Count; i++)
		{
			DangoBrawlOccupationWeaponItemData dangoBrawlOccupationWeaponItemData = list[i];
			if (dangoBrawlOccupationWeaponItemData.WeaponId == weaponId && (!panelPos.HasValue || (dangoBrawlOccupationWeaponItemData.PanelPos.ColIndex == panelPos.Value.ColIndex && dangoBrawlOccupationWeaponItemData.PanelPos.RowIndex == panelPos.Value.RowIndex)))
			{
				return i;
			}
		}
		return -1;
	}

	private void SelectWeaponItem(int weaponId, PanelPos? panelPos)
	{
		int selectWeaponItemIndex = GetSelectWeaponItemIndex(weaponId, panelPos);
		if (selectWeaponItemIndex < 0)
		{
			WeaponScroll.SelectGridProxy(-1);
			return;
		}
		if (!WeaponScroll.IsGridDisplaying(selectWeaponItemIndex))
		{
			WeaponScroll.ScrollToGridIndex(selectWeaponItemIndex, playGridAnim: false);
		}
		WeaponScroll.SelectGridProxy(selectWeaponItemIndex);
	}

	private void OnClickWeaponItem(int gridIndex, DangoBrawlOccupationWeaponItemData data)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		BackpackPanel?.CloseSmallTips();
		SelectWeaponItem(data.WeaponId, data.PanelPos);
		BackpackPanel?.SetItemSelected(data.WeaponId, data.PanelPos);
		if (ItemTips != null)
		{
			UniTaskExtensions.Forget(ItemTips.RefreshAndShow(new DangoBrawlItemTipsData
			{
				ItemId = data.WeaponId,
				From = EDangoBrawlItemTipsFrom.Fixed,
				ShowCombine = true,
				OperationMode = EDangoBrawlTipsOperationMode.Selected
			}));
		}
	}

	private void OnBackpackItemClick(DangoBrawlOutBackpackItemData itemData)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		BackpackPanel?.CloseSmallTips();
		SelectWeaponItem(itemData.MyConfigId, null);
		if (ItemTips != null)
		{
			UniTaskExtensions.Forget(ItemTips.RefreshAndShow(new DangoBrawlItemTipsData
			{
				ItemId = itemData.MyConfigId,
				From = EDangoBrawlItemTipsFrom.Fixed,
				ShowCombine = true,
				OperationMode = EDangoBrawlTipsOperationMode.Selected
			}));
		}
	}

	private void OnItemTipsCombineInfoClick(DangoBrawlItemTipsData data)
	{
		UiManager.Instance.OpenView(EUiViewName.DangoBrawlCombineView, new DangoBrawlCombineViewOpenData
		{
			FocusConfigId = data.ItemId,
			AllowCombine = false,
			FocusUid = data.ItemUid.GetValueOrDefault(),
			UseActData = false,
			ShowIntoSelf = true,
			ShowSelfIntoOther = true
		});
	}

	private void HideItemTips()
	{
		ItemTips?.SetTipsVisible(isVisible: false);
		BackpackPanel?.ClearItemSelected();
		WeaponScroll.SelectGridProxy(-1);
	}

	private void HideAllTips()
	{
		HideItemTips();
		BackpackPanel?.CloseSmallTips();
	}

	private void OnMaskBtnClick()
	{
		HideAllTips();
	}

	private void OnOpenItemTipsHotkey()
	{
		if (!IsUiActiveInHierarchy())
		{
			return;
		}
		DangoBrawlOutBackpackItemBase dangoBrawlOutBackpackItemBase = BackpackPanel?.TryGetFocusItem();
		if (dangoBrawlOutBackpackItemBase != null)
		{
			BackpackPanel.OnClickItem(dangoBrawlOutBackpackItemBase);
			return;
		}
		DangoBrawlOccupationWeaponItem dangoBrawlOccupationWeaponItem = TryGetFocusWeaponItem();
		if (dangoBrawlOccupationWeaponItem != null)
		{
			OnClickWeaponItem(dangoBrawlOccupationWeaponItem.GridIndex, dangoBrawlOccupationWeaponItem.ItemData);
		}
	}

	private DangoBrawlOccupationWeaponItem? TryGetFocusWeaponItem()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (WeaponScroll == null)
		{
			return null;
		}
		TsUiNavigationBehaviorListener? currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		UUIItem val = ((currentNavigationFocusListener != null) ? ((ULGUIBehaviour)currentNavigationFocusListener).RootUIComp.Get() : null);
		if (val == null)
		{
			return null;
		}
		int displayGridStartIndex = WeaponScroll.GetDisplayGridStartIndex();
		int displayGridNum = WeaponScroll.GetDisplayGridNum();
		if (displayGridStartIndex < 0 || displayGridNum <= 0)
		{
			return null;
		}
		for (int i = displayGridStartIndex; i < displayGridStartIndex + displayGridNum; i++)
		{
			DangoBrawlOccupationWeaponItem dangoBrawlOccupationWeaponItem = WeaponScroll.UnsafeGetGridProxy(i);
			if (dangoBrawlOccupationWeaponItem?.GetRootItem() == val)
			{
				return dangoBrawlOccupationWeaponItem;
			}
		}
		return null;
	}

	public UUIItem? GetWeaponItemRootItem(int oneBasedIndex)
	{
		if (WeaponScroll == null || oneBasedIndex < 1)
		{
			return null;
		}
		return WeaponScroll.GetGrid(oneBasedIndex - 1);
	}

	public UUIItem? GetItemTipsCombineInfoItem()
	{
		return ItemTips?.GetCombineInfoBtnItem();
	}
}
