using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FloroRanchHandBookView : UiViewBase
{
	private class EComponents
	{
		public const int BtnClose = 0;

		public const int LayoutTab = 1;

		public const int TogglePhantom = 2;

		public const int ToggleToy = 3;

		public const int ScrollList = 4;

		public const int LayoutHandBook = 5;

		public const int ItemHandBook = 6;

		public const int ItemCardDetail = 7;

		public const int TextProgress = 8;

		public const int ItemPhantomRedDot = 9;

		public const int ItemToyRedDot = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchHandBookView floroRanchHandBookView = _003C_003E4__this;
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
						goto IL_01ad;
					}
					EFloroRanchActivityDataType activityDataType = ((floroRanchHandBookView.OpenParam is FloroRanchHandBookViewParam floroRanchHandBookViewParam) ? floroRanchHandBookViewParam.ActivityDataType : EFloroRanchActivityDataType.Normal);
					floroRanchHandBookView.ActivityDataType = activityDataType;
					UUIExtendToggle? extendToggle = floroRanchHandBookView.GetExtendToggle(2);
					if (extendToggle != null)
					{
						extendToggle.CanExecuteChange.Bind((Func<bool>)floroRanchHandBookView.OnPhantomCanExecuteChange);
					}
					UUIExtendToggle? extendToggle2 = floroRanchHandBookView.GetExtendToggle(3);
					if (extendToggle2 != null)
					{
						extendToggle2.CanExecuteChange.Bind((Func<bool>)floroRanchHandBookView.OnToyCanExecuteChange);
					}
					floroRanchHandBookView.CardItem = new FloroRanchCardItem();
					floroRanchHandBookView.CardItem.SetActivityDataType(floroRanchHandBookView.ActivityDataType);
					floroRanchHandBookView.CardItem.OverrideTermViewType = ETermExplanationViewType.Side;
					val2 = floroRanchHandBookView.CardItem.CreateThenShowByActorAsync(((UActorComponent)floroRanchHandBookView.GetItem(7)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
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
				floroRanchHandBookView.CardItem.SetInteractive(interactiveEnable: false);
				floroRanchHandBookView.ItemScrollLayout = new GenericScrollViewNew<FloroRanchHandBookItem, int>(floroRanchHandBookView.GetScrollViewWithScrollbar(4), floroRanchHandBookView.CreateHandBookItem, null, isRefreshAsync: true);
				val2 = floroRanchHandBookView.RefreshView();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_01ad;
				IL_01ad:
				val.GetResult();
				floroRanchHandBookView.RefreshTabRedDot();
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
	private struct _003CRefreshView_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchHandBookView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchHandBookView floroRanchHandBookView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					floroRanchHandBookView.CurrentSelectedItem?.OnDeselected(fireEvent: true);
					floroRanchHandBookView.CurrentSelectedItem = null;
					FloroRanchActivityData handBookActivityData = floroRanchHandBookView.GetHandBookActivityData();
					int unlockNum = handBookActivityData.GetUnlockNum(floroRanchHandBookView.CurrentType);
					int totalNum = handBookActivityData.GetTotalNum(floroRanchHandBookView.CurrentType);
					LguiUtil.Instance.SetLocalTextNew(floroRanchHandBookView.GetText(8), "FloroRanchHandBookProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { unlockNum, totalNum }));
					List<int> list = new List<int> { 0 };
					if (floroRanchHandBookView.CurrentType == EFloroRanchCardType.Phantom)
					{
						List<FloroRanchRaceData> floroRanchRaceDataList = FloroRanchModel.Instance.GetFloroRanchRaceDataList(isIncludeCommonRace: true);
						list = new List<int>();
						List<FloroRanchRaceData>.Enumerator enumerator = floroRanchRaceDataList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								FloroRanchRaceData current = enumerator.Current;
								list.Add(current.Id);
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
					UniTask val = floroRanchHandBookView.ItemScrollLayout.RefreshByDataAsync(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshView_003Ed__10>(ref val2, ref this);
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
				floroRanchHandBookView.ItemScrollLayout.ScrollToTop(0);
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

	private EFloroRanchActivityDataType ActivityDataType;

	private EFloroRanchCardType CurrentType;

	private FloroRanchHandBookSmallSlotItem? CurrentSelectedItem;

	private GenericScrollViewNew<FloroRanchHandBookItem, int> ItemScrollLayout;

	private FloroRanchCardItem CardItem;

	public FloroRanchHandBookView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnCloseBtnClick));
		num++;
		span2[num] = (2, new Action<EToggleState>(OnPhantomBtnClick));
		num++;
		span2[num] = (3, new Action<EToggleState>(OnToyBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private FloroRanchActivityData GetHandBookActivityData()
	{
		return FloroRanchModel.Instance.GetActivityData(ActivityDataType);
	}

	[AsyncStateMachine(typeof(_003CRefreshView_003Ed__10))]
	private UniTask RefreshView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshView_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshView_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTabRedDot()
	{
		FloroRanchActivityData handBookActivityData = GetHandBookActivityData();
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(handBookActivityData.IsCardHasRedDot());
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(handBookActivityData.IsToyHasRedDot());
		}
	}

	private bool IsSelectedItem()
	{
		return CurrentSelectedItem != null;
	}

	private void OnItemClick(FloroRanchHandBookSmallSlotItem item)
	{
		CurrentSelectedItem?.OnDeselected(fireEvent: true);
		CurrentSelectedItem = item;
		item.OnSelected(fireEvent: true);
		RefreshTabRedDot();
		RefreshCardItem(item.Data);
	}

	private void RefreshCardItem(FloroRanchUnlockDataBase data)
	{
		CardItem.CardType = CurrentType;
		CardItem.Refresh(data.Id, isSelected: false, 0);
		CardItem.SetItemAlpha(1f);
		CardItem.HideNewLabel();
		if (!data.IsUnLock)
		{
			CardItem.SetLock();
		}
	}

	private bool OnPhantomCanExecuteChange()
	{
		return CurrentType != EFloroRanchCardType.Phantom;
	}

	private bool OnToyCanExecuteChange()
	{
		return CurrentType != EFloroRanchCardType.Toy;
	}

	private void OnPhantomBtnClick(EToggleState state)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		CurrentType = EFloroRanchCardType.Phantom;
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		RefreshView();
	}

	private void OnToyBtnClick(EToggleState state)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		CurrentType = EFloroRanchCardType.Toy;
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		RefreshView();
	}

	private void OnCloseBtnClick()
	{
		EventSystem.Instance.Emit(EEventName.FloroRanchDataRedDot);
		CloseMe();
	}

	private FloroRanchHandBookItem CreateHandBookItem()
	{
		return new FloroRanchHandBookItem
		{
			ActivityDataType = ActivityDataType,
			OnClickCallback = OnItemClick,
			IsSelectedItem = IsSelectedItem
		};
	}
}
