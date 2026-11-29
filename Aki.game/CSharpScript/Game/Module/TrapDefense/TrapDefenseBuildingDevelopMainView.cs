using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopMainView(UiViewInfo info) : UiViewBase(info)
{
	internal class EChildComponentType
	{
		public const int CaptionItem = 0;

		public const int ItemScroll = 1;

		public const int PanelBuffItemGrid = 2;

		public const int BtnResetAll = 3;

		public const int PanelContentLayout = 4;

		public const int PanelBottomLayout = 5;

		public const int PanelDrag = 6;

		public const int PanelLongPress = 7;

		public const int PanelDragItem = 8;

		public const int SpriteBar = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitDragItem_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBuildingDevelopMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBuildingDevelopMainView trapDefenseBuildingDevelopMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cf;
				}
				UUIItem? item = trapDefenseBuildingDevelopMainView.GetItem(7);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UUIItem? item2 = trapDefenseBuildingDevelopMainView.GetItem(6);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				if (trapDefenseBuildingDevelopMainView.IsInDungeon)
				{
					trapDefenseBuildingDevelopMainView.DragItem = new TrapDefenseBuildingDevelopNormalDragItem();
					UniTask val2 = trapDefenseBuildingDevelopMainView.DragItem.CreateThenShowByActorAsync(((UActorComponent)trapDefenseBuildingDevelopMainView.GetItem(8)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDragItem_003Ed__43>(ref val, ref this);
						return;
					}
					goto IL_00cf;
				}
				UUIItem? item3 = trapDefenseBuildingDevelopMainView.GetItem(8);
				if (item3 != null)
				{
					item3.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_00cf:
				val.GetResult();
				trapDefenseBuildingDevelopMainView.DragItem.SetUiActive(visibility: false);
				trapDefenseBuildingDevelopMainView.DragLogic = new CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData>(trapDefenseBuildingDevelopMainView.DragItem.GetRootItem(), trapDefenseBuildingDevelopMainView.DragItem.GetDraggableComp(), -1, trapDefenseBuildingDevelopMainView.CreateDragDataItem);
				end_IL_000e:;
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
	private struct _003COnBeforeStartAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBuildingDevelopMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBuildingDevelopMainView trapDefenseBuildingDevelopMainView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					ITrapDefenseDevelopOpenParam trapDefenseDevelopOpenParam = trapDefenseBuildingDevelopMainView.OpenParam as ITrapDefenseDevelopOpenParam;
					trapDefenseBuildingDevelopMainView.IsInDungeon = trapDefenseDevelopOpenParam.IsInDungeon;
					TrapDefenseModel.Instance.ViewModelBuildingDevelop.SetCurRecommendLevel(trapDefenseDevelopOpenParam.LevelData);
					TrapDefenseModel.Instance.ViewModelBuildingDevelop.SetIsInDungeon(trapDefenseBuildingDevelopMainView.IsInDungeon);
					trapDefenseBuildingDevelopMainView.DetailInfo = new TrapDefenseBuildingDevelopDetailItem(trapDefenseBuildingDevelopMainView.IsInDungeon, trapDefenseBuildingDevelopMainView);
					val2 = trapDefenseBuildingDevelopMainView.DetailInfo.CreateThenShowByActorAsync(((UActorComponent)trapDefenseBuildingDevelopMainView.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_00e3;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0166;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f7;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01f7:
					val.GetResult();
					trapDefenseBuildingDevelopMainView.CostBtn.RefreshAddButtonActive();
					goto IL_0209;
					IL_00e3:
					val.GetResult();
					trapDefenseBuildingDevelopMainView.BottomItem = new TrapDefenseBuildingDevelopBottomItem(trapDefenseBuildingDevelopMainView.IsInDungeon);
					val2 = trapDefenseBuildingDevelopMainView.BottomItem.CreateThenShowByActorAsync(((UActorComponent)trapDefenseBuildingDevelopMainView.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_0166;
					IL_0209:
					val2 = trapDefenseBuildingDevelopMainView.InitDragItem();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val, ref this);
						return;
					}
					break;
					IL_0166:
					val.GetResult();
					trapDefenseBuildingDevelopMainView.InitTabComponent();
					if (!trapDefenseBuildingDevelopMainView.IsInDungeon)
					{
						trapDefenseBuildingDevelopMainView.CostBtn = new CommonCurrencyItem();
						val2 = trapDefenseBuildingDevelopMainView.CostBtn.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem", trapDefenseBuildingDevelopMainView.TabComponent.GetCostContent());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_01f7;
					}
					goto IL_0209;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshTabListAsync_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBuildingDevelopMainView _003C_003E4__this;

		private bool _003CisTabChanged_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBuildingDevelopMainView trapDefenseBuildingDevelopMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<ITrapDefenseBuildingDevelopTabData> tabList = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetTabList();
					_003CisTabChanged_003E5__2 = trapDefenseBuildingDevelopMainView.TabDataList.Count != tabList.Count;
					trapDefenseBuildingDevelopMainView.TabDataList = tabList;
					List<CommonTabItemData> tabItemData = trapDefenseBuildingDevelopMainView.GetTabItemData(trapDefenseBuildingDevelopMainView.TabDataList);
					UniTask val = trapDefenseBuildingDevelopMainView.TabComponent.RefreshTabItemAsync(tabItemData, _003CisTabChanged_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTabListAsync_003Ed__78>(ref val2, ref this);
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
				if (_003CisTabChanged_003E5__2)
				{
					int index = 0;
					if (trapDefenseBuildingDevelopMainView.CurSelectIndex != 0)
					{
						for (int i = 0; i < trapDefenseBuildingDevelopMainView.TabDataList.Count; i++)
						{
							if (trapDefenseBuildingDevelopMainView.TabDataList[i].TabType == (ETrapDefenseBuildingDevelopTab)trapDefenseBuildingDevelopMainView.CurSelectIndex)
							{
								index = i;
								break;
							}
						}
					}
					trapDefenseBuildingDevelopMainView.TabComponent.SelectToggleByIndex(index, bIgnored: true);
				}
				else
				{
					trapDefenseBuildingDevelopMainView.ToggleCallBack(trapDefenseBuildingDevelopMainView.CurSelectIndex);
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

	internal const int INVALID_INDEX = 999;

	internal const int HELP_ID = 403;

	protected TabComponentWithCaptionItem<CommonTabItem> TabComponent;

	private CommonCurrencyItem CostBtn;

	protected GenericScrollViewNew<TrapDefenseBuildingDevelopTypeItem, TrapDefenseBuildingTypeData> ScrollView;

	protected TrapDefenseBuildingDevelopBottomItem BottomItem;

	private double LastClickTime;

	protected bool IsInDungeon;

	private int CurSelectIndex;

	private TrapDefenseBuildingDevelopItemData CurSelectedData;

	protected List<ITrapDefenseBuildingDevelopTabData> TabDataList = new List<ITrapDefenseBuildingDevelopTabData>();

	protected Dictionary<ETrapDefenseBuildingDevelopTab, List<TrapDefenseBuildingTypeData>> DataListMap = new Dictionary<ETrapDefenseBuildingDevelopTab, List<TrapDefenseBuildingTypeData>>();

	protected TrapDefenseBuildingDevelopDetailItem DetailInfo;

	private float PressTime;

	private float FillPressTime;

	private bool CheckState;

	private bool AfterLongPressState;

	private float OnPressPositionX;

	private float OnPressPositionY;

	private float LongPressItemAlpha;

	private int DragClickTick = -1;

	private int CheckPointerUpTick = -1;

	private float LongPressTime;

	private float BeforeLongPressTime;

	private float ScrollerMoveDistance;

	protected TrapDefenseBuildingDevelopNormalDragItem DragItem;

	protected List<TrapDefenseBuildingDevelopBottomInfoItem> BottomItemList = new List<TrapDefenseBuildingDevelopBottomInfoItem>();

	private CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData> DragLogic;

	private List<CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData>> BottomDragLogic = new List<CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData>>();

	private TrapDefenseBuildingDevelopTypeGridItem CurrentPressItem;

	protected int CurrentDragIndex = -1;

	protected int CurrentSelectedBottomIndex;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickReset));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__35))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		ScrollView = new GenericScrollViewNew<TrapDefenseBuildingDevelopTypeItem, TrapDefenseBuildingTypeData>(GetScrollViewWithScrollbar(1), CreateItemGrid);
		CreateTabListData();
		LongPressTime = TrapDefenseConfig.Instance.GetScrollerPressTime();
		ScrollerMoveDistance = TrapDefenseConfig.Instance.GetScrollerMoveDistance();
		BeforeLongPressTime = TrapDefenseConfig.Instance.GetBeforeScrollerLongPressTime();
		bool uIActive = !IsInDungeon && TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetCanAllReset();
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
		if (IsInDungeon)
		{
			BottomDragLogic = BottomItem.InitBottomDragLogic();
			BottomItemList = BottomItem.InitBottomDragItem();
			for (int i = 0; i < BottomDragLogic.Count; i++)
			{
				CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData> commonDragItemLogic = BottomDragLogic[i];
				TrapDefenseBuildingDevelopBottomInfoItem trapDefenseBuildingDevelopBottomInfoItem = BottomItemList[i];
				commonDragItemLogic.SetOnDragAnimationStartFunction(trapDefenseBuildingDevelopBottomInfoItem.OnDragBegin);
				commonDragItemLogic.SetOnDragAnimationEndFunction(trapDefenseBuildingDevelopBottomInfoItem.OnDragEnd);
				commonDragItemLogic.SetOnOverlayCallBack(trapDefenseBuildingDevelopBottomInfoItem.OnItemOverlay);
				commonDragItemLogic.SetOnUnOverlayCallBack(trapDefenseBuildingDevelopBottomInfoItem.OnItemUnOverlay);
				commonDragItemLogic.SetMoveToScrollViewCallBack(trapDefenseBuildingDevelopBottomInfoItem.OnScrollToScrollViewEvent);
				commonDragItemLogic.SetRemoveFromScrollViewCallBack(trapDefenseBuildingDevelopBottomInfoItem.OnRemoveFromScrollViewEvent);
			}
			foreach (CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData> item in BottomDragLogic)
			{
				item.SetOnClickCallBack(OnClickAndRefreshView);
				item.SetOnClickFailCallBack(OnClickFail);
				item.SetDragCheckItem(BottomDragLogic);
				item.SetDragSuccessCallBack(OnDragEndCallBack);
				item.SetPointerDownCallBack(OnStartDragCallBack);
				item.SetOnBeginDragCall(OnBeginDrag);
				item.SetEndDragWhenOnScrollViewCallBack(OnMoveToScrollViewDragEndCallBack);
			}
			DragLogic?.SetDragCheckItem(BottomDragLogic);
			ITrapDefenseDevelopOpenParam trapDefenseDevelopOpenParam = OpenParam as ITrapDefenseDevelopOpenParam;
			if (TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetSlotData()[trapDefenseDevelopOpenParam.SelectedIndex].GetSlotData() == null)
			{
				SetCurrentSelectBottomIndex(trapDefenseDevelopOpenParam.SelectedIndex);
			}
			else
			{
				SetCurrentSelectBottomIndex(TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetFirstEmptySlot()?.GetIndex() ?? trapDefenseDevelopOpenParam.SelectedIndex);
			}
		}
		EventSystem.Instance.Emit(EEventName.TrapDefenseBuildingDevelopMainViewStart, IsInDungeon);
	}

	protected override void OnAfterShow()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		foreach (CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData> item in BottomDragLogic)
		{
			item.SetScrollViewItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetScrollViewWithScrollbar(1)).RootUIComp));
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<TrapDefenseBuildingDevelopItemData>(EEventName.TrapDefenseBuildingDevelopSelectUpdate, OnClickItem);
		EventSystem.Instance.Add<TrapDefenseBuildingDevelopItemData>(EEventName.TrapDefenseBuildingBottomSelectUpdate, OnBottomClick);
		EventSystem.Instance.Add<TrapDefenseBuildingDevelopItemData>(EEventName.TrapDefenseBuildingPreviewSelectUpdate, OnPreviewClick);
		EventSystem.Instance.Add<TrapDefenseBuildingDevelopItemData>(EEventName.TrapDefenseOnDevelopUpdate, OnDataUpdate);
		EventSystem.Instance.Add(EEventName.TrapDefenseOnDevelopResetAll, (Action)OnResetAll);
		EventSystem.Instance.Add(EEventName.TrapDefenseOnSlotUpdate, (Action)OnUpdateSlot);
		EventSystem.Instance.Add(EEventName.TrapDefenseLevelUpPointUpdate, (Action)RefreshCurrency);
		EventSystem.Instance.Add(EEventName.TrapDefenseOnBranchUpdate, (Action)OnOrganNetUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<TrapDefenseBuildingDevelopItemData>(EEventName.TrapDefenseBuildingDevelopSelectUpdate, OnClickItem);
		EventSystem.Instance.Remove<TrapDefenseBuildingDevelopItemData>(EEventName.TrapDefenseBuildingBottomSelectUpdate, OnBottomClick);
		EventSystem.Instance.Remove<TrapDefenseBuildingDevelopItemData>(EEventName.TrapDefenseBuildingPreviewSelectUpdate, OnPreviewClick);
		EventSystem.Instance.Remove<TrapDefenseBuildingDevelopItemData>(EEventName.TrapDefenseOnDevelopUpdate, OnDataUpdate);
		EventSystem.Instance.Remove(EEventName.TrapDefenseOnDevelopResetAll, (Action)OnResetAll);
		EventSystem.Instance.Remove(EEventName.TrapDefenseOnSlotUpdate, (Action)OnUpdateSlot);
		EventSystem.Instance.Remove(EEventName.TrapDefenseLevelUpPointUpdate, (Action)RefreshCurrency);
		EventSystem.Instance.Remove(EEventName.TrapDefenseOnBranchUpdate, (Action)OnOrganNetUpdate);
	}

	protected override void OnBeforeShow()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RefreshCurrency();
		RefreshTabListAsync();
	}

	protected override void OnBeforeDestroy()
	{
		TrapDefenseModel.Instance.ViewModelBuildingDevelop.SetCurRecommendLevel(null);
		ClearDragClickTick();
		ClearCheckPointerUpTick();
		TabComponent = null;
		DetailInfo = null;
		BottomItem = null;
		if (IsInDungeon)
		{
			TrapDefenseController.Instance.RefreshTrapDefenseMainView();
		}
	}

	protected void InitTabComponent()
	{
		TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(GetItem(0), new CommonTabComponentData<CommonTabItem>(ProxyCreate, ToggleCallBack, GetCommonData), OnCloseClicked);
		LastClickTime = 0.0;
		TabComponent.SetCanChange(CanToggleChange);
		TabComponent.SetHelpButtonShowState(state: true);
		TabComponent.SetHelpButtonCallBack(() =>
		{
			HelpController.Instance.OpenHelpById(403);
		});
	}

	[AsyncStateMachine(typeof(_003CInitDragItem_003Ed__43))]
	protected UniTask InitDragItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDragItem_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDragItem_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnGridPointerDown(TrapDefenseBuildingDevelopTypeGridItem item, TrapDefenseBuildingDevelopItemData data)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (IsInDungeon)
		{
			ClearDragClickTick();
			PressTime = 0f;
			FillPressTime = 0f;
			CheckState = true;
			CurrentPressItem = item;
			FVector worldPointInPlane = LguiEventSystemManager.Instance.GetPointerEventData(0).GetWorldPointInPlane();
			OnPressPositionX = worldPointInPlane.X;
			OnPressPositionY = worldPointInPlane.Z;
			AfterLongPressState = false;
			DragItem.UpdateItem(data);
			DragLogic.Refresh(data);
			SetPressItemShowState(isShow: true);
			SetPressItemAlpha(0f);
			SetBarAmount(0f);
			DragClickTick = TickSystem.Instance.Add((Action<float>)OnDragTick, "TrapDefenseDevelopDragTick", (ETickingGroup)0, true, 0, true).Id;
		}
	}

	private void OnGridPointerUp(TrapDefenseBuildingDevelopTypeGridItem item, TrapDefenseBuildingDevelopItemData data)
	{
		if (IsInDungeon)
		{
			ClearDragClickTick();
			((ULGUIBehaviour)GetScrollViewWithScrollbar(1)).SetEnable(true);
			DragLogic?.ClearStayingItem();
			DragItem.SetUiActive(visibility: false);
			SetPressItemShowState(isShow: false);
			CurrentDragIndex = 999;
			if (item == null && data == null)
			{
				ResetPosition();
			}
		}
	}

	private void RefreshLongPressItemPosition()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		Nullable pointerEventDataPosition = LguiEventSystemManager.Instance.GetPointerEventDataPosition(0);
		Vector2D val = Vector2D.Create((double)pointerEventDataPosition.Value.X, (double)pointerEventDataPosition.Value.Y);
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		FVector2D val2 = val.ToUeVector2D(false);
		val.FromUeVector2D((IVector2D)(object)canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val2));
		float num = TrapDefenseConfig.Instance.GetScrollerOffsetX() * (float)TrapDefenseConfig.Instance.GetScrollerOffsetXDir();
		float num2 = TrapDefenseConfig.Instance.GetScrollerOffsetY() * (float)TrapDefenseConfig.Instance.GetScrollerOffsetYDir();
		double num3 = val.X + (double)num;
		double num4 = val.Y + (double)num2;
		UUIItem? item = GetItem(7);
		FVector val3 = new FVector((float)num3, (float)num4, 0f);
		item.SetLGUISpaceAbsolutePosition(ref val3);
	}

	private void ClearDragClickTick()
	{
		if (DragClickTick != -1)
		{
			TickSystem.Instance.Remove(DragClickTick);
			DragClickTick = -1;
		}
	}

	private void SetPressItemShowState(bool isShow)
	{
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(isShow);
		}
	}

	private void SetPressItemAlpha(float alpha)
	{
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetAlpha(alpha);
		}
		LongPressItemAlpha = alpha;
	}

	private void SetBarAmount(float value)
	{
		UUISprite? sprite = GetSprite(9);
		if (sprite != null)
		{
			sprite.SetFillAmount(value);
		}
	}

	private void OnDragTick(float _)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInDungeon)
		{
			ClearDragClickTick();
			return;
		}
		PressTime += Time.Instance.DeltaTime;
		if (AfterLongPressState)
		{
			DragLogic.TickCheckDrag();
		}
		if (!CheckState)
		{
			return;
		}
		if (PressTime > BeforeLongPressTime && LongPressItemAlpha == 0f)
		{
			RefreshLongPressItemPosition();
			SetPressItemAlpha(1f);
			FillPressTime = 0f;
		}
		if (LongPressItemAlpha > 0f)
		{
			FillPressTime += Time.Instance.DeltaTime;
		}
		if (CurrentPressItem != null)
		{
			FVector worldPointInPlane = LguiEventSystemManager.Instance.GetPointerEventData(0).GetWorldPointInPlane();
			float value = OnPressPositionX - worldPointInPlane.X;
			float value2 = OnPressPositionY - worldPointInPlane.Z;
			if (Math.Abs(value) + Math.Abs(value2) > ScrollerMoveDistance)
			{
				SetPressItemShowState(isShow: false);
				CheckState = false;
			}
		}
		if (FillPressTime > LongPressTime)
		{
			((ULGUIBehaviour)GetScrollViewWithScrollbar(1)).SetEnable(false);
			SetPressItemShowState(isShow: false);
			AudioSystem.Instance.PostEvent("play_ui_tafang_switch_mecha_drag");
			CheckState = false;
			AfterLongPressState = true;
			DragItem.SetUiActive(visibility: true);
			DragLogic.StartDragState();
			DragLogic.SetItemToPointerPosition();
			OnStartDragCallBack(0);
			DragLogic.SetDragItemHierarchyMax();
			CheckPointerUpTick = TickSystem.Instance.Add((Action<float>)CheckPointerItemMove, "TrapDefenseDevelopDragTick", (ETickingGroup)0, true, 0, true).Id;
		}
		else
		{
			SetBarAmount(FillPressTime / LongPressTime);
		}
	}

	private void CheckPointerItemMove(float _)
	{
		bool flag = LguiEventSystemManager.Instance.IsPressComponentIsValid(0);
		bool flag2 = LguiEventSystemManager.Instance.IsNowTriggerPressed(0);
		TrapDefenseBuildingDevelopDragDataItem stayingItem = DragLogic.GetStayingItem();
		if (!flag && !flag2)
		{
			if (stayingItem == null)
			{
				OnGridPointerUp(null, null);
			}
			else
			{
				OnDragEndCallBack(DragLogic.GetItem(), DragLogic.GetStayingItem(), _: false);
				OnGridPointerUp(null, null);
			}
			ClearCheckPointerUpTick();
		}
	}

	private void ClearCheckPointerUpTick()
	{
		if (CheckPointerUpTick != -1)
		{
			TickSystem.Instance.Remove(CheckPointerUpTick);
			CheckPointerUpTick = -1;
		}
	}

	protected void OnBeginDrag(int index)
	{
		foreach (CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData> item in BottomDragLogic)
		{
			item.StartDragState();
		}
		foreach (CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData> item2 in BottomDragLogic)
		{
			if (TrapDefenseModel.Instance.ViewModelBuildingDevelop.CheckIfCurrentDragIndex(item2.GetCurrentIndex()))
			{
				item2.SetDragItemHierarchyMax();
			}
		}
		BottomDragLogic[index].SetItemToPointerPosition();
		CurrentDragIndex = index;
	}

	protected void OnDragEndCallBack(TrapDefenseBuildingDevelopDragDataItem self, TrapDefenseBuildingDevelopDragDataItem target, bool _)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (target == null)
		{
			ResetPosition();
			return;
		}
		int currentIndex = target.GetCurrentIndex();
		AudioSystem.Instance.PostEvent("play_ui_tafang_switch_mecha_equip");
		if (self.GetCurrentIndex() == -1)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			ResetPosition();
			List<TrapDefenseBuildingSlotData> slotData = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetSlotData();
			if (self.GetCurrentData() == slotData[currentIndex].GetSlotData())
			{
				return;
			}
		}
		UniTaskExtensions.ContinueWith(TrapDefenseModel.Instance.ViewModelBuildingDevelop.EquipOrgan(currentIndex, self.GetCurrentData()), (Action)(() =>
		{
			ResetPosition();
			UUIItem? item2 = GetItem(6);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}));
	}

	private void OnMoveToScrollViewDragEndCallBack(int index, TrapDefenseBuildingDevelopItemData data)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		PressTime = 0f;
		CurrentDragIndex = 999;
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UniTaskExtensions.ContinueWith(TrapDefenseModel.Instance.ViewModelBuildingDevelop.EquipOrgan(index, data), (Action)(() =>
		{
			ResetPosition();
			BottomItemList[index].ResetPosition();
		}));
	}

	protected void OnStartDragCallBack(int _)
	{
		GetItem(6).SetUIActive(true);
		foreach (CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData> item in BottomDragLogic)
		{
			item.StartClickCheckTimer();
		}
	}

	protected void OnClickAndRefreshView(int index)
	{
		GetItem(6).SetUIActive(false);
		if (CurrentSelectedBottomIndex != index)
		{
			AudioSystem.Instance.PostEvent("play_ui_tafang_switch_mecha_click");
		}
		SetCurrentSelectBottomIndex(index);
	}

	private void SetCurrentSelectBottomIndex(int index)
	{
		if (CurrentSelectedBottomIndex != index)
		{
			CurrentSelectedBottomIndex = index;
			BottomItemList[CurrentSelectedBottomIndex].OnClickedItem();
			for (int i = 0; i < BottomItemList.Count; i++)
			{
				BottomItemList[i].SetSelected(CurrentSelectedBottomIndex == i);
			}
		}
	}

	protected void OnClickFail(int index)
	{
		ResetPosition();
	}

	private void ResetPosition(bool playBackToStartPositionAnimation = true)
	{
		foreach (CommonDragItemLogic<TrapDefenseBuildingDevelopDragDataItem, TrapDefenseBuildingDevelopItemData> item in BottomDragLogic)
		{
			item.ResetPosition();
			item.SetActive(state: true);
		}
		foreach (TrapDefenseBuildingDevelopBottomInfoItem bottomItem in BottomItemList)
		{
			bottomItem.ResetPosition();
		}
		GetItem(6).SetUIActive(false);
	}

	protected void UpdateDetail(TrapDefenseBuildingDevelopItemData data, bool needAnim = true)
	{
		if (needAnim)
		{
			PlaySequence("Switch");
		}
		DetailInfo.UpdateDetail(data);
	}

	private void RefreshCurrency()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfig = TrapDefenseConfig.Instance.GetActivityConfig();
		if (activityConfig.HasValue && !IsInDungeon)
		{
			TrapDefenseBaseConfig value = activityConfig.Value;
			int techPointItem = value.TechPointItem;
			int remainPoints = TrapDefenseModel.Instance.ViewModelBuildingDevelop.RemainPoints;
			CostBtn?.RefreshTemp(techPointItem, remainPoints.ToString());
		}
	}

	private void OnOrganNetUpdate()
	{
		UpdateDetail(CurSelectedData);
	}

	private void OnCloseClicked()
	{
		CloseMe();
	}

	protected bool CanToggleChange(int index, bool? _)
	{
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("panel_interval_time");
		if (LastClickTime == 0.0 || Time.Instance.Now - LastClickTime >= (double?)intConfig)
		{
			return true;
		}
		return false;
	}

	private CommonTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		LastClickTime = Time.Instance.Now;
		CurSelectIndex = index;
		List<TrapDefenseBuildingTypeData> dataList = DataListMap[(ETrapDefenseBuildingDevelopTab)index];
		foreach (TrapDefenseBuildingTypeData item in DataListMap[ETrapDefenseBuildingDevelopTab.All])
		{
			item.CurSelectedData = null;
			if (item.TempSelectedData != null)
			{
				CurSelectedData = item.TempSelectedData;
				item.TempSelectedData = null;
			}
		}
		if (CurSelectedData != null)
		{
			bool flag = false;
			foreach (TrapDefenseBuildingTypeData item2 in dataList)
			{
				if (item2.GetDataList().Contains(CurSelectedData))
				{
					item2.CurSelectedData = CurSelectedData;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				CurSelectedData = null;
			}
		}
		if (CurSelectedData == null && IsInDungeon)
		{
			TrapDefenseBuildingDevelopItemData trapDefenseBuildingDevelopItemData = BottomItem.CheckCurSlotEmpty();
			if (trapDefenseBuildingDevelopItemData != null)
			{
				foreach (TrapDefenseBuildingTypeData item3 in dataList)
				{
					if (item3.GetDataList().Contains(trapDefenseBuildingDevelopItemData))
					{
						item3.CurSelectedData = trapDefenseBuildingDevelopItemData;
						SetCurSelectedData(trapDefenseBuildingDevelopItemData);
					}
				}
			}
		}
		if (CurSelectedData == null)
		{
			TrapDefenseBuildingDevelopItemData curSelectedData = dataList[0].GetDataList()[0];
			SetCurSelectedData(curSelectedData);
		}
		ScrollView?.RefreshByData(dataList, () =>
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Expected Obj, but got Unknown
			TrapDefenseBuildingDevelopTypeItem selectedTab = null;
			List<TrapDefenseBuildingDevelopTypeItem> scrollItemList = ScrollView.GetScrollItemList();
			for (int i = 0; i < scrollItemList.Count; i++)
			{
				TrapDefenseBuildingDevelopTypeItem trapDefenseBuildingDevelopTypeItem = scrollItemList[i];
				TrapDefenseBuildingTypeData trapDefenseBuildingTypeData = dataList[i];
				trapDefenseBuildingDevelopTypeItem.SetInitSelect();
				trapDefenseBuildingDevelopTypeItem.SetScrollParent(null);
				if (trapDefenseBuildingTypeData.CurSelectedData != null)
				{
					selectedTab = trapDefenseBuildingDevelopTypeItem;
				}
			}
			if (selectedTab != null)
			{
				if (!selectedTab.GetChildRefreshed())
				{
					selectedTab.SetScrollParent(GetScrollViewWithScrollbar(1));
				}
				else
				{
					TTimerAction val2 = default;
					TimerSystem.Instance.Next((TTimerAction)((float _) =>
					{
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						//IL_001c: Unknown result type (might be due to invalid IL or missing references)
						//IL_001e: Expected Obj, but got Unknown
						//IL_0023: Expected Obj, but got Unknown
						TimerSystemInstance instance = TimerSystem.Instance;
						TTimerAction val = val2;
						if (val == null)
						{
							val2 = (float num) =>
							{
								//IL_0002: Unknown result type (might be due to invalid IL or missing references)
								FVector2D val4 = new FVector2D();
								GetScrollViewWithScrollbar(1).ScrollToTop(ref val4, selectedTab.GetRootItem(), false);
							};
							TTimerAction val3 = val2;
							val2 = val2;
							val = val3;
						}
						instance.Next(val, (Stat)null, (string)null);
					}), (Stat)null, (string)null);
				}
			}
		}, playGridAnim: true);
		UpdateDetail(CurSelectedData);
	}

	private CommonTabData GetCommonData(int index)
	{
		ITrapDefenseBuildingDevelopTabData trapDefenseBuildingDevelopTabData = TabDataList[index];
		return new CommonTabData(trapDefenseBuildingDevelopTabData.Icon, new CommonTabTitleData(trapDefenseBuildingDevelopTabData.TabName));
	}

	private void OnClickItem(TrapDefenseBuildingDevelopItemData data)
	{
		List<TrapDefenseBuildingDevelopTypeItem> scrollItemList = ScrollView.GetScrollItemList();
		SetCurSelectedData(data);
		foreach (TrapDefenseBuildingDevelopTypeItem item in scrollItemList)
		{
			item.CheckSelectedIsInTypeItem(data);
		}
		UpdateDetail(data);
		if (IsInDungeon)
		{
			BottomItem.SetMenuSelectedData(data);
		}
	}

	private void OnBottomClick(TrapDefenseBuildingDevelopItemData data)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		List<TrapDefenseBuildingDevelopTypeItem> scrollItemList = ScrollView.GetScrollItemList();
		SetCurSelectedData(null);
		bool flag = false;
		foreach (TrapDefenseBuildingDevelopTypeItem item in scrollItemList)
		{
			if (item.CheckBottomItemIsInTypeItem(data))
			{
				flag = true;
				FVector2D val = new FVector2D();
				GetScrollViewWithScrollbar(1).ScrollToTop(ref val, item.GetRootItem(), false);
				SetCurSelectedData(data);
			}
		}
		BottomItem.SetMenuSelectedData(data);
		if (!flag)
		{
			SetCurSelectedData(data);
			TabComponent?.SelectToggleByIndex(0, bIgnored: true);
		}
		else
		{
			UpdateDetail(data);
		}
	}

	private void OnPreviewClick(TrapDefenseBuildingDevelopItemData data)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		List<TrapDefenseBuildingDevelopTypeItem> scrollItemList = ScrollView.GetScrollItemList();
		SetCurSelectedData(null);
		foreach (TrapDefenseBuildingDevelopTypeItem item in scrollItemList)
		{
			if (item.CheckBottomItemIsInTypeItem(data))
			{
				FVector2D val = new FVector2D();
				GetScrollViewWithScrollbar(1).ScrollToTop(ref val, item.GetRootItem(), false);
				SetCurSelectedData(data);
				break;
			}
		}
		UpdateDetail(data, needAnim: false);
	}

	private void OnDataUpdate(TrapDefenseBuildingDevelopItemData data)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		List<TrapDefenseBuildingTypeData> data2 = DataListMap[(ETrapDefenseBuildingDevelopTab)CurSelectIndex];
		SetCurSelectedData(data);
		ScrollView?.RefreshByData(data2, () =>
		{
			foreach (TrapDefenseBuildingDevelopTypeItem scrollItem in ScrollView.GetScrollItemList())
			{
				scrollItem.SetInitSelect();
			}
		}, playGridAnim: true);
		bool uIActive = !IsInDungeon && TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetCanAllReset();
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
		UpdateDetail(data);
	}

	private void OnResetAll()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		List<TrapDefenseBuildingTypeData> data = DataListMap[(ETrapDefenseBuildingDevelopTab)CurSelectIndex];
		ScrollView?.RefreshByData(data, () =>
		{
			foreach (TrapDefenseBuildingDevelopTypeItem scrollItem in ScrollView.GetScrollItemList())
			{
				scrollItem.SetInitSelect();
			}
		}, playGridAnim: true);
		UpdateDetail(CurSelectedData);
		bool uIActive = !IsInDungeon && TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetCanAllReset();
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	private void OnUpdateSlot()
	{
		BottomItem.UpdateSlot();
		foreach (TrapDefenseBuildingDevelopTypeItem scrollItem in ScrollView.GetScrollItemList())
		{
			scrollItem.UpdateEquipped();
		}
		TrapDefenseBuildingSlotData firstEmptySlot = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetFirstEmptySlot();
		if (firstEmptySlot != null)
		{
			SetCurrentSelectBottomIndex(firstEmptySlot.GetIndex());
		}
		BottomItem.UpdateEquipTxt();
	}

	private TrapDefenseBuildingDevelopTypeItem CreateItemGrid()
	{
		return new TrapDefenseBuildingDevelopTypeItem
		{
			OnPointerDownCb = OnGridPointerDown,
			OnPointerUpCb = OnGridPointerUp
		};
	}

	private void OnClickReset()
	{
		if (!IsInDungeon)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.TrapDefenseOrganResetAll);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				TrapDefenseController.Instance.RequestTrapDefenseDevelopReset();
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshTabListAsync_003Ed__78))]
	private UniTask RefreshTabListAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTabListAsync_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTabListAsync_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<CommonTabItemData> GetTabItemData(List<ITrapDefenseBuildingDevelopTabData> tabData)
	{
		int count = tabData.Count;
		List<CommonTabItemData> list = TabComponent.CreateTabItemDataByLength(count);
		if (!IsInDungeon)
		{
			for (int i = 0; i < count; i++)
			{
				ITrapDefenseBuildingDevelopTabData trapDefenseBuildingDevelopTabData = tabData[i];
				if (trapDefenseBuildingDevelopTabData != null)
				{
					list[i].RedDotName = trapDefenseBuildingDevelopTabData.RedDot;
					list[i].NeedUnBindAllRedDot = false;
				}
			}
		}
		return list;
	}

	private void CreateTabListData()
	{
		List<List<TrapDefenseBuildingDevelopItemData>> haveList = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetHaveList();
		List<TrapDefenseBuildingTypeData> list = new List<TrapDefenseBuildingTypeData>();
		TrapDefenseBuildingTypeData trapDefenseBuildingTypeData = TrapDefenseBuildingTypeData.Create(ETrapDefenseMachineType.Auxiliary, IsInDungeon, haveList[0]);
		if (trapDefenseBuildingTypeData != null)
		{
			list.Add(trapDefenseBuildingTypeData);
		}
		List<TrapDefenseBuildingTypeData> list2 = new List<TrapDefenseBuildingTypeData>();
		TrapDefenseBuildingTypeData trapDefenseBuildingTypeData2 = TrapDefenseBuildingTypeData.Create(ETrapDefenseMachineType.Building, IsInDungeon, haveList[1], ETrapDefensePlacementType.Floor);
		if (trapDefenseBuildingTypeData2 != null)
		{
			list2.Add(trapDefenseBuildingTypeData2);
		}
		TrapDefenseBuildingTypeData trapDefenseBuildingTypeData3 = TrapDefenseBuildingTypeData.Create(ETrapDefenseMachineType.Building, IsInDungeon, haveList[2], ETrapDefensePlacementType.Wall);
		if (trapDefenseBuildingTypeData3 != null)
		{
			list2.Add(trapDefenseBuildingTypeData3);
		}
		TrapDefenseBuildingTypeData trapDefenseBuildingTypeData4 = TrapDefenseBuildingTypeData.Create(ETrapDefenseMachineType.Building, IsInDungeon, haveList[4], ETrapDefensePlacementType.Ceil);
		if (trapDefenseBuildingTypeData4 != null)
		{
			list2.Add(trapDefenseBuildingTypeData4);
		}
		List<TrapDefenseBuildingTypeData> list3 = new List<TrapDefenseBuildingTypeData>();
		list3.AddRange(list2);
		list3.AddRange(list);
		TrapDefenseModel.Instance.ViewModelBuildingDevelop.SetDevelopTab(list3);
		DataListMap[ETrapDefenseBuildingDevelopTab.All] = list3;
		DataListMap[ETrapDefenseBuildingDevelopTab.Auxiliary] = list;
		DataListMap[ETrapDefenseBuildingDevelopTab.Building] = list2;
	}

	private void SetCurSelectedData(TrapDefenseBuildingDevelopItemData data)
	{
		CurSelectedData = data;
		foreach (TrapDefenseBuildingTypeData item in DataListMap[ETrapDefenseBuildingDevelopTab.All])
		{
			if (data == null)
			{
				item.CurSelectedData = null;
			}
			else
			{
				item.CurSelectedData = (item.GetDataList().Contains(data) ? data : null);
			}
		}
	}

	private TrapDefenseBuildingDevelopDragDataItem CreateDragDataItem()
	{
		return new TrapDefenseBuildingDevelopDragDataItem();
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		string text = configParams[0];
		if (text == "MachineGrid")
		{
			if (configParams.Length < 3)
			{
				return null;
			}
			if (!int.TryParse(configParams[1], out var result))
			{
				return null;
			}
			TrapDefenseBuildingDevelopTypeItem trapDefenseBuildingDevelopTypeItem = ScrollView?.GetScrollItemByIndex(result);
			if (trapDefenseBuildingDevelopTypeItem != null)
			{
				UUIItem rootItem = trapDefenseBuildingDevelopTypeItem.GetRootItem();
				ScrollView?.LateScrollTo(rootItem);
				return trapDefenseBuildingDevelopTypeItem.GetGuideUiItemAndUiItemForShowEx(configParams);
			}
		}
		if (text == "FirstLevelTwoGrid")
		{
			foreach (TrapDefenseBuildingDevelopTypeItem scrollItem in ScrollView.GetScrollItemList())
			{
				UUIItem[] guideUiItemAndUiItemForShowEx = scrollItem.GetGuideUiItemAndUiItemForShowEx(configParams);
				if (guideUiItemAndUiItemForShowEx != null)
				{
					ScrollView?.LateScrollTo(scrollItem.GetRootItem());
					return guideUiItemAndUiItemForShowEx;
				}
			}
		}
		return null;
	}
}
