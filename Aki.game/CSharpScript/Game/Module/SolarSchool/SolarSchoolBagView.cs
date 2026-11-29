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

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolBagView(UiViewInfo info) : SolarSchoolHideHudViewBase(info)
{
	private class EComponent
	{
		public const int Caption = 0;

		public const int AttrPanel = 1;

		public const int TogCommon = 2;

		public const int TogGift = 3;

		public const int TogSpecial = 4;

		public const int EmptyTips = 5;

		public const int ItemScroll = 6;

		public const int DetailRoot = 7;

		public const int TxtName = 8;

		public const int AttrLayout = 9;

		public const int AttrItem = 10;

		public const int PnlDesc = 11;

		public const int TxtDesc = 12;

		public const int RolePreference = 13;

		public const int RoleLayout = 14;

		public const int RoleItem = 15;

		public const int PnlSource = 16;

		public const int TxtGot = 17;

		public const int BtnUse = 18;

		public const int TexKeychainMale = 19;

		public const int TexKeychainFemale = 20;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolBagView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolBagView solarSchoolBagView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolBagView.GiftParam = solarSchoolBagView.OpenParam as SolarSchoolBagGiftParam;
					solarSchoolBagView.Caption = new SolarSchoolCaptionItem();
					solarSchoolBagView.AttrPanel = new SolarSchoolAttrPanel();
					solarSchoolBagView.UseBtn = new SolarSchoolBtnItem();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						solarSchoolBagView.Caption.CreateThenShowByActorAsync(((UActorComponent)solarSchoolBagView.GetItem(0)).GetOwner()),
						solarSchoolBagView.AttrPanel.CreateThenShowByActorAsync(((UActorComponent)solarSchoolBagView.GetItem(1)).GetOwner()),
						solarSchoolBagView.UseBtn.CreateThenShowByActorAsync(((UActorComponent)solarSchoolBagView.GetItem(18)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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
				solarSchoolBagView.Caption.SetNavCallbacks(solarSchoolBagView.CloseSelf, null);
				solarSchoolBagView.Caption.SetBackVisible(visible: true);
				solarSchoolBagView.Caption.SetTipCostVisible(visible: true);
				solarSchoolBagView.Caption.SetHelpGroupId(0);
				solarSchoolBagView.UseBtn.SetClickCallback(solarSchoolBagView.OnUseClick);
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
	private struct _003CRefreshAfterUsedUpAsync_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolBagView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolBagView solarSchoolBagView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolBagView.IsRefreshingAfterUse = true;
					solarSchoolBagView.UsedUpItemIds.Clear();
					UniTask val = solarSchoolBagView.RefreshItemListAsync(keepContentPosition: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAfterUsedUpAsync_003Ed__51>(ref val2, ref this);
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
				solarSchoolBagView.IsRefreshingAfterUse = false;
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
	private struct _003CRefreshItemListAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolBagView _003C_003E4__this;

		public bool keepContentPosition;

		public bool playGridAnim;

		private bool _003ChasItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolBagView solarSchoolBagView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolBagView.FillItemDataList(SolarSchoolGamePlayModel.Instance.GetBagItems(solarSchoolBagView.CurTabType));
					_003ChasItem_003E5__2 = solarSchoolBagView.ItemDataList.Count > 0;
					UUIItem? item = solarSchoolBagView.GetItem(5);
					if (item != null)
					{
						item.SetUIActive(!_003ChasItem_003E5__2);
					}
					UUIItem? item2 = solarSchoolBagView.GetItem(7);
					if (item2 != null)
					{
						item2.SetUIActive(_003ChasItem_003E5__2);
					}
					UUIItem? item3 = solarSchoolBagView.GetItem(18);
					if (item3 != null)
					{
						item3.SetUIActive(_003ChasItem_003E5__2);
					}
					UniTask val = solarSchoolBagView.ItemScroll.RefreshByDataAsync(solarSchoolBagView.ItemDataList, keepContentPosition, playGridAnim);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshItemListAsync_003Ed__32>(ref val2, ref this);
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
				if (_003ChasItem_003E5__2)
				{
					int num2 = solarSchoolBagView.FindItemIndex(solarSchoolBagView.SelectedItemId);
					solarSchoolBagView.ItemScroll.SelectGridProxy(num2);
					solarSchoolBagView.RefreshDetail(solarSchoolBagView.ItemDataList[num2]);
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

	private readonly (int Component, ESolarSchoolItemType Type)[] Tabs = new (int, ESolarSchoolItemType)[3]
	{
		(2, ESolarSchoolItemType.Common),
		(3, ESolarSchoolItemType.Gift),
		(4, ESolarSchoolItemType.Special)
	};

	private SolarSchoolCaptionItem? Caption;

	private SolarSchoolAttrPanel? AttrPanel;

	private SolarSchoolBtnItem? UseBtn;

	private LoopScrollView<SolarSchoolBagItemGrid, SolarSchoolBagItemData>? ItemScroll;

	private GenericLayout<SolarSchoolBagAttrItem, SolarSchoolAttrDeltaItemData>? AttrLayout;

	private GenericLayout<SolarSchoolBagRoleItem, int>? RoleLayout;

	private SolarSchoolBagGiftParam? GiftParam;

	private readonly List<SolarSchoolBagItemData> ItemDataList = new List<SolarSchoolBagItemData>();

	private readonly List<SolarSchoolAttrDeltaItemData> AttrDataList = new List<SolarSchoolAttrDeltaItemData>();

	private readonly List<int> FavorRoleIdList = new List<int>();

	private ESolarSchoolItemType CurTabType;

	private int SelectedItemId;

	private int UsingItemId;

	private bool IsRefreshingAfterUse;

	private int PlayingUseSequenceCount;

	private readonly HashSet<int> UsedUpItemIds = new HashSet<int>();

	protected override void OnRegisterComponent()
	{
		int num = 21;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(OnTogCommonChanged));
		num++;
		span2[num] = (3, new Action<EToggleState>(OnTogGiftChanged));
		num++;
		span2[num] = (4, new Action<EToggleState>(OnTogSpecialChanged));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(6);
		ItemScroll = new LoopScrollView<SolarSchoolBagItemGrid, SolarSchoolBagItemData>(loopScrollViewComponent, loopScrollViewComponent.TemplateGrid.Get(), CreateItemGrid);
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(9);
		Func<SolarSchoolBagAttrItem> gridProxyCreateFunction = CreateAttrItem;
		AActor owner = ((UActorComponent)GetItem(10)).GetOwner();
		AttrLayout = new GenericLayout<SolarSchoolBagAttrItem, SolarSchoolAttrDeltaItemData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(14);
		Func<SolarSchoolBagRoleItem> gridProxyCreateFunction2 = CreateRoleItem;
		AActor owner2 = ((UActorComponent)GetItem(15)).GetOwner();
		RoleLayout = new GenericLayout<SolarSchoolBagRoleItem, int>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
		RefreshKeychain();
	}

	private void RefreshKeychain()
	{
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		UUITexture? texture = GetTexture(19);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		UUITexture? texture2 = GetTexture(20);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!flag);
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		AttrPanel?.RefreshAttr();
		bool flag = GiftParam != null;
		(int, ESolarSchoolItemType)[] tabs = Tabs;
		for (int i = 0; i < tabs.Length; i++)
		{
			(int, ESolarSchoolItemType) tuple = tabs[i];
			UUIExtendToggle? extendToggle = GetExtendToggle(tuple.Item1);
			if (extendToggle != null)
			{
				UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
				if (val != null)
				{
					val.SetUIActive(!flag || tuple.Item2 == ESolarSchoolItemType.Gift);
				}
			}
		}
		SwitchTab((GiftParam != null) ? ESolarSchoolItemType.Gift : ESolarSchoolItemType.Common);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolAttrChanged, (Delegate)new Action<ESolarSchoolSecondAttr>(OnAttrChanged));
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolItemChanged, OnItemChanged);
		EventSystem.Instance.Add(EEventName.SolarSchoolBagGridSequenceEnd, (Action)OnGridSequenceClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrChanged, OnAttrChanged);
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolItemChanged, OnItemChanged);
		EventSystem.Instance.Remove(EEventName.SolarSchoolBagGridSequenceEnd, (Action)OnGridSequenceClose);
	}

	protected override void OnBeforeDestroy()
	{
		Action? action = GiftParam?.OnCancel;
		GiftParam = null;
		action?.Invoke();
	}

	private void OnTogCommonChanged(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		OnTabToggleChanged(state, ESolarSchoolItemType.Common);
	}

	private void OnTogGiftChanged(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		OnTabToggleChanged(state, ESolarSchoolItemType.Gift);
	}

	private void OnTogSpecialChanged(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		OnTabToggleChanged(state, ESolarSchoolItemType.Special);
	}

	private void OnTabToggleChanged(EToggleState state, ESolarSchoolItemType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && type != CurTabType)
		{
			SwitchTab(type);
		}
	}

	private void SwitchTab(ESolarSchoolItemType type)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		CurTabType = type;
		SelectedItemId = 0;
		(int, ESolarSchoolItemType)[] tabs = Tabs;
		for (int i = 0; i < tabs.Length; i++)
		{
			(int, ESolarSchoolItemType) tuple = tabs[i];
			UUIExtendToggle? extendToggle = GetExtendToggle(tuple.Item1);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)((tuple.Item2 == type) ? 1 : 0), false, false, false);
			}
		}
		UniTaskExtensions.Forget(RefreshItemListAsync());
		UiViewSequence.PlayOrReplaySequenceByName("Switch");
	}

	[AsyncStateMachine(typeof(_003CRefreshItemListAsync_003Ed__32))]
	private UniTask RefreshItemListAsync(bool keepContentPosition = false, bool playGridAnim = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshItemListAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.keepContentPosition = keepContentPosition;
		obj.playGridAnim = playGridAnim;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshItemListAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FillItemDataList(List<SolarSchoolBagItemData> bagItems)
	{
		ItemDataList.Clear();
		int num = GiftParam?.RoleId ?? 0;
		if (num <= 0)
		{
			ItemDataList.AddRange(bagItems);
			return;
		}
		foreach (SolarSchoolBagItemData bagItem in bagItems)
		{
			if (IsRoleFavorItem(bagItem, num))
			{
				ItemDataList.Add(bagItem);
			}
		}
		foreach (SolarSchoolBagItemData bagItem2 in bagItems)
		{
			if (!IsRoleFavorItem(bagItem2, num))
			{
				ItemDataList.Add(bagItem2);
			}
		}
	}

	private bool IsRoleFavorItem(SolarSchoolBagItemData data, int roleId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolItem config = data.Config;
		return Array.IndexOf(config.GetFavorRoleListArray(), roleId) >= 0;
	}

	private int FindItemIndex(int itemId)
	{
		int num = IndexOfItem(itemId);
		if (num < 0)
		{
			return 0;
		}
		return num;
	}

	private int IndexOfItem(int itemId)
	{
		for (int i = 0; i < ItemDataList.Count; i++)
		{
			if (ItemDataList[i].ItemId == itemId)
			{
				return i;
			}
		}
		return -1;
	}

	private SolarSchoolBagItemGrid CreateItemGrid()
	{
		return new SolarSchoolBagItemGrid
		{
			ClickCallback = RefreshDetail,
			GiftRoleId = (GiftParam?.RoleId ?? 0)
		};
	}

	private SolarSchoolBagAttrItem CreateAttrItem()
	{
		return new SolarSchoolBagAttrItem();
	}

	private SolarSchoolBagRoleItem CreateRoleItem()
	{
		return new SolarSchoolBagRoleItem();
	}

	private void RefreshDetail(SolarSchoolBagItemData data)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		SelectedItemId = data.ItemId;
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(8);
		SolarSchoolItem config = data.Config;
		instance.SetLocalTextNew(text, config.Name);
		SolarSchoolGamePlayModel instance2 = SolarSchoolGamePlayModel.Instance;
		AttrDataList.Clear();
		foreach (var (attr, delta) in instance2.GetItemAttrDeltas(data.Config))
		{
			AttrDataList.Add(new SolarSchoolAttrDeltaItemData(attr, delta));
		}
		bool flag = AttrDataList.Count > 0;
		GenericLayout<SolarSchoolBagAttrItem, SolarSchoolAttrDeltaItemData>? attrLayout = AttrLayout;
		if (attrLayout != null)
		{
			UUIItem? rootUiItem = attrLayout.GetRootUiItem();
			if (rootUiItem != null)
			{
				rootUiItem.SetUIActive(flag);
			}
		}
		if (flag)
		{
			AttrLayout?.RefreshByData(AttrDataList);
		}
		config = data.Config;
		bool flag2 = !string.IsNullOrEmpty(config.Desc);
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		if (flag2)
		{
			LguiUtil instance3 = LguiUtil.Instance;
			UUIText? text2 = GetText(12);
			config = data.Config;
			instance3.SetLocalTextNew(text2, config.Desc);
		}
		RefreshRolePreference(data);
		LguiUtil.Instance.SetLocalTextNew(GetText(17), "SolarSchool_BagNum", new _003C_003Ez__ReadOnlySingleElementList<object>(data.Count));
		bool uIActive = GiftParam != null || instance2.CanUseItem(data.ItemId);
		UUIItem? item2 = GetItem(18);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
	}

	private void RefreshRolePreference(SolarSchoolBagItemData data)
	{
		FavorRoleIdList.Clear();
		CollectFavorRoles(data.ItemId);
		bool flag = FavorRoleIdList.Count > 0;
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			RoleLayout?.RefreshByData(FavorRoleIdList);
		}
	}

	private void CollectFavorRoles(int itemId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable item = SolarSchoolConfig.Instance.GetItem(itemId);
		if (item.HasValue)
		{
			List<int> favorRoleIdList = FavorRoleIdList;
			SolarSchoolItem value = item.Value;
			favorRoleIdList.AddRange(value.GetFavorRoleListArray());
		}
	}

	private void OnUseClick()
	{
		if (!IsRefreshingAfterUse && SelectedItemId > 0 && !UsedUpItemIds.Contains(SelectedItemId))
		{
			int num = (UsingItemId = SelectedItemId);
			bool num2;
			if (GiftParam != null)
			{
				Func<int, int>? onGiftSelected = GiftParam.OnGiftSelected;
				num2 = onGiftSelected != null && onGiftSelected(num) > 0;
			}
			else
			{
				num2 = SolarSchoolGamePlayModel.Instance.UseItem(num);
			}
			UsingItemId = 0;
			if (num2)
			{
				OnItemUsed(num);
			}
		}
	}

	private void OnAttrChanged(ESolarSchoolSecondAttr attr)
	{
		AttrPanel?.RefreshAttr();
	}

	private void OnItemChanged(int itemId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (UsingItemId <= 0 && PlayingUseSequenceCount <= 0)
		{
			UniTaskExtensions.Forget(RefreshItemListAsync());
		}
	}

	private void OnItemUsed(int itemId)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		int num = IndexOfItem(itemId);
		int itemCount = SolarSchoolGamePlayModel.Instance.InventoryData.GetItemCount(itemId);
		if (itemCount > 0)
		{
			UpdateItemCount(num, itemCount);
			return;
		}
		UsedUpItemIds.Add(itemId);
		SolarSchoolBagItemGrid solarSchoolBagItemGrid = ItemScroll?.UnsafeGetGridProxy(num);
		SelectNextItem(num);
		if (solarSchoolBagItemGrid == null)
		{
			if (PlayingUseSequenceCount == 0)
			{
				UniTaskExtensions.Forget(RefreshAfterUsedUpAsync());
			}
			return;
		}
		if (!solarSchoolBagItemGrid.IsPlayingUsedSequence)
		{
			PlayingUseSequenceCount++;
		}
		solarSchoolBagItemGrid.PlayUsedSequence();
	}

	private void UpdateItemCount(int index, int count)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolBagItemData solarSchoolBagItemData = new SolarSchoolBagItemData(ItemDataList[index].Config, count);
		ItemDataList[index] = solarSchoolBagItemData;
		ItemScroll.UpdateData(ItemDataList);
		RefreshDetail(solarSchoolBagItemData);
	}

	private void SelectNextItem(int fromIndex)
	{
		for (int i = fromIndex + 1; i < ItemDataList.Count; i++)
		{
			if (!UsedUpItemIds.Contains(ItemDataList[i].ItemId))
			{
				SelectItem(i);
				return;
			}
		}
		for (int num = fromIndex - 1; num >= 0; num--)
		{
			if (!UsedUpItemIds.Contains(ItemDataList[num].ItemId))
			{
				SelectItem(num);
				return;
			}
		}
		SelectedItemId = 0;
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void SelectItem(int index)
	{
		ItemScroll.SelectGridProxy(index);
		RefreshDetail(ItemDataList[index]);
	}

	private void OnGridSequenceClose()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (PlayingUseSequenceCount > 0)
		{
			PlayingUseSequenceCount--;
			if (PlayingUseSequenceCount == 0)
			{
				UniTaskExtensions.Forget(RefreshAfterUsedUpAsync());
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAfterUsedUpAsync_003Ed__51))]
	private UniTask RefreshAfterUsedUpAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAfterUsedUpAsync_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAfterUsedUpAsync_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
