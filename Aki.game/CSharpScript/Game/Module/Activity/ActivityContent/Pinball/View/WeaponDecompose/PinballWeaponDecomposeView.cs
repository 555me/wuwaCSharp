using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.WeaponDecompose;

public class PinballWeaponDecomposeView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponent
	{
		Caption,
		LoopScroll,
		LoopScrollItem,
		SortFilter,
		PnlWeapon,
		TextEmptyTips,
		PnlWeaponAttr,
		PreviewItem,
		TextSelectedCount,
		BtnConfirm,
		AllSelectToggle,
		TextWeaponCount
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballWeaponDecomposeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballWeaponDecomposeView CS_0024_003C_003E8__locals23 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals23.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals23.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals23.OnCloseBtnClick);
					CS_0024_003C_003E8__locals23.PreviewItemView = new PinballItemView();
					CS_0024_003C_003E8__locals23.PreviewItemView.BindOnExtendToggleClicked(CS_0024_003C_003E8__locals23.OnPreviewItemExtendToggleClicked);
					CS_0024_003C_003E8__locals23.PreviewItemView.BindOnCanExecuteChangeCallback(CS_0024_003C_003E8__locals23.OnPreviewItemCanExecuteChange);
					CS_0024_003C_003E8__locals23.BtnConfirm = new ButtonItem();
					CS_0024_003C_003E8__locals23.BtnConfirm?.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals23.OnClickBtnConfirm();
					});
					CS_0024_003C_003E8__locals23.TipsTopView = new PinballWeaponTipsTopView();
					CS_0024_003C_003E8__locals23.AttrView = new PinballWeaponAttrView();
					UniTask val = UniTask.WhenAll(new UniTask[5]
					{
						CS_0024_003C_003E8__locals23.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals23.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals23.PreviewItemView.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals23.GetItem(7)).GetOwner()),
						CS_0024_003C_003E8__locals23.BtnConfirm.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals23.GetItem(9)).GetOwner()),
						CS_0024_003C_003E8__locals23.TipsTopView.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals23.GetItem(4)).GetOwner()),
						CS_0024_003C_003E8__locals23.AttrView.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals23.GetItem(6)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
	private struct _003CRefreshPreviewItemAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballWeaponDecomposeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballWeaponDecomposeView pinballWeaponDecomposeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					LguiUtil.Instance.TrySetLocalTextNew(pinballWeaponDecomposeView.GetText(8), "Pinball_Weapon_Salvage_amount02", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
					{
						pinballWeaponDecomposeView.Selection.Count,
						1000
					}));
					int num2 = 0;
					HashSet<int>.Enumerator enumerator = pinballWeaponDecomposeView.Selection.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							PinballWeaponData weaponDataByIncId = PinballModel.Instance.GetWeaponDataByIncId(current);
							if (weaponDataByIncId != null)
							{
								Nullable pinballWeaponConfigById = PinballConfig.Instance.GetPinballWeaponConfigById(weaponDataByIncId.Id);
								if (!pinballWeaponConfigById.HasValue)
								{
									Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "找不到武器配置", new ReadOnlySpan<(string, object)>(("Id", (object)weaponDataByIncId.Id)));
									continue;
								}
								int num3 = num2;
								PinballWeaponConfig value = pinballWeaponConfigById.Value;
								num2 = num3 + value.FragmentNum;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					pinballWeaponDecomposeView.PreviewItemData.Count = num2;
					PinballItemDataItem data = new PinballItemDataItem
					{
						Type = EPinballItemType.Item,
						Item = pinballWeaponDecomposeView.PreviewItemData
					};
					UniTask val = pinballWeaponDecomposeView.PreviewItemView?.Apply(data) ?? UniTask.CompletedTask;
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPreviewItemAsync_003Ed__25>(ref val2, ref this);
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
	private struct _003CRequestWeaponDecomposeAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballWeaponDecomposeView _003C_003E4__this;

		private Awaiter<PinballWeaponDegradeResponse?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballWeaponDecomposeView pinballWeaponDecomposeView = _003C_003E4__this;
			try
			{
				Awaiter<PinballWeaponDegradeResponse> val;
				if (num != 0)
				{
					val = (ActivityManager.GetActivityController((ActivityType)94) as PinballController).RequestWeaponDecompose(pinballWeaponDecomposeView.Selection).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PinballWeaponDegradeResponse>, _003CRequestWeaponDecomposeAsync_003Ed__28>(ref val, ref this);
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
				InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(89500002, 0);
				TItem tItem = new TItem(itemData, pinballWeaponDecomposeView.PreviewItemData.Count);
				UiManager.Instance.OpenView(EUiViewName.PinballWeaponDecomposeResultView, tItem);
				pinballWeaponDecomposeView.ClearSelection();
				pinballWeaponDecomposeView.CurrentSelectedIncId = -1;
				pinballWeaponDecomposeView.RefreshList();
				pinballWeaponDecomposeView.RefreshWeaponInfo();
				UniTaskExtensions.Forget(pinballWeaponDecomposeView.RefreshPreviewItemAsync());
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

	private int CurrentSelectedIncId = -1;

	private readonly HashSet<int> Selection = new HashSet<int>();

	private List<PinballWeaponData> DataList;

	private LoopScrollView<PinballItemWeaponGridView, PinballWeaponData> LoopScroll;

	private FilterSortEntrance<PinballWeaponData> FilterSortEntrance;

	private PinballItemView PreviewItemView;

	private TItem PreviewItemData = new TItem(new InventoryDefine.GetItemData(89500002, 0), 0);

	private PopupCaptionItem CaptionItem;

	private ButtonItem BtnConfirm;

	private PinballWeaponTipsTopView TipsTopView;

	private PinballWeaponAttrView AttrView;

	private const int MAX_SELECT_COUNT = 1000;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (11, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (10, new Action<EToggleState>(OnClickAllSelectToggle));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitScroll();
		FilterSortEntrance = new FilterSortEntrance<PinballWeaponData>(GetItem(3), (List<PinballWeaponData> list, bool isOutSideChange, EFilterSortType operationType) =>
		{
			OnFilterSortRefresh(list);
		});
		UUIExtendToggle? extendToggle = GetExtendToggle(10);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	private void InitScroll()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		LoopScroll = new LoopScrollView<PinballItemWeaponGridView, PinballWeaponData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateGrid);
	}

	private PinballItemWeaponGridView CreateGrid()
	{
		PinballItemWeaponGridView pinballItemWeaponGridView = new PinballItemWeaponGridView();
		pinballItemWeaponGridView.BindOnExtendToggleClicked(ShowCurrentSelectedWeaponInfo);
		pinballItemWeaponGridView.BindReduceButtonCallback(ReduceFunction);
		pinballItemWeaponGridView.BindOnStateChangeCallback((IPinballItemToggleCallback x) =>
		{
			AddFunction(x);
		});
		pinballItemWeaponGridView.BindOnCanExecuteChangeCallback(OnCanExecuteChange);
		pinballItemWeaponGridView.BindFocusListenerDelegate(ShowCurrentSelectedWeaponInfo);
		return pinballItemWeaponGridView;
	}

	protected override void OnBeforeShow()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		RefreshList();
		RefreshWeaponInfo();
		UniTaskExtensions.Forget(RefreshPreviewItemAsync());
	}

	private void RefreshList()
	{
		List<PinballWeaponData> allWeaponDataList = PinballModel.Instance.GetAllWeaponDataList();
		LguiUtil.Instance.TrySetLocalTextNew(GetText(11), "Pinball_Weapon_Salvage_amount01", new _003C_003Ez__ReadOnlySingleElementList<object>(allWeaponDataList.Count));
		FilterSortEntrance?.UpdateData(EFilterSortGroupId.PinballWeaponDecompose, allWeaponDataList);
	}

	private void OnFilterSortRefresh(List<PinballWeaponData> list)
	{
		DataList = list;
		LoopScroll?.RefreshByData(DataList, keepContentPosition: false, null, playGridAnim: true);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, bool>(EEventName.OnPinballWeaponLockChanged, OnPinballWeaponLockChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int, bool>(EEventName.OnPinballWeaponLockChanged, OnPinballWeaponLockChanged);
	}

	private void OnClickAllSelectToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			foreach (PinballWeaponData data in DataList)
			{
				if (CanAddItem(data.IncId, isShowTip: false))
				{
					AddSelection(data.IncId);
				}
			}
		}
		else
		{
			ClearSelection();
		}
		LoopScroll?.UpdateData(DataList);
		UniTaskExtensions.Forget(RefreshPreviewItemAsync());
	}

	[AsyncStateMachine(typeof(_003CRefreshPreviewItemAsync_003Ed__25))]
	private UniTask RefreshPreviewItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPreviewItemAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPreviewItemAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshWeaponInfo()
	{
		if (CurrentSelectedIncId == -1)
		{
			UUIText? text = GetText(5);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			TipsTopView?.Hide();
			AttrView?.Hide();
			return;
		}
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		PinballWeaponData weaponDataByIncId = PinballModel.Instance.GetWeaponDataByIncId(CurrentSelectedIncId);
		if (weaponDataByIncId == null)
		{
			Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "找不到武器数据", new ReadOnlySpan<(string, object)>(("IncId", (object)CurrentSelectedIncId)));
			return;
		}
		TipsTopView?.Refresh(weaponDataByIncId);
		TipsTopView?.Show();
		AttrView?.Refresh(weaponDataByIncId);
		AttrView?.Show();
	}

	private void OnClickBtnConfirm()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (Selection.Count <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_NotEnoughItem_Text");
		}
		else
		{
			UniTaskExtensions.Forget(RequestWeaponDecomposeAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CRequestWeaponDecomposeAsync_003Ed__28))]
	private UniTask RequestWeaponDecomposeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestWeaponDecomposeAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestWeaponDecomposeAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnPinballWeaponLockChanged(int incId, bool bLock)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (bLock)
		{
			RemoveSelection(incId);
		}
		int gridIndex = -1;
		for (int i = 0; i < DataList.Count; i++)
		{
			if (DataList[i].IncId == incId)
			{
				gridIndex = i;
				break;
			}
		}
		LoopScroll?.RefreshGridProxy(gridIndex);
		UniTaskExtensions.Forget(RefreshPreviewItemAsync());
	}

	protected bool OnCanExecuteChange(IPinballItemToggleCallback callbackParameter)
	{
		int incId = ((IPinballItemDataWeapon)callbackParameter.Data).IncId;
		return CanAddItem(incId, isShowTip: true);
	}

	protected bool AddFunction(IPinballItemToggleCallback @params)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int incId = ((IPinballItemDataWeapon)@params.Data).IncId;
		AddSelection(incId);
		UniTaskExtensions.Forget(@params.View.RefreshReduceBtnComponent(isVisible: true));
		UniTaskExtensions.Forget(RefreshPreviewItemAsync());
		return true;
	}

	private void ShowCurrentSelectedWeaponInfo(IPinballItemToggleCallback @params)
	{
		CurrentSelectedIncId = ((IPinballItemDataWeapon)@params.Data).IncId;
		RefreshWeaponInfo();
		PlayOrReplaySequence("Switch");
	}

	protected bool ReduceFunction(IPinballItemButtonCallback callbackParameter)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		int incId = ((IPinballItemDataWeapon)callbackParameter.Data).IncId;
		RemoveSelection(incId);
		UniTaskExtensions.Forget(callbackParameter.View.RefreshReduceBtnComponent(isVisible: false));
		int gridIndex = -1;
		for (int i = 0; i < DataList.Count; i++)
		{
			if (DataList[i].IncId == incId)
			{
				gridIndex = i;
				break;
			}
		}
		LoopScroll?.RefreshGridProxy(gridIndex);
		UniTaskExtensions.Forget(RefreshPreviewItemAsync());
		return true;
	}

	private bool CanAddItem(int incId, bool isShowTip)
	{
		PinballWeaponData weaponDataByIncId = PinballModel.Instance.GetWeaponDataByIncId(incId);
		if (weaponDataByIncId == null)
		{
			Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "找不到武器数据", new ReadOnlySpan<(string, object)>(("IncId", (object)incId)));
			return false;
		}
		if (weaponDataByIncId.GetIsLock())
		{
			if (isShowTip)
			{
				ScrollingTipsController.Instance.ShowTipsById("WeaponLockTipsText");
			}
			return false;
		}
		if (weaponDataByIncId.RoleId > 0)
		{
			if (isShowTip)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Pinball_Weapon_ArmInfo03");
			}
			return false;
		}
		if (Selection.Count >= 1000)
		{
			if (isShowTip)
			{
				ScrollingTipsController.Instance.ShowTipsById("WeaponFullMaterialText");
			}
			return false;
		}
		return true;
	}

	private void AddSelection(int incId)
	{
		PinballWeaponData weaponDataByIncId = PinballModel.Instance.GetWeaponDataByIncId(incId);
		if (weaponDataByIncId != null)
		{
			weaponDataByIncId.IsSelected = true;
			Selection.Add(incId);
		}
	}

	private void RemoveSelection(int incId)
	{
		PinballWeaponData weaponDataByIncId = PinballModel.Instance.GetWeaponDataByIncId(incId);
		if (weaponDataByIncId != null)
		{
			weaponDataByIncId.IsSelected = false;
			Selection.Remove(incId);
		}
	}

	private void ClearSelection()
	{
		foreach (int item in Selection)
		{
			PinballWeaponData weaponDataByIncId = PinballModel.Instance.GetWeaponDataByIncId(item);
			if (weaponDataByIncId != null)
			{
				weaponDataByIncId.IsSelected = false;
			}
		}
		Selection.Clear();
	}

	private void OnPreviewItemExtendToggleClicked(IPinballItemToggleCallback callbackParameter)
	{
		ItemController.Instance.OpenItemTipsByItemId(PreviewItemData.ItemData.ItemId);
	}

	private bool OnPreviewItemCanExecuteChange(IPinballItemToggleCallback callbackParameter)
	{
		return false;
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		ClearSelection();
	}
}
